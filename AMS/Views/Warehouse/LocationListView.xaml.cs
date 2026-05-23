using AMS.Models.Warehouse.Locations;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class LocationListView : UserControl
	{
		private readonly WarehouseLocationService _service;

		public string DisplayName => "Locations";

		public LocationListView()
		{
			InitializeComponent();

			_service = App.ServiceProvider!
				.GetRequiredService<WarehouseLocationService>();

			LoadData();
		}

		private void LoadData()
		{
			LocationsGrid.ItemsSource = _service.GetAll();
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			var w = new LocationWindow();
			if (w.ShowDialog() == true) LoadData();
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (LocationsGrid.SelectedItem is not WarehouseLocation loc)
				return;

			var w = new LocationWindow(loc);
			if (w.ShowDialog() == true) LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (LocationsGrid.SelectedItem is not WarehouseLocation loc)
				return;

			if (MessageBox.Show("Delete location?", "Confirm",
				MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				return;

			_service.Delete(loc.Id);
			LoadData();
		}
	}
}