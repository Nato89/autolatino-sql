using AutoLatino.Backend.Contracts;

namespace AutoLatino.Backend.Services;

public interface IContactService
{
    Task<IReadOnlyList<ContactResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ContactResponse?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<ContactResponse> CreateAsync(CreateContactRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
