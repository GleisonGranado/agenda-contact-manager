
using Agenda.Core.Entities;
using Agenda.Core.Interfaces;
using Agenda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Repositories;

public class ContactRepository(AgendaDbContext context) : IContactRepository
{
    public async Task<IReadOnlyList<Contact>> GetAllAsync()
    {
        return await context.Contacts
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Contact?> GetByIdAsync(Guid id)
    {
        return await context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> EmailExistsAsync(
        string email,
        Guid? ignoredContactId = null)
    {
        return await context.Contacts.AnyAsync(c =>
            c.Email == email &&
            (ignoredContactId == null || c.Id != ignoredContactId));
    }

    public async Task AddAsync(Contact contact)
    {
        await context.Contacts.AddAsync(contact);
    }

    public void Update(Contact contact)
    {
        context.Contacts.Update(contact);
    }

    public void Delete(Contact contact)
    {
        context.Contacts.Remove(contact);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
