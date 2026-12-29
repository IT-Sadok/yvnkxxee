using Microsoft.EntityFrameworkCore;
using PropertyAdmin.Api.Extensions;
using PropertyAdmin.Application.Extensions;
using PropertyAdmin.Infrastructure.Extensions;
using PropertyAdmin.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.Run();

