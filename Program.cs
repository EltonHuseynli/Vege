using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Vege.Data;
using Vege.Models;

namespace Vege
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 5;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true; ;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            }).AddDefaultTokenProviders().AddEntityFrameworkStores<VegeDbContext>();
            builder.Services.AddDbContext<VegeDbContext>(options =>
            {
                options.UseSqlServer("Server=.;Database=Vega;Trusted_Connection=True;TrustServerCertificate=True;");
            });
            var app = builder.Build();
            app.UseFileServer();
            //Log in Log out mentiqi
            app.UseAuthentication();
            //Rollar
            app.UseAuthorization();
            app.UseRouting();
            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
            );

            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}"
                );

            app.Run();
        }
    }
}
