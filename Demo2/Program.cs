using BLL.Comman.Services.AttachmentServices;
using BLL.Services.EmailSetting;
using BLL.Services.Employees;
using DAL.Data;
using DAL.Entities.Identity;
using DAL.Repositories;
using DAL.UnitOfWork;
using Demo2.Controllers;
using Demo2.Services.Department;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Web.Helpers;
using Presentation_Layer.Mapping.Profiles;
using Presentation_Layer.Setting;


namespace Demo2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.Configure<TwiloSetting>(builder.Configuration.GetSection("Twilio"));

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseLazyLoadingProxies();
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString); // Fix the issue here

            });

            //builder.Services.AddScoped<IDepartmentRepository, DepartmentRepositor>();
            //builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddTransient<ISMS,SMSServices>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IDepartmentServices1, DepartmentServices>();
            builder.Services.AddScoped<IEmployeeServices, EmployeeServices>();
            builder.Services.AddAutoMapper(m => m.AddProfile(new Mapping_Profiles()));
            builder.Services.AddTransient<IAttachmentServices, AttachmentServices>();
            builder.Services.AddScoped<IEmailSetting, EmailSettings>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.Password.RequireLowercase=true;
                option.Password.RequireUppercase=true;
                option.Password.RequireDigit=true;
                option.Password.RequireNonAlphanumeric=true;
                option.Password.RequiredLength=6;
            }).AddDefaultTokenProviders()
                .AddEntityFrameworkStores<ApplicationDbContext>();


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.AccessDeniedPath = "/Home/Error";
                options.LogoutPath = "/Account/Login";
                options.LoginPath = "/Account/Login";
            })
            .AddGoogle(options =>
            {
                options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
                options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
            });



            //builder.Services.AddAuthentication(o =>
            //{
            //    o.DefaultAuthenticateScheme = FacebookDefaults.AuthenticationScheme;
            //    o.DefaultChallengeScheme = FacebookDefaults.AuthenticationScheme;

            //}).AddFacebook(o =>
            //{
            //    o.ClientId = builder.Configuration["Authentication:Facebook:ClientId"];
            //    o.ClientSecret = builder.Configuration["Authentication:Facebook:ClientSecret"];
            //});




            // Add this line


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
