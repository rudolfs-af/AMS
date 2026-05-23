using System.Configuration;
using System.Windows;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using AMS.Data;
using AMS.Data.Seed;
using AMS.Services;
using AMS.Views;

namespace AMS
{
	public partial class App : Application
	{
		public static IServiceProvider? ServiceProvider { get; private set; }

		protected override void OnStartup(StartupEventArgs e)
		{
			ShutdownMode = ShutdownMode.OnExplicitShutdown;

			var services = new ServiceCollection();

			services.AddDbContext<AMSDbContext>(options =>
				options.UseSqlServer(
					ConfigurationManager.ConnectionStrings["AMSDb"].ConnectionString));

			services.AddSingleton<CurrentUserService>();

			services.AddScoped<FlightService>();
			services.AddScoped<MaintenanceTaskService>();
			services.AddScoped<WorkTaskService>();
			services.AddScoped<AircraftModelService>();
			services.AddScoped<WorkPackageService>();
			services.AddScoped<PersonnelService>();
			services.AddScoped<ConsumableService>();
			services.AddScoped<WarehouseLocationService>();
			services.AddScoped<ToolService>();
			services.AddScoped<ToolAssignmentService>();
			services.AddScoped<SparePartService>();

			ServiceProvider = services.BuildServiceProvider();

			using (var scope = ServiceProvider.CreateScope())
			{
				var context = scope.ServiceProvider.GetRequiredService<AMSDbContext>();
				DbSeeder.Seed(context);
			}

			var loginWindow = new LoginWindow();
			var loginResult = loginWindow.ShowDialog();

			if (loginResult == true)
			{
				var mainWindow = new AMS.Views.MainWindow();
				MainWindow = mainWindow;
				ShutdownMode = ShutdownMode.OnMainWindowClose;
				mainWindow.Show();
				mainWindow.Activate();
			}
			else
			{
				Shutdown();
			}
		}
	}
}