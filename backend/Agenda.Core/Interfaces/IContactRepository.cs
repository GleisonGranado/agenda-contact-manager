
using Agenda.Core.Entities;

namespace Agenda.Core.Interfaces;

public interface IContactRepository
{
    Task<IReadOnlyList<Contact>> GetAllAsync();

    Task<Contact?> GetByIdAsync(Guid id);

    Task<bool> EmailExistsAsync(string email, Guid? ignoredContactId = null);

    Task AddAsync(Contact contact);

    void Update(Contact contact);

    void Delete(Contact contact);

    Task SaveChangesAsync();
}
