
using Assignment04.Contexts;
using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.DTOs.PatientDTOs;
using Assignment04.Exceptions;
using Assignment04.Profiles;
using Assignment04.Repository.Class;
using Assignment04.Repository.Interface;
using Assignment04.Services.Class;
using Assignment04.Services.Interface;
using Assignment04.Settings;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

namespace Assignment04
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSerilog((service, logger) =>
            {
                logger.ReadFrom.Configuration(builder.Configuration).ReadFrom.Services(service);
            });

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<ClinicDbContext>(config =>
            {
                config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDTO>();
            builder.Services.AddValidatorsFromAssemblyContaining<UpdatePatientDTO>();

            builder.Services.AddValidatorsFromAssemblyContaining<CreateAppointmentDTO>();

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();

            builder.Services.AddAutoMapper(conf =>
            {
                conf.AddProfile(new AutoMappingProfile());
            } );

            builder.Services.Configure<HolidayApiSettings>(builder.Configuration.GetSection("HolidayApi"));

            builder.Services.AddHttpClient<IHolidayService,  HolidayService>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;
                client.BaseAddress = new Uri(settings.BaseUrl);
                client.Timeout =  TimeSpan.FromSeconds(5);
            });

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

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
        }
    }
}
