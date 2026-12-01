using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Data;
using AutoLatino.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoLatino.Backend.Services;

public sealed class VehicleService(AppDbContext db) : IVehicleService
{
    public async Task<IReadOnlyList<VehicleResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var vehicles = await db.Vehicles
            .AsNoTracking()
            .Include(vehicle => vehicle.Images)
            .OrderBy(vehicle => vehicle.Id)
            .ToListAsync(cancellationToken);

        return vehicles.Select(ToResponse).ToArray();
    }

    public async Task<VehicleResponse?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var vehicle = await db.Vehicles
            .AsNoTracking()
            .Include(item => item.Images)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return vehicle is null ? null : ToResponse(vehicle);
    }

    public async Task<VehicleResponse> CreateAsync(
        CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid().ToString(),
            Brand = request.Brand,
            Model = request.Model,
            Year = request.Year,
            Price = request.Price,
            Km = request.Km,
            Transmission = request.Transmission,
            Features = request.Features
        };

        AddImages(vehicle, request.Images);
        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(vehicle);
    }

    public async Task<VehicleResponse?> UpdateAsync(
        string id,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicle = await db.Vehicles
            .Include(item => item.Images)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (vehicle is null)
            return null;

        vehicle.Brand = request.Brand;
        vehicle.Model = request.Model;
        vehicle.Year = request.Year;
        vehicle.Price = request.Price;
        vehicle.Km = request.Km;
        vehicle.Transmission = request.Transmission;
        vehicle.Features = request.Features;

        if (request.Images is null)
        {
            await db.SaveChangesAsync(cancellationToken);
            return ToResponse(vehicle);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.VehicleImages.RemoveRange(vehicle.Images);
        vehicle.Images.Clear();
        await db.SaveChangesAsync(cancellationToken);

        AddImages(vehicle, request.Images);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return ToResponse(vehicle);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var vehicle = await db.Vehicles
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (vehicle is null)
            return false;

        db.Vehicles.Remove(vehicle);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void AddImages(Vehicle vehicle, IEnumerable<string> urls)
    {
        var position = 1;
        foreach (var url in urls)
        {
            vehicle.Images.Add(new VehicleImage
            {
                VehicleId = vehicle.Id,
                Url = url,
                Posicion = position++
            });
        }
    }

    private static VehicleResponse ToResponse(Vehicle vehicle) => new(
        vehicle.Id,
        vehicle.Brand,
        vehicle.Model,
        vehicle.Year,
        vehicle.Price,
        vehicle.Km,
        vehicle.Transmission,
        vehicle.Features,
        vehicle.Images
            .OrderBy(image => image.Posicion)
            .Select(image => image.Url)
            .ToArray());
}
