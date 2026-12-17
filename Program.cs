using Clinic_Mangement_system;
using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.Profiles;
using Clinic_Mangement_system.Repository.Class;
using Clinic_Mangement_system.Repository.Contract;
using Clinic_Mangement_system.Service.Class;
using Clinic_Mangement_system.Service.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IClinicService,ClinicService >();
builder.Services.AddScoped<IDoctorService, DoctorService >();
builder.Services.AddScoped<IDoctorRepository, DoctorsRepository >();

builder.Services.AddAutoMapper(Config =>
{
    Config.AddProfile(new MappingProfiles());
});
builder.Services.AddDbContext<ClinicDbContext>(config =>
{
    config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
var app = builder.Build();
await app.MigrateandSeedAsync();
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
