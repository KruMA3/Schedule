using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using RestAPI.Services;
using RestAPI.Services.Export;
using RestAPI.Services.Generation;
using ScheduleGenerator;
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Generation;
using ScheduleGenerator.Optimization;
using ScheduleGenerator.Preparation;
using ScheduleGenerator.Validation;
using Serilog;
using System.Text.Json.Serialization;

namespace RestAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(
                    "logs/restapi-.log",
                    rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // PDF
                QuestPDF.Settings.License =
                    QuestPDF.Infrastructure.LicenseType.Community;

                // Logging
                builder.Host.UseSerilog();

                // Database
                var connectionString =
                    builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException(
                        "Строка подключения 'DefaultConnection' не найдена.");

                builder.Services.AddDbContext<ScheduleDbContext>(options =>
                    options.UseMySql(
                        connectionString,
                        new MySqlServerVersion(new Version(8, 0, 30))));

                // Application services
                builder.Services.AddScoped<DisciplinesService>();
                builder.Services.AddScoped<GroupService>();
                builder.Services.AddScoped<RoomsService>();
                builder.Services.AddScoped<ScheduleService>();
                builder.Services.AddScoped<SubstitutionService>();
                builder.Services.AddScoped<TypeRoomsService>();
                builder.Services.AddScoped<SectorsService>();
                builder.Services.AddScoped<RolesService>();
                builder.Services.AddScoped<TeacherSubjectsService>();
                builder.Services.AddHttpClient<TeacherService>();
                builder.Services.AddScoped<PdfExportService>();

                // Schedule Generator: Calendar
                builder.Services.AddScoped<StudyCalendarService>();

                // Schedule Generator: Constraints
                builder.Services.AddScoped<HardConstraints>();

                // Schedule Generator: Preparation
                builder.Services.AddScoped<LessonPreparationService>();
                builder.Services.AddScoped<LessonTaskPreparationService>();
                builder.Services.AddScoped<LessonWeekDistributionService>();
                builder.Services.AddScoped<LessonCandidatePreparationService>();
                builder.Services.AddScoped<LessonRoomCandidatePreparationService>();

                // Schedule Generator: Validation
                builder.Services.AddScoped<GenerationRequestValidator>();
                builder.Services.AddScoped<LessonCandidateValidationService>();
                builder.Services.AddScoped<LessonRoomCandidateValidationService>();
                builder.Services.AddScoped<LessonPlacementValidationService>();

                builder.Services.AddScoped<LessonPlacementScoringService>();

                // Schedule Generator: Generation
                builder.Services.AddScoped<SchedulePlacementService>();
                builder.Services.AddScoped<ScheduleGeneratorService>();

                // Schedule Generator: REST API integration
                builder.Services.AddScoped<GenerationRequestFactory>();
                builder.Services.AddScoped<ScheduleConfirmationService>();

                // Controllers and JSON
                builder.Services.AddControllers().AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter());

                    options.JsonSerializerOptions.ReferenceHandler =
                        ReferenceHandler.IgnoreCycles;
                });

                builder.Services.AddRazorPages();

                // Swagger
                builder.Services.AddEndpointsApiExplorer();

                builder.Services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc("v1",
                        new Microsoft.OpenApi.Models.OpenApiInfo
                        {
                            Title = "StudyBD API — Расписание",
                            Version = "v1",
                            Description =
                                "REST API для ИС «Компьютерное оборудование учебного заведения»"
                        });
                });

                var app = builder.Build();

                // Swagger
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();

                    app.UseSwaggerUI(options =>
                    {
                        options.SwaggerEndpoint(
                            "/swagger/v1/swagger.json",
                            "StudyBD API v1");

                        options.RoutePrefix = "swagger";
                    });
                }
                else
                {
                    app.UseExceptionHandler("/Error");
                    app.UseHsts();
                }

                // Middleware
                app.UseHttpsRedirection();

                app.UseDefaultFiles();
                app.UseStaticFiles();

                app.UseRouting();
                app.UseAuthorization();

                // Health check
                app.MapGet("/api/health", () =>
                {
                    return Results.Ok(new
                    {
                        status = "Online",
                        message = "REST API работает корректно"
                    });
                });

                // Database health check
                app.MapGet("/api/health/database",
                    async (ScheduleDbContext db) =>
                    {
                        try
                        {
                            bool canConnect =
                                await db.Database.CanConnectAsync();

                            if (!canConnect)
                            {
                                return Results.Json(new
                                {
                                    status = "Disconnected",
                                    message =
                                        "Не удалось подключиться к базе данных"
                                }, statusCode: 503);
                            }

                            return Results.Json(new
                            {
                                status = "Connected",
                                message =
                                    "Подключение к базе данных установлено"
                            });
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex, "Ошибка при подключении к БД");

                            return Results.Json(new
                            {
                                status = "Disconnected",
                                message =
                                    "Не удалось подключиться к базе данных"
                            }, statusCode: 503);
                        }
                    });

                // Controllers
                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "RestAPI завершился с ошибкой");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
