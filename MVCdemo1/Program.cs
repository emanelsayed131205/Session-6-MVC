using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVCdemo1.Context;
using MVCdemo1.Profiles;
using MVCdemo1.Reposatories.Classes;
using MVCdemo1.Reposatories.Interfaces;
using MVCdemo1.Services.Classes;
using MVCdemo1.Services.Interfaces;

namespace MVCdemo1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //Navigate ConnectionString ->AppSetting.dev.json -> configration
            builder.Services.AddDbContext<GymDbContext>(Options =>
            {
                //multiple ways of connection string :
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                //Options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //Options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
            }); //add DBContext to the application container 
            //add service IPlanReposatory to container 
            builder.Services.AddScoped<IplanReposatory,Planareposatory>();
            //add Imembershipreposatory to container
            builder.Services.AddScoped<IMembershipReposatory, MembershipReposatory>();
            builder.Services.AddScoped<IPlanServices, PlanService>();
            //member service
            builder.Services.AddScoped<IMemberReposatory, MemberReposatory>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            //auto mapper
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile(new MappingProfile());
            });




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
            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
