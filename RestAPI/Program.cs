using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using RestAPI.Services;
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
                .WriteTo.File("logs/restapi-.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                builder.Host.UseSerilog();

                var connectionString =
                    builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException(
                        "Строка подключения 'DefaultConnection' не найдена.");

                builder.Services.AddDbContext<ScheduleDbContext>(options =>
                    options.UseMySql(
                        connectionString,
                        new MySqlServerVersion(new Version(8, 0, 30))));

                builder.Services.AddScoped<DisciplinesService>();
                builder.Services.AddScoped<GroupService>();
                builder.Services.AddScoped<RoomsService>();
                builder.Services.AddScoped<ScheduleService>();
                builder.Services.AddScoped<SubstitutionService>();
                builder.Services.AddScoped<TeacherService>();
                builder.Services.AddScoped<TypeRoomsService>();
                builder.Services.AddScoped<SectorsService>();
                builder.Services.AddScoped<RolesService>();
                builder.Services.AddScoped<TeacherSubjectsService>();

                builder.Services.AddControllers().AddJsonOptions(o =>
                {
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                });
                builder.Services.AddRazorPages();

                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = "StudyBD API — Расписание",
                        Version = "v1",
                        Description = "REST API для ИС «Компьютерное оборудование учебного заведения»"
                    });
                });

                var app = builder.Build();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "StudyBD API v1");
                        c.RoutePrefix = "swagger";
                    });
                }
                else
                {
                    app.UseExceptionHandler("/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseRouting();
                app.UseAuthorization();

                app.MapStaticAssets();
                app.MapControllers();
                app.MapRazorPages().WithStaticAssets();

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