using Microsoft.EntityFrameworkCore;
using RestAPI.Services;
using System.Data.Common;

namespace RestAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            
            var connectionString = 
                builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException
                    ("Строка подключения 'DefaultConnection' не найдена.");
            
            builder.Services.AddDbContext<Data.ScheduleDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    new MySqlServerVersion(new Version(8, 0, 30))));


            builder.Services.AddScoped<DisciplinesService>();
            builder.Services.AddScoped<GroupService>();

            builder.Services.AddControllers();
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllers();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
