
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using SmartCertify.API.Filters;
using SmartCertify.Application;
using SmartCertify.Application.DTOValidations;
using SmartCertify.Application.Interfaces.Courses;
using SmartCertify.Application.Services;
using SmartCertify.Infrastructure;


namespace SmartCertify.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var configuration = builder.Configuration;


            builder.Services.AddDbContext<SmartCertifyContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext"), providerOptions => providerOptions.EnableRetryOnFailure());
            });



            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            }).ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;

            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddAutoMapper(cfg=>
            {
                cfg.AddMaps(typeof(MappingProfile));
            });

            builder.Services.AddValidatorsFromAssemblyContaining<CreateCourseValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<UpdateCourseValidator>();


            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("default", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin();

                });
            });

            var app = builder.Build();
            app.UseCors("default");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.WithTitle("My API");
                    options.WithTheme(ScalarTheme.BluePlanet);
                    options.WithSidebar(false);
                });

                app.UseSwaggerUi(options =>
                { options.DocumentPath = "openapi/v1.json"; });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
