using System.Globalization;
using FisioMarca.Application.Features.Payments.Interfaces;

namespace FisioMarca.Infrastructure.Storage;

public sealed class PaymentProofStorage : IPaymentProofStorage
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private readonly string _rootDirectory;

    public PaymentProofStorage(IWebHostEnvironment environment)
    {
        _rootDirectory = Path.Combine(
            environment.ContentRootPath,
            "PrivateStorage",
            "PaymentProofs");
    }

    public async Task<string> SaveAsync(
        int patientId,
        Stream content,
        string originalFileName,
        long fileLength,
        CancellationToken cancellationToken)
    {
        if (patientId <= 0)
        {
            throw new InvalidOperationException(
                "Paciente no válido.");
        }

        var extension = Path.GetExtension(originalFileName)
            .ToLowerInvariant();

        if (extension is not ".jpg" and not ".jpeg"
            and not ".png" and not ".pdf")
        {
            throw new InvalidOperationException(
                "Solo se permiten comprobantes JPG, PNG o PDF.");
        }

        if (fileLength <= 0 || fileLength > MaxFileSize)
        {
            throw new InvalidOperationException(
                "El archivo debe tener un tamaño máximo de 5 MB.");
        }

        await using var memory = new MemoryStream();

        await content.CopyToAsync(memory, cancellationToken);

        if (memory.Length <= 0 || memory.Length > MaxFileSize)
        {
            throw new InvalidOperationException(
                "El tamaño del archivo no es válido.");
        }

        var bytes = memory.ToArray();

        if (!HasValidSignature(bytes, extension))
        {
            throw new InvalidOperationException(
                "El contenido del archivo no coincide con su formato.");
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";

        var directory = Path.Combine(
            _rootDirectory,
            "payments",
            patientId.ToString(CultureInfo.InvariantCulture));

        Directory.CreateDirectory(directory);

        var absolutePath = Path.Combine(directory, fileName);

        await File.WriteAllBytesAsync(
            absolutePath,
            bytes,
            cancellationToken);

        return $"payments/{patientId}/{fileName}";
    }

    public Task<bool> ExistsForPatientAsync(
        int patientId,
        string relativePath,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!TryResolvePath(
            relativePath,
            out var parsedPatientId,
            out var absolutePath,
            out _))
        {
            return Task.FromResult(false);
        }

        if (parsedPatientId != patientId)
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(File.Exists(absolutePath));
    }

    public Task<StoredPaymentProof?> OpenReadAsync(
        string relativePath,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!TryResolvePath(
            relativePath,
            out _,
            out var absolutePath,
            out var extension))
        {
            return Task.FromResult<StoredPaymentProof?>(null);
        }

        if (!File.Exists(absolutePath))
        {
            return Task.FromResult<StoredPaymentProof?>(null);
        }

        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };

        var stream = new FileStream(
            absolutePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        var result = new StoredPaymentProof(
            stream,
            contentType,
            Path.GetFileName(absolutePath));

        return Task.FromResult<StoredPaymentProof?>(result);
    }

    private bool TryResolvePath(
        string relativePath,
        out int patientId,
        out string absolutePath,
        out string extension)
    {
        patientId = 0;
        absolutePath = string.Empty;
        extension = string.Empty;

        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        var parts = relativePath.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 3 || parts[0] != "payments")
        {
            return false;
        }

        if (!int.TryParse(
            parts[1],
            CultureInfo.InvariantCulture,
            out patientId))
        {
            return false;
        }

        if (patientId <= 0)
        {
            return false;
        }

        var fileName = Path.GetFileNameWithoutExtension(parts[2]);
        extension = Path.GetExtension(parts[2]).ToLowerInvariant();

        if (!Guid.TryParseExact(fileName, "N", out _))
        {
            return false;
        }

        if (extension is not ".jpg" and not ".jpeg"
            and not ".png" and not ".pdf")
        {
            return false;
        }

        absolutePath = Path.GetFullPath(
            Path.Combine(
                _rootDirectory,
                "payments",
                patientId.ToString(CultureInfo.InvariantCulture),
                fileName + extension));

        var root = Path.GetFullPath(_rootDirectory)
            + Path.DirectorySeparatorChar;

        return absolutePath.StartsWith(
            root,
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasValidSignature(
        byte[] bytes,
        string extension)
    {
        if (extension == ".pdf")
        {
            return bytes.Length >= 5 &&
                bytes[0] == 0x25 &&
                bytes[1] == 0x50 &&
                bytes[2] == 0x44 &&
                bytes[3] == 0x46 &&
                bytes[4] == 0x2D;
        }

        if (extension == ".png")
        {
            byte[] signature =
            {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            };

            return bytes.Length >= signature.Length &&
                bytes.Take(signature.Length).SequenceEqual(signature);
        }

        if (extension is ".jpg" or ".jpeg")
        {
            return bytes.Length >= 3 &&
                bytes[0] == 0xFF &&
                bytes[1] == 0xD8 &&
                bytes[2] == 0xFF;
        }

        return false;
    }
}