using AMS.Data;
using AMS.Models.Aircraft;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;

namespace AMS.Views.Aircraft
{
	public partial class AircraftModelListWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly AircraftModelService _service;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _canManageAircraft;

		public AircraftModelListWindow()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_canManageAircraft = _currentUserService.CanManageAircraft;

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<AircraftModelService>();

			LoadData();
		}

		private void LoadData()
		{
			ModelsDataGrid.ItemsSource = _service.GetAll();
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft models.");
				return;
			}

			var window = new AircraftModelWindow();

			if (window.ShowDialog() == true)
				LoadData();
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft models.");
				return;
			}

			if (ModelsDataGrid.SelectedItem is not AircraftModel model)
			{
				MessageBox.Show("Select a model first.");
				return;
			}

			var window = new AircraftModelWindow(model);

			if (window.ShowDialog() == true)
				LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft models.");
				return;
			}

			if (sender is not FrameworkElement fe || fe.Tag is not int id)
				return;

			var isUsed = _context.Aircraft.Any(a => a.AircraftModelId == id)
				|| _context.WorkTasks.Any(w => w.AircraftModelId == id)
				|| _context.WorkPackages.Any(wp => wp.AircraftModelId == id);

			if (isUsed)
			{
				MessageBox.Show("Cannot delete: model is in use.");
				return;
			}

			_service.Delete(id);
			LoadData();
		}
	}
}