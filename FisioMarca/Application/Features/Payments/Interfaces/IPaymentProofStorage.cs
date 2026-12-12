namespace FisioMarca.Application.Features.Payments.Interfaces;

public interface IPaymentProofStorage
{
    Task<string> SaveAsync(
        int patientId,
        Stream content,
        string originalFileName,
        long fileLength,
        CancellationToken cancellationToken);

    Task<bool> ExistsForPatientAsync(
        int patientId,
        string relativePath,
        CancellationToken cancellationToken);

    Task<StoredPaymentProof?> OpenReadAsync(
        string relativePath,
        CancellationToken cancellationToken);
}

public sealed record StoredPaymentProof(
    Stream Content,
    string ContentType,
    string DownloadFileName);