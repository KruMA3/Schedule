using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace RestAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<DbContext>(options =>
            options.UseMySql(
            "server=127.0.0.1;uid=root;pwd=;database=TaskManager;",
            new MySqlServerVersion(new Version(8, 0, 11))
            )
            );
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
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
