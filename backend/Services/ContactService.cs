using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Data;
using AutoLatino.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoLatino.Backend.Services;

public sealed class ContactService(AppDbContext db) : IContactService
{
    public async Task<IReadOnlyList<ContactResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var contacts = await db.Contacts
            .AsNoTracking()
            .OrderByDescending(contact => contact.CreatedAt)
            .ToListAsync(cancellationToken);

        return contacts.Select(ToResponse).ToArray();
    }

    public async Task<ContactResponse?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var contact = await db.Contacts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return contact is null ? null : ToResponse(contact);
    }

    public async Task<ContactResponse> CreateAsync(
        CreateContactRequest request,
        CancellationToken cancellationToken)
    {
        var contact = new Contact
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = request.Nombre,
            Celular = request.Celular,
            Email = request.Email,
            Asunto = request.Asunto,
            Mensaje = request.Mensaje,
            CreatedAt = DateTime.UtcNow
        };

        db.Contacts.Add(contact);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(contact);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var contact = await db.Contacts
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (contact is null)
            return false;

        db.Contacts.Remove(contact);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ContactResponse ToResponse(Contact contact) => new(
        contact.Id,
        contact.Nombre,
        contact.Celular,
        contact.Email,
        contact.Asunto,
        contact.Mensaje,
        new DateTimeOffset(DateTime.SpecifyKind(contact.CreatedAt, DateTimeKind.Utc)));
}
