using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Services;
using AMS.Views.Warehouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Maintenance
{
	public partial class MaintenanceTaskInlineView : UserControl
	{
		private readonly MaintenanceTask _task;
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;

		public MaintenanceTaskInlineView(MaintenanceTask task)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_task = task;

			_context.Entry(_task)
					.Reference(t => t.Aircraft)
					.Query()
					.Include(a => a.AircraftModel)
					.Load();

			DataContext = _task;

			LoadAssignedTools();
			LoadSpareParts();
			LoadWorkTasks();
			LoadPersonnel();
			UpdateButtonVisibility();
			LoadDescription();
		}

		private void OpenFull_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage maintenance tasks.");
				return;
			}

			var window = new MaintenanceTaskWindow(_task);
			window.ShowDialog();
		}

		private void Tools_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage tools.");
				return;
			}

			var currentIds = _context.MaintenanceTaskToolTypes
				.Where(x => x.MaintenanceTaskId == _task.Id)
				.Select(x => x.ToolTypeId)
				.ToList();

			var window = new ToolTypeSelectionWindow(currentIds);

			if (window.ShowDialog() == true)
			{
				var selectedIds = window.SelectedToolTypeIds;

				var existing = _context.MaintenanceTaskToolTypes
					.Where(x => x.MaintenanceTaskId == _task.Id)
					.ToList();

				_context.MaintenanceTaskToolTypes.RemoveRange(existing);

				foreach (var id in selectedIds)
				{
					_context.MaintenanceTaskToolTypes.Add(new MaintenanceTaskToolType
					{
						MaintenanceTaskId = _task.Id,
						ToolTypeId = id
					});
				}

				_context.SaveChanges();
			}
		}

		private void Assign_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage tools.");
				return;
			}

			var window = new ToolAssignmentWindow(_task.Id);
			window.ShowDialog();
		}

		private void SpareParts_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage spare parts.");
				return;
			}

			var window = new SparePartAssignmentWindow(_context, _task.Id);
			window.Owner = Window.GetWindow(this);

			if (window.ShowDialog() == true)
			{
				LoadSpareParts();
				LoadAssignedTools();
			}
		}

		private void LoadSpareParts()
		{
			var parts = _context.SparePartAssignments
				.Where(a => a.MaintenanceTaskId == _task.Id)
				.Include(a => a.SparePart)
				.ThenInclude(p => p.SparePartType)
				.Select(a => a.SparePart)
				.ToList();

			SparePartsList.ItemsSource = parts;
		}

		private void LoadAssignedTools()
		{
			var tools = _context.MaintenanceToolAssignments
				.Where(a => a.MaintenanceTaskId == _task.Id && a.ReturnedAt == null)
				.ToList();

			AssignedToolsList.ItemsSource = tools;
		}

		private void LoadWorkTasks()
		{
			var tasks = _context.MaintenanceTaskWorkTasks
				.Where(x => x.MaintenanceTaskId == _task.Id)
				.Include(x => x.WorkTask)
				.Select(x => x.WorkTask.WorkTaskName)
				.ToList();

			WorkTasksList.ItemsSource = tasks;
		}

		private void LoadPersonnel()
		{
			var personnel = _context.MaintenanceAssignments
				.Where(a => a.MaintenanceTaskId == _task.Id)
				.Include(a => a.Personnel)
				.Select(a => a.Personnel.FirstName + " " + a.Personnel.LastName)
				.ToList();

			PersonnelList.ItemsSource = personnel;
		}

		private void LoadDescription()
		{
			DescriptionText.Text = _task.Description;
		}

		private void UpdateButtonVisibility()
		{
			OpenFullButton.Visibility =
				_currentUserService.CanManageMaintenance
					? Visibility.Visible
					: Visibility.Collapsed;

			ToolsButton.Visibility =
				_currentUserService.CanManageMaintenance
					? Visibility.Visible
					: Visibility.Collapsed;

			AssignToolsButton.Visibility =
				_currentUserService.CanManageWarehouse
					? Visibility.Visible
					: Visibility.Collapsed;

			SparePartsButton.Visibility =
				_currentUserService.CanManageWarehouse
					? Visibility.Visible
					: Visibility.Collapsed;
		}
	}
}