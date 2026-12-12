
using System.Security.Cryptography;
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Application.Features.Physiotherapists.DTOs;
using FisioMarca.Application.Features.Physiotherapists.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Physiotherapists.Services;

public sealed class PhysiotherapistService : IPhysiotherapistService
{
    private readonly IPhysiotherapistRepository _repository;
    private readonly IPasswordHasherService _passwordHasher;

    public PhysiotherapistService(
        IPhysiotherapistRepository repository,
        IPasswordHasherService passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public Task<IReadOnlyList<SpecialtyOptionDto>> GetActiveSpecialtiesAsync(
        CancellationToken cancellationToken)
    {
        return _repository.GetActiveSpecialtiesAsync(cancellationToken);
    }

    public async Task<RegisterPhysiotherapistResponseDto?> RegisterAsync(
        RegisterPhysiotherapistRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var specialtyIds = request.SpecialtyIds
            .Distinct()
            .ToList();

        if (specialtyIds.Count == 0 ||
            specialtyIds.Any(id => id <= 0))
        {
            throw new BusinessRuleException(
                "Debe seleccionar al menos una especialidad valida.");
        }

        if (!specialtyIds.Contains(request.PrimarySpecialtyId))
        {
            throw new BusinessRuleException(
                "La especialidad principal debe estar incluida en las especialidades seleccionadas.");
        }

        var normalizedRequest = new RegisterPhysiotherapistRequestDto
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = Normalize(request.Phone),
            LicenseNumber = Normalize(request.LicenseNumber),
            ProfessionalBio = Normalize(request.ProfessionalBio),
            SpecialtyIds = specialtyIds,
            PrimarySpecialtyId = request.PrimarySpecialtyId
        };

        // Generar una contraseña temporal aleatoria.
        var temporaryPassword = GenerateTemporaryPassword();

        // Guardar únicamente el hash.
        var passwordHash = _passwordHasher.HashPassword(
            temporaryPassword);

        var result = await _repository.RegisterAsync(
            normalizedRequest,
            passwordHash,
            cancellationToken);

        if (result is null)
        {
            return null;
        }

        return new RegisterPhysiotherapistResponseDto
        {
            UserId = result.Value.UserId,
            PhysiotherapistId = result.Value.PhysiotherapistId,
            FullName = normalizedRequest.FullName,
            Email = normalizedRequest.Email,
            LicenseNumber = normalizedRequest.LicenseNumber,
            RoleCode = "PHYSIOTHERAPIST",
            SpecialtyIds = specialtyIds,
            MustChangePassword = true,
            IsBookable = false,
            TemporaryPassword = temporaryPassword,
            Message = "Fisioterapeuta registrado correctamente. Debe cambiar su contraseña al ingresar por primera vez."
        };
    }

    private static string GenerateTemporaryPassword()
    {
        var bytes = RandomNumberGenerator.GetBytes(24);

        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    public async Task<bool> SetBookableAsync(
    int physiotherapistId,
    bool isBookable,
    CancellationToken cancellationToken)
    {
        if (physiotherapistId <= 0)
        {
            throw new BusinessRuleException(
                "El identificador del fisioterapeuta no es valido.");
        }

        return await _repository.SetBookableAsync(
            physiotherapistId,
            isBookable,
            cancellationToken);
    }

}
