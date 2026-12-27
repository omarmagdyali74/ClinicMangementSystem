using ClinicMangementSystem;
using ClinicMangementSystem.Context;
using ClinicMangementSystem.DTOs.Patients;
using ClinicMangementSystem.Exeptions;
using ClinicMangementSystem.Mapping;
using ClinicMangementSystem.Repositories.Classes;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Classes;
using ClinicMangementSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IDoctorsRepository,DoctorsRepository>();
builder.Services.AddScoped<IAppointmentRepository,AppointmentRepository>();
builder.Services.AddScoped<IAppointmentService,AppointmentService>();

builder.Services.AddScoped<IDoctorsService,DoctorsService>();
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDTO>();

builder.Services.AddAutoMapper(Options =>
{
    Options.AddProfile(new MappingProfile());
});
builder.Services.AddExceptionHandler<GlobalExpetionHandler>().AddProblemDetails();

builder.Services.AddDbContext<ClinicDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("Defualtconnection"));
});
var app = builder.Build();
await app.MigrationAsync();
app.UseExceptionHandler();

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
