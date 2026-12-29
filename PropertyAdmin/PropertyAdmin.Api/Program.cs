using Microsoft.AspNetCore.WebSockets;
using Microsoft.EntityFrameworkCore;
using PropertyAdmin.Application.Mediator;
using PropertyAdmin.Application.Mediator.Interfaces;
using PropertyAdmin.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IMediator, Mediator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();    

builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();

