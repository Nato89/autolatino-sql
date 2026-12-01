using AutoLatino.Backend.Contracts;

namespace AutoLatino.Backend.Services;

public interface ICreditApplicationService
{
    Task<IReadOnlyList<CreditApplicationResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<CreditApplicationResponse?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<CreditApplicationStatusResponse?> GetStatusByCedulaAsync(
        string cedula,
        CancellationToken cancellationToken);
    Task<CreditApplicationResponse> CreateAsync(
        CreateCreditApplicationRequest request,
        CancellationToken cancellationToken);
    Task<CreditApplicationResponse?> UpdateAsync(
        string id,
        UpdateCreditApplicationRequest request,
        CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
