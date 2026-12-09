
using Agenda.Core.Entities;
using Agenda.Core.Interfaces;
using Agenda.Core.Services;
using Moq;

namespace Agenda.Tests.Services;

public class ContactServiceTests
{
    private readonly Mock<IContactRepository> _repositoryMock;
    private readonly ContactService _service;

    public ContactServiceTests()
    {
        _repositoryMock = new Mock<IContactRepository>();
        _service = new ContactService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateContact_WhenEmailIsUnique()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.EmailExistsAsync("joao@email.com", null))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateAsync(
            "João Silva",
            "joao@email.com",
            "19999999999"
        );

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("João Silva", result.Name);
        Assert.Equal("joao@email.com", result.Email);
        Assert.Equal("19999999999", result.Phone);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Contact>()),
            Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );

    }


    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.EmailExistsAsync("joao@email.com", null))
            .ReturnsAsync(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(
                "João Silva",
                "joao@email.com",
                "19999999999"
            )
        );

        Assert.Equal("Este e-mail já está cadastrado.", exception.Message);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Contact>()),
            Times.Never
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }


    [Fact]
    public async Task UpdateAsync_ShouldUpdateContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact(
            "João Silva",
            "joao@email.com",
            "19999999999"
        );

        _repositoryMock
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _repositoryMock
            .Setup(r => r.EmailExistsAsync("joao.novo@email.com", contact.Id))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateAsync(
            contact.Id,
            "João Atualizado",
            "joao.novo@email.com",
            "19988887777"
        );

        // Assert
        Assert.Equal("João Atualizado", result.Name);
        Assert.Equal("joao.novo@email.com", result.Email);
        Assert.Equal("19988887777", result.Phone);

        _repositoryMock.Verify(
            r => r.Update(contact),
            Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }


    [Fact]
    public async Task GetByIdAsync_ShouldThrowException_WhenContactDoesNotExist()
    {
        // Arrange
        var contactId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(contactId))
            .ReturnsAsync((Contact?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetByIdAsync(contactId)
        );

        Assert.Equal("Contact not found.", exception.Message);
    }


    [Fact]
    public async Task DeleteAsync_ShouldDeleteContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact(
            "João Silva",
            "joao@email.com",
            "19999999999"
        );

        _repositoryMock
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        // Act
        await _service.DeleteAsync(contact.Id);

        // Assert
        _repositoryMock.Verify(
            r => r.Delete(contact),
            Times.Once
        );

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

}
