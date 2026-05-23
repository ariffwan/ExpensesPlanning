using ExpensesPlanning.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;

namespace ExpensesPlanning
{
	public class Startup
	{
		public Startup()
		{
			// Load configuration from appsettings.json
			var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json");
			Configuration = builder.Build();
		}

		readonly string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
		public IConfiguration Configuration { get; set; }

		// -------------------------------------------------------------
		// ConfigureServices: Called by the runtime to add services
		// -------------------------------------------------------------
		public void ConfigureServices(IServiceCollection services)
		{
			// Cookie configuration
			services.Configure<CookiePolicyOptions>(options =>
			{
				options.MinimumSameSitePolicy = SameSiteMode.None;
				options.CheckConsentNeeded = context => false;
			});

			// Session setup
			services.AddSession(options =>
			{
				options.Cookie.IsEssential = true;
				options.IdleTimeout = TimeSpan.FromMinutes(180);
			});

			// Controllers & Razor
			services.AddControllers();
			services.AddRazorPages();

			// Add appsetting record
			services.AddSingleton<IConfiguration>(sp => Configuration);

			// Database context setup (PostgreSQL)
			services.AddDbContext<MyDbContext>(options =>
			{
				var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

				options.UseNpgsql(connectionString, builder =>
				{
					builder.EnableRetryOnFailure(3);
				});
			});

			// Localization setup
			services.AddLocalization(option => option.ResourcesPath = "Resources");

			// MVC
			services.AddControllersWithViews();

			// Caching + Session
			services.AddDistributedMemoryCache();
			services.AddSession();

			// CORS policy
			services.AddCors(options =>
			{
				options.AddDefaultPolicy(builder =>
				{
					builder.AllowAnyOrigin()
						   .AllowAnyMethod()
						   .AllowAnyHeader();
				});
			});

			// Handle large form data (optional)
			services.Configure<FormOptions>(options =>
			{
				options.ValueCountLimit = int.MaxValue;
				options.ValueLengthLimit = int.MaxValue;
			});
		}

		// -------------------------------------------------------------
		// Configure: Defines HTTP request pipeline
		// -------------------------------------------------------------
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			else
			{
				app.UseStatusCodePagesWithReExecute("/errorhandler/{0}");
			}

			// Localization
			var supportedCultures = new[]
			{
				new CultureInfo("ms"),
				new CultureInfo("en"),
			};

			app.UseRequestLocalization(new RequestLocalizationOptions
			{
				SupportedCultures = supportedCultures,
				SupportedUICultures = supportedCultures
			});

			// Base path (optional — adjust if needed)
			app.UsePathBase("/CIPM2");

			app.UseStaticFiles();
			app.UseRouting();
			app.UseCors();
			app.UseSession();
			app.UseAuthentication();
			app.UseAuthorization();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapDefaultControllerRoute();
			});

			app.UseHttpsRedirection();

			app.Use((context, next) =>
			{
				return next.Invoke();
			});
		}
	}
}
