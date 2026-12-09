
using Agenda.Core.Entities;
using Agenda.Core.Interfaces;

namespace Agenda.Core.Services;

public class ContactService(IContactRepository repository) : IContactService
{
    public async Task<IReadOnlyList<Contact>> GetAllAsync()
    {
        return await repository.GetAllAsync();
    }

    public async Task<Contact> GetByIdAsync(Guid id)
    {
        var contact = await repository.GetByIdAsync(id);

        if (contact is null)
            throw new KeyNotFoundException("Contact not found.");

        return contact;
    }

    public async Task<Contact> CreateAsync(string name, string email, string phone)
    {
        email = email.Trim().ToLowerInvariant();

        if (await repository.EmailExistsAsync(email))
            throw new InvalidOperationException("Este e-mail já está cadastrado.");

        var contact = new Contact(
            name.Trim(),
            email,
            phone.Trim()
        );

        await repository.AddAsync(contact);
        await repository.SaveChangesAsync();

        return contact;
    }

    public async Task<Contact> UpdateAsync(
        Guid id,
        string name,
        string email,
        string phone)
    {
        var contact = await GetByIdAsync(id);

        email = email.Trim().ToLowerInvariant();

        if (await repository.EmailExistsAsync(email, id))
            throw new InvalidOperationException("Este e-mail já está cadastrado.");

        contact.Update(
            name.Trim(),
            email,
            phone.Trim()
        );

        repository.Update(contact);
        await repository.SaveChangesAsync();

        return contact;
    }

    public async Task DeleteAsync(Guid id)
    {
        var contact = await GetByIdAsync(id);

        repository.Delete(contact);
        await repository.SaveChangesAsync();
    }
}
