using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Aircraft
{
	public partial class AircraftMenuView : UserControl
	{
		private readonly CurrentUserService _currentUserService;

		public string DisplayName => "Aircraft";

		public AircraftMenuView()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageAircraft)
			{
				ManageFleetButton.Visibility = Visibility.Collapsed;
			}
		}

		private void AircraftList_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new AircraftListView(false));
		}

		private void ManageFleet_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new AircraftListView(true));
		}
	}
}