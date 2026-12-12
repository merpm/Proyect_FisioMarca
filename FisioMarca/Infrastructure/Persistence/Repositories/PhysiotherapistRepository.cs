
using FisioMarca.Application.Features.Physiotherapists.DTOs;
using FisioMarca.Application.Features.Physiotherapists.Interfaces;
using FisioMarca.Domain.Exceptions;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.Generated.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class PhysiotherapistRepository : IPhysiotherapistRepository
{
    private const string PhysiotherapistRoleCode = "PHYSIOTHERAPIST";

    private readonly FisioMarcaDbContext _context;

    public PhysiotherapistRepository(FisioMarcaDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SpecialtyOptionDto>>
        GetActiveSpecialtiesAsync(
            CancellationToken cancellationToken)
    {
        return await _context.Specialties
            .AsNoTracking()
            .Where(specialty => specialty.IsActive)
            .OrderBy(specialty => specialty.SpecialtyName)
            .Select(specialty => new SpecialtyOptionDto
            {
                SpecialtyId = specialty.SpecialtyId,
                SpecialtyName = specialty.SpecialtyName,
                Description = specialty.Description
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(int UserId, int PhysiotherapistId)?> RegisterAsync(
        RegisterPhysiotherapistRequestDto request,
        string passwordHash,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            // 1. Obtener el rol PHYSIOTHERAPIST.
            var role = await _context.Roles
                .SingleOrDefaultAsync(
                    item => item.RoleCode == PhysiotherapistRoleCode &&
                            item.IsActive,
                    cancellationToken);

            if (role is null)
            {
                throw new InvalidOperationException(
                    "No existe un rol PHYSIOTHERAPIST activo.");
            }

            // 2. Validar correo duplicado.
            var emailExists = await _context.Users
                .AnyAsync(
                    user => user.Email == request.Email,
                    cancellationToken);

            if (emailExists)
            {
                return await RollbackAndReturnNullAsync(transaction);
            }

            // 3. Validar colegiatura duplicada.
            if (!string.IsNullOrWhiteSpace(request.LicenseNumber))
            {
                var licenseExists = await _context.Physiotherapists
                    .AnyAsync(
                        item => item.LicenseNumber == request.LicenseNumber,
                        cancellationToken);

                if (licenseExists)
                {
                    return await RollbackAndReturnNullAsync(transaction);
                }
            }

            // 4. Comprobar especialidades activas.
            var selectedSpecialties = await _context.Specialties
                .Where(specialty =>
                    request.SpecialtyIds.Contains(specialty.SpecialtyId) &&
                    specialty.IsActive)
                .Select(specialty => specialty.SpecialtyId)
                .ToListAsync(cancellationToken);

            if (selectedSpecialties.Count != request.SpecialtyIds.Count)
            {
                throw new BusinessRuleException(
                    "Una o mas especialidades no existen o se encuentran inactivas.");
            }

            // 5. Crear usuario.
            var user = new User
            {
                RoleId = role.RoleId,
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                PasswordHash = passwordHash,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync(cancellationToken);

            // 6. Crear perfil profesional.
            var physiotherapist = new Physiotherapist
            {
                UserId = user.UserId,
                LicenseNumber = request.LicenseNumber,
                ProfessionalBio = request.ProfessionalBio,

                // No se habilita para reservas hasta configurar su agenda.
                IsBookable = false,

                CreatedAt = DateTime.UtcNow
            };

            _context.Physiotherapists.Add(physiotherapist);

            await _context.SaveChangesAsync(cancellationToken);

            // 7. Asignar especialidades.
            var assignments = request.SpecialtyIds
                .Select(specialtyId => new PhysiotherapistSpecialty
                {
                    PhysiotherapistId = physiotherapist.PhysiotherapistId,
                    SpecialtyId = specialtyId,
                    IsPrimary = specialtyId == request.PrimarySpecialtyId
                })
                .ToList();

            _context.PhysiotherapistSpecialties.AddRange(assignments);

            await _context.SaveChangesAsync(cancellationToken);

            // 8. Confirmar las tres operaciones.
            await transaction.CommitAsync(cancellationToken);

            return (user.UserId, physiotherapist.PhysiotherapistId);
        }
        catch (DbUpdateException exception)
            when (exception.GetBaseException() is SqlException sqlException &&
                  sqlException.Number is 2601 or 2627)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return null;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static async Task<(int UserId, int PhysiotherapistId)?>
        RollbackAndReturnNullAsync(
            Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction)
    {
        await transaction.RollbackAsync(CancellationToken.None);

        return null;
    }

    public async Task<bool> SetBookableAsync(
    int physiotherapistId,
    bool isBookable,
    CancellationToken cancellationToken)
    {
        var physiotherapist = await _context.Physiotherapists
            .Include(item => item.User)
            .SingleOrDefaultAsync(
                item => item.PhysiotherapistId == physiotherapistId,
                cancellationToken);

        if (physiotherapist is null)
        {
            return false;
        }

        if (isBookable)
        {
            if (!physiotherapist.User.IsActive)
            {
                throw new BusinessRuleException(
                    "No se puede habilitar un profesional con usuario inactivo.");
            }

            var hasActiveSchedule = await _context.TherapistSchedules
                .AnyAsync(item =>
                    item.PhysiotherapistId == physiotherapistId &&
                    item.IsActive &&
                    (item.EffectiveTo == null ||
                     item.EffectiveTo >= DateOnly.FromDateTime(DateTime.Today)),
                    cancellationToken);

            if (!hasActiveSchedule)
            {
                throw new BusinessRuleException(
                    "El profesional debe tener al menos un horario activo y vigente.");
            }

            var hasActiveSpecialty = await _context.PhysiotherapistSpecialties
                .AnyAsync(item =>
                    item.PhysiotherapistId == physiotherapistId &&
                    item.Specialty.IsActive,
                    cancellationToken);

            if (!hasActiveSpecialty)
            {
                throw new BusinessRuleException(
                    "El profesional debe tener al menos una especialidad activa.");
            }
        }

        physiotherapist.IsBookable = isBookable;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
