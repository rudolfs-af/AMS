using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Maintenance
{

	public partial class WorkTaskListWindow : UserControl
	{
		public string DisplayName => "Work Tasks";
		private readonly WorkTaskService _service;
		private readonly AMSDbContext _context;
		private readonly WorkTask? _workTask;
		public WorkTaskListWindow()
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<WorkTaskService>();

			LoadData();
		}

		private void LoadData()
		{
			WorkTasksDataGrid.ItemsSource = _service.GetAll();
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			var window = new WorkTaskWindow();
			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button btn && btn.Tag is int id)
			{
				var task = _context.WorkTasks.Find(id);

				if (task == null)
					return;

				var isUsedInTasks = _context.MaintenanceTaskWorkTasks
					.Any(x => x.WorkTaskId == id);

				var isUsedInPackages = _context.WorkPackages
					.Any(wp => wp.WorkTasks.Any(wt => wt.Id == id));

				if (isUsedInTasks || isUsedInPackages)
				{
					MessageBox.Show("Cannot delete: WorkTask is in use.");
					return;
				}

				_context.WorkTasks.Remove(task);
				_context.SaveChanges();

				LoadData();
			}
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (WorkTasksDataGrid.SelectedItem is not WorkTask selected)
			{
				MessageBox.Show("Select a WorkTask first.");
				return;
			}

			var window = new WorkTaskWindow(selected);

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void WorkTaskDataGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (WorkTasksDataGrid.SelectedItem is not WorkTask task)
				return;

			var window = new WorkTaskWindow(task);

			window.ShowDialog();

			LoadData();
		}
	}
}
