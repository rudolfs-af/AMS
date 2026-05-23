using AMS.Models.Warehouse.Items;
using AMS.Services;
using AMS.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Warehouse
{
	public partial class ToolListView : UserControl
	{
		private readonly ToolService _service;
		private readonly ToolAssignmentService _assignmentService;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _isManagementMode;

		public string DisplayName => "Tools";

		public ToolListView(bool isManagementMode = false)
		{
			InitializeComponent();

			_service = App.ServiceProvider!
				.GetRequiredService<ToolService>();

			_assignmentService = App.ServiceProvider!
				.GetRequiredService<ToolAssignmentService>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_isManagementMode = isManagementMode && _currentUserService.CanManageWarehouse;

			if (!_isManagementMode)
			{
				ActionPanel.Visibility = Visibility.Collapsed;
				ActiveColumn.Visibility = Visibility.Collapsed;
			}

			LoadData();
		}

		private void LoadData()
		{
			var data = _service.GetAll(_isManagementMode);

			ToolsGrid.ItemsSource = null;
			ToolsGrid.ItemsSource = data;
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			var window = new ToolWindow();

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ToolsGrid.SelectedItem is not Tool item)
				return;

			var window = new ToolWindow(item);

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Deactivate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ToolsGrid.SelectedItem is not Tool item)
				return;

			_service.SetActive(item.Id, false);
			LoadData();
		}

		private void Activate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ToolsGrid.SelectedItem is not Tool item)
				return;

			_service.SetActive(item.Id, true);
			LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (ToolsGrid.SelectedItem is not Tool item)
				return;

			var result = MessageBox.Show(
				"Delete selected tool permanently?",
				"Confirm Delete",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			_service.Delete(item.Id);
			LoadData();
		}

		private void Return_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if ((sender as FrameworkElement)?.DataContext is not Tool tool)
				return;

			try
			{
				_assignmentService.ReturnToolByToolId(tool.Id);
				LoadData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}