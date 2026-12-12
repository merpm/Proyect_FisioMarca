
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.Generated.Entities;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Security;

public sealed class AdminSeeder
{
    private readonly FisioMarcaDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        FisioMarcaDbContext context,
        IPasswordHasherService passwordHasher,
        IConfiguration configuration,
        ILogger<AdminSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // Verificar si ya existe un administrador.
        var adminExists = await _context.Users
            .AnyAsync(
                user => user.Role.RoleCode == "ADMIN",
                cancellationToken);

        if (adminExists)
        {
            _logger.LogInformation(
                "Ya existe un administrador. No se crea otro.");

            return;
        }

        // Obtener credenciales desde User Secrets.
        var fullName = _configuration["BootstrapAdmin:FullName"];
        var email = _configuration["BootstrapAdmin:Email"];
        var password = _configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Configura las credenciales BootstrapAdmin en User Secrets.");
        }

        email = email.Trim().ToLowerInvariant();

        if (password.Length < 12 || password.Length > 128)
        {
            throw new InvalidOperationException(
                "La contraseña del administrador debe tener entre 12 y 128 caracteres.");
        }

        // Verificar si el correo ya pertenece a otro usuario.
        var emailExists = await _context.Users
            .AnyAsync(
                user => user.Email == email,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "El correo configurado ya pertenece a otro usuario.");
        }

        // Obtener el rol ADMIN desde SQL Server.
        var adminRole = await _context.Roles
            .SingleOrDefaultAsync(
                role => role.RoleCode == "ADMIN" && role.IsActive,
                cancellationToken);

        if (adminRole is null)
        {
            throw new InvalidOperationException(
                "No existe un rol ADMIN activo en la base de datos.");
        }

        // Generar el hash de la contraseña.
        var passwordHash = _passwordHasher.HashPassword(password);

        // Crear administrador.
        var admin = new User
        {
            RoleId = adminRole.RoleId,
            FullName = fullName.Trim(),
            Email = email,
            PasswordHash = passwordHash,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(admin);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Administrador inicial creado correctamente.");
    }
}
