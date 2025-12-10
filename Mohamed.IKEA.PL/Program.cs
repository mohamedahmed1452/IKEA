using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.BLL.Services.Departments;
using Mohamed.IKEA.BLL.Services.Employees;
using Mohamed.IKEA.DAL.Persistence.Data;
using Mohamed.IKEA.DAL.Persistence.Repositories._Generic;
using Mohamed.IKEA.DAL.Persistence.Repositories.Departments;

namespace Mohamed.IKEA.PL
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddControllersWithViews();
			builder.Services.AddDbContext<ApplicationDbContext>(options =>
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
			builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
			builder.Services.AddScoped<IDepartmentService, DepartmentService>();
			builder.Services.AddScoped<IEmployeeService, EmployeeService>();

			var app = builder.Build();
			#region Update Database

			using var scope = app.Services.CreateScope();
			var services = scope.ServiceProvider;

			try
			{
				// Get the DbContext
				var dbContext = services.GetRequiredService<ApplicationDbContext>();

				// Apply pending migrations
				await dbContext.Database.MigrateAsync();
			}
			catch (Exception ex)
			{
				// Get the logger
				var loggerFactory = services.GetRequiredService<ILoggerFactory>();
				var logger = loggerFactory.CreateLogger<Program>();

				// Log the error
				logger.LogError(ex, "An error occurred while migrating the database.");
			}

			#endregion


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

			app.UseAuthorization();

			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}");

			app.Run();
		}
	}
}
