using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Maintenance
{
	public partial class MaintenanceMenuView : UserControl
	{
		private readonly CurrentUserService _currentUserService;

		public MaintenanceMenuView()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageMaintenance)
			{
				ManageTasksButton.Visibility = Visibility.Collapsed;
			}
		}

		public string DisplayName => "Maintenance";

		private void UpdateVisibility()
		{
			ManageTasksButton.Visibility = _currentUserService.CanManageMaintenance
				? Visibility.Visible
				: Visibility.Collapsed;
		}

		private void Tasks_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new MaintenanceTaskListView());
		}

		private void ManageTasks_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new MaintenanceTaskListView());
		}

		private void WorkTasks_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new WorkTaskListWindow());
		}

		private void WorkPackages_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new WorkPackageListWindow());
		}
	}
}