
using FisioMarca.Application.Features.Auth.DTOs;
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.Generated.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class AuthRepository : IAuthRepository
{
    private const string PatientRoleCode = "PATIENT";

    private readonly FisioMarcaDbContext _context;

    public AuthRepository(FisioMarcaDbContext context)
    {
        _context = context;
    }

    public async Task<AuthUserCredentialDto?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();


        return await _context.Users
            .AsNoTracking()
            .Where(user => user.Email == normalizedEmail)
            .Select(user => new AuthUserCredentialDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                RoleCode = user.Role.RoleCode,
                RoleName = user.Role.RoleName,
                IsActive = user.IsActive,
                RoleIsActive = user.Role.IsActive,
                MustChangePassword = user.MustChangePassword
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<RegisterPatientResponseDto?> RegisterPatientAsync(
        RegisterPatientRequestDto request,
        string passwordHash,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        // 1. Buscar el rol PATIENT.
        var patientRole = await _context.Roles
            .SingleOrDefaultAsync(
                role => role.RoleCode == PatientRoleCode &&
                        role.IsActive,
                cancellationToken);

        if (patientRole is null)
        {
            throw new InvalidOperationException(
                "No existe un rol PATIENT activo.");
        }

        // 2. Comprobar correo duplicado.
        var emailExists = await _context.Users
            .AnyAsync(
                user => user.Email == normalizedEmail,
                cancellationToken);

        if (emailExists)
        {
            return null;
        }

        // 3. Comprobar documento duplicado, cuando se proporciona.
        if (!string.IsNullOrWhiteSpace(request.DocumentType) &&
            !string.IsNullOrWhiteSpace(request.DocumentNumber))
        {
            var documentExists = await _context.Patients
                .AnyAsync(
                    patient =>
                        patient.DocumentType == request.DocumentType &&
                        patient.DocumentNumber == request.DocumentNumber,
                    cancellationToken);

            if (documentExists)
            {
                return null;
            }
        }

        // 4. Iniciar transaccion.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            // 5. Crear usuario.
            var user = new User
            {
                RoleId = patientRole.RoleId,
                FullName = request.FullName.Trim(),
                Email = normalizedEmail,
                Phone = request.Phone,
                PasswordHash = passwordHash,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(
                user,
                cancellationToken);

            // Obtener UserId generado por SQL Server.
            await _context.SaveChangesAsync(cancellationToken);

            // 6. Crear perfil del paciente.
            var patient = new Patient
            {
                UserId = user.UserId,
                DocumentType = request.DocumentType,
                DocumentNumber = request.DocumentNumber,
                DateOfBirth = request.DateOfBirth,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Patients.AddAsync(
                patient,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            // 7. Confirmar ambas inserciones.
            await transaction.CommitAsync(cancellationToken);

            return new RegisterPatientResponseDto
            {
                UserId = user.UserId,
                PatientId = patient.PatientId,
                FullName = user.FullName,
                Email = user.Email,
                RoleCode = PatientRoleCode,
                Message = "Paciente registrado correctamente."
            };
        }
        catch (DbUpdateException exception)
            when (exception.GetBaseException() is SqlException sqlException &&
                  sqlException.Number is 2601 or 2627)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            // Los indices unicos de SQL Server tambien protegen
            // contra registros simultaneos duplicados.
            return null;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<AuthUserCredentialDto?> GetByIdAsync(
    int userId,
    CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(user => user.UserId == userId)
            .Select(user => new AuthUserCredentialDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                RoleCode = user.Role.RoleCode,
                RoleName = user.Role.RoleName,
                IsActive = user.IsActive,
                RoleIsActive = user.Role.IsActive,
                MustChangePassword = user.MustChangePassword
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdatePasswordAsync(
    int userId,
    string passwordHash,
    CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .SingleOrDefaultAsync(
                item => item.UserId == userId,
                cancellationToken);

        if (user is null || !user.IsActive)
        {
            return false;
        }

        user.PasswordHash = passwordHash;
        user.MustChangePassword = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
