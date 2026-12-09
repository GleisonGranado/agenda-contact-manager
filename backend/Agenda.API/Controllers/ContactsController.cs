
using Agenda.API.DTOs;
using Agenda.Core.Entities;
using Agenda.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController(
    IContactService contactService,
    IValidator<ContactRequest> validator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contacts = await contactService.GetAllAsync();

        var response = contacts.Select(MapToResponse);

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var contact = await contactService.GetByIdAsync(id);

            return Ok(MapToResponse(contact));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Contato não encontrado." });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(ContactRequest request)
    {
        var validation = await validator.ValidateAsync(request);

        if (!validation.IsValid)
        {
            return BadRequest(new
            {
                errors = validation.Errors.Select(error => new
                {
                    field = error.PropertyName,
                    message = error.ErrorMessage
                })
            });
        }

        try
        {
            var contact = await contactService.CreateAsync(
                request.Name,
                request.Email,
                request.Phone
            );

            var response = MapToResponse(contact);

            return CreatedAtAction(
                nameof(GetById),
                new { id = response.Id },
                response
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ContactRequest request)
    {
        var validation = await validator.ValidateAsync(request);

        if (!validation.IsValid)
        {
            return BadRequest(new
            {
                errors = validation.Errors.Select(error => new
                {
                    field = error.PropertyName,
                    message = error.ErrorMessage
                })
            });
        }

        try
        {
            var contact = await contactService.UpdateAsync(
                id,
                request.Name,
                request.Email,
                request.Phone
            );

            return Ok(MapToResponse(contact));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Contato não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await contactService.DeleteAsync(id);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Contato não encontrado." });
        }
    }

    private static ContactResponse MapToResponse(Contact contact)
    {
        return new ContactResponse
        {
            Id = contact.Id,
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone
        };
    }
}
