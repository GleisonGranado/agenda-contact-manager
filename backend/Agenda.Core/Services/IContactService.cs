
using Agenda.Core.Entities;

namespace Agenda.Core.Services;

public interface IContactService
{
    Task<IReadOnlyList<Contact>> GetAllAsync();

    Task<Contact> GetByIdAsync(Guid id);

    Task<Contact> CreateAsync(string name, string email, string phone);

    Task<Contact> UpdateAsync(Guid id, string name, string email, string phone);

    Task DeleteAsync(Guid id);
}
