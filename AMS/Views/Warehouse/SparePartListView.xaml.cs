using AMS.Models.Warehouse.SpareParts;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class SparePartListView : UserControl
	{
		private readonly SparePartService _service;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _isManagementMode;

		public string DisplayName => _isManagementMode ? "Manage Spare Parts" : "Spare Parts";

		public SparePartListView(bool isManagementMode = false)
		{
			InitializeComponent();

			_service = App.ServiceProvider!
				.GetRequiredService<SparePartService>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_isManagementMode = isManagementMode && _currentUserService.CanManageWarehouse;

			if (!_isManagementMode)
			{
				ActionPanel.Visibility = Visibility.Collapsed;
			}

			LoadData();
		}

		private void LoadData()
		{
			var data = _service.GetAll();

			PartsGrid.ItemsSource = null;
			PartsGrid.ItemsSource = data;
			PartsGrid.SelectedItem = null;
			PartDetailHost.Content = null;
		}

		private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			var text = SearchBox.Text?.ToLower() ?? "";

			var data = _service.GetAll()
				.Where(p =>
					(p.SerialNumber != null && p.SerialNumber.ToLower().Contains(text)) ||
					(p.SparePartType != null && p.SparePartType.Name.ToLower().Contains(text)))
				.ToList();

			PartsGrid.ItemsSource = data;
			PartsGrid.SelectedItem = null;
			PartDetailHost.Content = null;
		}

		private void PartsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (PartsGrid.SelectedItem is not SparePart part)
			{
				PartDetailHost.Content = null;
				return;
			}

			PartDetailHost.Content = new SparePartInlineView(part.Id);
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			var window = new SparePartWindow();

			if (window.ShowDialog() == true)
				LoadData();
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (PartsGrid.SelectedItem is not SparePart part)
				return;

			var window = new SparePartWindow(part);

			if (window.ShowDialog() == true)
				LoadData();
		}
	}
}