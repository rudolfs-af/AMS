using AMS.Models.Warehouse.Items;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class ConsumableListView : UserControl
	{
		public string DisplayName => _isManagementMode
			? "Manage Consumables"
			: "Consumables";

		private readonly ConsumableService _service;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _isManagementMode;

		public ConsumableListView(bool isManagementMode = false)
		{
			InitializeComponent();

			_service = App.ServiceProvider!
				.GetRequiredService<ConsumableService>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_isManagementMode =
				isManagementMode &&
				_currentUserService.CanManageWarehouse;

			if (!_isManagementMode)
			{
				ActionPanel.Visibility = Visibility.Collapsed;
				ActiveColumn.Visibility = Visibility.Collapsed;
			}

			LoadData();
		}

		private void LoadData()
		{
			ConsumablesGrid.ItemsSource = _service.GetAll(_isManagementMode);
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			var window = new ConsumableWindow();

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ConsumablesGrid.SelectedItem is not ConsumableItem item)
				return;

			var window = new ConsumableWindow(item);

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Deactivate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ConsumablesGrid.SelectedItem is not ConsumableItem item)
				return;

			_service.SetActive(item.Id, false);
			LoadData();
		}

		private void Activate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ConsumablesGrid.SelectedItem is not ConsumableItem item)
				return;

			_service.SetActive(item.Id, true);
			LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ConsumablesGrid.SelectedItem is not ConsumableItem item)
				return;

			var result = MessageBox.Show(
				"Delete selected item permanently?",
				"Confirm Delete",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			_service.Delete(item.Id);
			LoadData();
		}
	}
}