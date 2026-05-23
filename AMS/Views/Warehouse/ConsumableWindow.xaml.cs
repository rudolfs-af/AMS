using AMS.Data;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.Locations;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class ConsumableWindow : Window
	{
		private readonly ConsumableService _service;
		private readonly CurrentUserService _currentUserService;
		private readonly ConsumableItem? _item;

		public ConsumableWindow(ConsumableItem? item = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage consumables.");
				Close();
				return;
			}

			_service = App.ServiceProvider!
				.GetRequiredService<ConsumableService>();

			_item = item;

			LocationComboBox.ItemsSource = _service.GetLocations();

			if (_item != null)
			{
				PartNumberBox.Text = _item.PartNumber;
				NameBox.Text = _item.Name;
				ManufacturerBox.Text = _item.Manufacturer;
				StockBox.Text = _item.QuantityInStock.ToString();
				MinStockBox.Text = _item.MinimumStockLevel.ToString();

				LocationComboBox.SelectedItem = LocationComboBox.Items
					.Cast<WarehouseLocation>()
					.FirstOrDefault(l => l.Id == _item.WarehouseLocationId);
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
				return;

			if (string.IsNullOrWhiteSpace(PartNumberBox.Text) ||
				string.IsNullOrWhiteSpace(NameBox.Text) ||
				string.IsNullOrWhiteSpace(ManufacturerBox.Text) ||
				LocationComboBox.SelectedItem == null)
			{
				MessageBox.Show("All fields are required.");
				return;
			}

			var location = LocationComboBox.SelectedItem as WarehouseLocation;

			if (location == null)
			{
				MessageBox.Show("Invalid location.");
				return;
			}

			if (_item == null)
			{
				var newItem = new ConsumableItem
				{
					PartNumber = PartNumberBox.Text,
					Name = NameBox.Text,
					Manufacturer = ManufacturerBox.Text,
					WarehouseLocationId = location.Id,
					QuantityInStock = int.TryParse(StockBox.Text, out var q) ? q : 0,
					MinimumStockLevel = int.TryParse(MinStockBox.Text, out var m) ? m : 0,
					IsActive = true
				};

				_service.Create(newItem);
			}
			else
			{
				_item.PartNumber = PartNumberBox.Text;
				_item.Name = NameBox.Text;
				_item.Manufacturer = ManufacturerBox.Text;
				_item.WarehouseLocationId = location.Id;
				_item.QuantityInStock = int.TryParse(StockBox.Text, out var q) ? q : 0;
				_item.MinimumStockLevel = int.TryParse(MinStockBox.Text, out var m) ? m : 0;

				_service.Update(_item);
			}

			DialogResult = true;
			Close();
		}
	}
}