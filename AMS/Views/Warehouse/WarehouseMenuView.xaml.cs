using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class WarehouseMenuView : UserControl
	{
		private readonly CurrentUserService _currentUserService;

		public WarehouseMenuView()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			UpdateVisibility();
		}

		public string DisplayName => "Warehouse";

		private void UpdateVisibility()
		{
			var canManage = _currentUserService.CanManageWarehouse;

			ManageConsumablesButton.Visibility = canManage
				? Visibility.Visible
				: Visibility.Collapsed;

			ManageToolsButton.Visibility = canManage
				? Visibility.Visible
				: Visibility.Collapsed;

			ManageSparePartsButton.Visibility = canManage
				? Visibility.Visible
				: Visibility.Collapsed;
		}

		private void Consumables_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new ConsumableListView(false));
		}

		private void ManageConsumables_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new ConsumableListView(true));
		}

		private void Tools_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new ToolListView(false));
		}

		private void ManageTools_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new ToolListView(true));
		}

		private void Locations_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new LocationListView());
		}

		private void SpareParts_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new SparePartListView(false));
		}

		private void ManageSpareParts_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new SparePartListView(true));
		}
	}
}