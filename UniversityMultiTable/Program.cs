using DepartmentMultiTable.Services;
using FacultyMultiTable.Services;
using LaboratoryMultiTable.Services;
using Microsoft.EntityFrameworkCore;
using ProfessorMultiTable.Services;
using UniversityMultiTable.Context;
using UniversityMultiTable.Models;
using UniversityMultiTable.Services;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<UniversityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add services to the container.

builder.Services.AddScoped<IBaseService<University>, UniversityService>();
builder.Services.AddScoped<IBaseService<Faculty>, FacultyService>();
builder.Services.AddScoped<IBaseService<Department>, DepartmentService>();
builder.Services.AddScoped<IBaseService<Laboratory>, LaboratoryService>();
builder.Services.AddScoped<ProfessorService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
