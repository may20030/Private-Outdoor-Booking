using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using QuickBookApp.BookingDbContext;
using QuickBookApp.Data;
using QuickBookApp.Middleware;
using QuickBookApp.Models;
using QuickBookApp.Services;
using QuickBookApp.Services.Implementations.ImageService;
using QuickBookApp.Services.Implementations.SpaceService;
using QuickBookApp.Services.Interfaces.IImageService;
using QuickBookApp.Services.Interfaces.ISpaceService;

namespace QuickBookApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DB")));
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IBookingHistoryService, BookingHistoryService>();
            builder.Services.AddScoped<IImageService, ImageService>();
            builder.Services.AddScoped<ISpaceService, SpaceService>();

            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders()
                .AddRoles<IdentityRole>();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

                DbSeeder.SeedRolesAsync(roleManager).GetAwaiter().GetResult();
                DbSeeder.SeedAdminAsync(userManager).GetAwaiter().GetResult();
            }
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();
            //app.UseMiddleware<LoggingMiddleware>();
            //app.UseMiddleware<MaxBookingsMiddleware>();

            //app.UseMiddleware<SmartIpBlockMiddleware>();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
