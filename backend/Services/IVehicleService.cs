using AutoLatino.Backend.Contracts;

namespace AutoLatino.Backend.Services;

public interface IVehicleService
{
    Task<IReadOnlyList<VehicleResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<VehicleResponse?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<VehicleResponse> CreateAsync(CreateVehicleRequest request, CancellationToken cancellationToken);
    Task<VehicleResponse?> UpdateAsync(string id, UpdateVehicleRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
