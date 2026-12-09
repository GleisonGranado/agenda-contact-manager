using Agenda.API.Controllers;
using Agenda.Core.Interfaces;
using Agenda.Core.Services;
using Agenda.Infrastructure.Data;
using Agenda.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Agenda.API.DTOs;
using Agenda.API.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(ContactsController).Assembly);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AgendaDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Dependency Injection
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddValidatorsFromAssemblyContaining<ContactRequestValidator>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("VueFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("VueFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
