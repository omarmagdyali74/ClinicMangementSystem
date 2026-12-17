using ClinicMangementSystem;
using ClinicMangementSystem.Context;
using ClinicMangementSystem.Mapping;
using ClinicMangementSystem.Repositories.Classes;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Classes;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IDoctorsRepository,DoctorsRepository>();



builder.Services.AddScoped<IDoctorsService,DoctorsService>();
builder.Services.AddScoped<IClinicService, ClinicService>();

builder.Services.AddAutoMapper(Options =>
{
    Options.AddProfile(new MappingProfile());
});


builder.Services.AddDbContext<ClinicDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("Defualtconnection"));
});
var app = builder.Build();
await app.MigrationAsync();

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
