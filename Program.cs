using GymProject.Context;
using GymProject.Profiles;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Classes;
using GymProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add the DbContext To The Application Container
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }); 

            builder.Services.AddScoped<IPlanRepository, PlanRepository>(); //Add the PlanRepository To The Application Container
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>(); //Add the MembershipRepository To The Application Container
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddAutoMapper( o =>
            {
                o.AddProfile(new MappingProfile());
            });


            builder.Services.AddScoped<IPlanServices, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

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
