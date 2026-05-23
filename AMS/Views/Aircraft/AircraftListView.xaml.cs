using AMS.Data;
using AMS.Models.Aircraft;
using AMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

using AircraftModel = AMS.Models.Aircraft.Aircraft;

namespace AMS.Views.Aircraft
{
	public partial class AircraftListView : UserControl
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _isManagementMode;

		public string DisplayName => _isManagementMode ? "Manage Fleet" : "Fleet";

		public AircraftListView(bool isManagementMode = false)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_isManagementMode = isManagementMode && _currentUserService.CanManageAircraft;

			TitleText.Text = _isManagementMode ? "MANAGE FLEET" : "FLEET";

			if (!_isManagementMode)
			{
				AddButton.Visibility = Visibility.Collapsed;
				DeactivateButton.Visibility = Visibility.Collapsed;
				ActivateButton.Visibility = Visibility.Collapsed;
				DeleteButton.Visibility = Visibility.Collapsed;
				ColLandings.Visibility = Visibility.Collapsed;
				ColActive.Visibility = Visibility.Collapsed;
			}

			LoadData();
		}

		private void LoadData()
		{
			var query = _context.Aircraft
				.Include(a => a.AircraftModel);

			AircraftDataGrid.ItemsSource = (_isManagementMode
				? query
				: query.Where(a => a.IsActive))
				.ToList();
		}

		private void AircraftDataGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (AircraftDataGrid.SelectedItem is AircraftModel aircraft)
			{
				var window = new AircraftWindow(aircraft);
				window.ShowDialog();

				LoadData();
			}
		}

		private void AddAircraft_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			var window = new AircraftWindow();
			window.ShowDialog();

			LoadData();
		}

		private void ActivateAircraft_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (AircraftDataGrid.SelectedItem is not AircraftModel aircraft)
				return;

			aircraft.IsActive = true;
			_context.SaveChanges();

			LoadData();
		}

		private void DeactivateAircraft_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (AircraftDataGrid.SelectedItem is not AircraftModel aircraft)
			{
				MessageBox.Show("Select an aircraft to deactivate.");
				return;
			}

			var confirm = MessageBox.Show(
				$"Deactivate aircraft {aircraft.Registration}?",
				"Confirm",
				MessageBoxButton.YesNo);

			if (confirm != MessageBoxResult.Yes)
				return;

			aircraft.IsActive = false;
			_context.SaveChanges();

			LoadData();
		}

		private void DeleteAircraftPermanent_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (AircraftDataGrid.SelectedItem is not AircraftModel aircraft)
			{
				MessageBox.Show("Select an aircraft to DELETE");
				return;
			}

			var hasTasks = _context.MaintenanceTasks
				.Any(t => t.AircraftId == aircraft.Id);

			if (hasTasks)
			{
				MessageBox.Show("Cannot DELETE aircraft with maintenance history");
				return;
			}

			var confirm = MessageBox.Show(
				$"PERMANENTLY DELETE {aircraft.Registration}?",
				"WARNING",
				MessageBoxButton.YesNo);

			if (confirm != MessageBoxResult.Yes)
				return;

			_context.Aircraft.Remove(aircraft);
			_context.SaveChanges();

			LoadData();
		}
	}
}