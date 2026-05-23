using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Services;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace AMS.Views.Maintenance
{
	public partial class WorkPackageListWindow : UserControl
	{
		public string DisplayName => "Work Packages";

		private readonly AMSDbContext _context;
		private readonly WorkPackageService _service;

		public WorkPackageListWindow()
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<WorkPackageService>();

			LoadData();
		}

		private void LoadData()
		{
			var packages = _context.WorkPackages
				.Include(wp => wp.WorkTasks)
				.Include(wp => wp.AircraftModel)
				.ToList();

			WorkPackagesDataGrid.ItemsSource = packages;
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			var window = new WorkPackageWindow();

			if (window.ShowDialog() == true)
				LoadData();
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (WorkPackagesDataGrid.SelectedItem is not WorkPackage wp)
			{
				MessageBox.Show("Select a Work Package first");
				return;
			}

			var window = new WorkPackageWindow(wp);

			if (window.ShowDialog() == true)
				LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (sender is not FrameworkElement fe || fe.Tag is not int id)
				return;

			var isUsed = _context.MaintenanceTasks
				.Any(t => t.WorkPackageId == id);

			if (isUsed)
			{
				MessageBox.Show("Cannot delete: Work Package is in use");
				return;
			}

			_service.Delete(id);
			LoadData();
		}

		private void WorkPackagesDataGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (WorkPackagesDataGrid.SelectedItem is not WorkPackage package)
				return;

			var window = new WorkPackageWindow(package);

			window.ShowDialog();

			LoadData();
		}
	}
}