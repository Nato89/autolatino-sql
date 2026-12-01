using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Data;
using AutoLatino.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoLatino.Backend.Services;

public sealed class CreditApplicationService(AppDbContext db) : ICreditApplicationService
{
    public async Task<IReadOnlyList<CreditApplicationResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var applications = await db.CreditApplications
            .AsNoTracking()
            .Include(application => application.Files)
            .OrderByDescending(application => application.CreatedAt)
            .ToListAsync(cancellationToken);

        return applications.Select(ToResponse).ToArray();
    }

    public async Task<CreditApplicationResponse?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var application = await db.CreditApplications
            .AsNoTracking()
            .Include(item => item.Files)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return application is null ? null : ToResponse(application);
    }

    public async Task<CreditApplicationStatusResponse?> GetStatusByCedulaAsync(
        string cedula,
        CancellationToken cancellationToken)
    {
        return await db.CreditApplications
            .AsNoTracking()
            .Where(application => application.Cedula == cedula)
            .OrderByDescending(application => application.CreatedAt)
            .Select(application => new CreditApplicationStatusResponse(
                application.Nombres,
                application.Estado,
                application.RazonNegacion))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CreditApplicationResponse> CreateAsync(
        CreateCreditApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var application = new CreditApplication
        {
            Id = Guid.NewGuid().ToString(),
            Nombres = request.Nombres,
            Cedula = request.Cedula,
            Celular = request.Celular,
            Email = request.Email,
            Ocupacion = request.Ocupacion,
            Ingresos = request.Ingresos,
            RefPersonalNombre = request.RefPersonalNombre,
            RefPersonalTel = request.RefPersonalTel,
            RefFamiliarNombre = request.RefFamiliarNombre,
            RefFamiliarTel = request.RefFamiliarTel,
            Estado = "Inicial",
            CreatedAt = now,
            UpdatedAt = now
        };

        for (var index = 0; index < request.Archivos!.Length; index++)
        {
            var file = request.Archivos[index];
            application.Files.Add(new CreditApplicationFile
            {
                CreditApplicationId = application.Id,
                Archivos = file.PublicId,
                ResourceType = file.ResourceType,
                Position = index + 1
            });
        }

        db.CreditApplications.Add(application);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(application);
    }

    public async Task<CreditApplicationResponse?> UpdateAsync(
        string id,
        UpdateCreditApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var application = await db.CreditApplications
            .Include(item => item.Files)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (application is null)
            return null;

        application.Estado = request.Estado;
        application.RazonNegacion = request.Estado == "Negado"
            ? request.RazonNegacion
            : null;
        application.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return ToResponse(application);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var application = await db.CreditApplications
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (application is null)
            return false;

        db.CreditApplications.Remove(application);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CreditApplicationResponse ToResponse(CreditApplication application) => new(
        application.Id,
        application.Nombres,
        application.Cedula,
        application.Celular,
        application.Email,
        application.Ocupacion,
        application.Ingresos,
        application.RefPersonalNombre,
        application.RefPersonalTel,
        application.RefFamiliarNombre,
        application.RefFamiliarTel,
        application.Estado,
        application.RazonNegacion,
        new DateTimeOffset(DateTime.SpecifyKind(application.CreatedAt, DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(application.UpdatedAt, DateTimeKind.Utc)),
        application.Files
            .OrderBy(file => file.Position)
            .Select(file => new CreditApplicationFileResponse(file.Archivos, file.ResourceType))
            .ToArray());
}
