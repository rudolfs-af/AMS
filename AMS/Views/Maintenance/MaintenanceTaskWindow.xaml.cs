using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;

using PersonnelModel = AMS.Models.HumanResources.Personnel;

namespace AMS.Views.Maintenance
{
	public partial class MaintenanceTaskWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _canManageMaintenance;

		private readonly MaintenanceTask? _task;
		private readonly AMS.Services.MaintenanceTaskService _service;

		private List<int> _selectedWorkTaskIds = new();
		private List<int> _selectedToolTypeIds = new();
		private bool _isDueDateManuallyChanged = false;
		private bool _isLoading = false;

		public MaintenanceTaskWindow(MaintenanceTask? task = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_canManageMaintenance = _currentUserService.CanManageMaintenance;

			if (!_canManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage maintenance tasks.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<AMS.Services.MaintenanceTaskService>();

			_task = task;

			if (_task == null)
			{
				// CREATE Mode
				TaskCodeTextBlock.Visibility = Visibility.Collapsed;
				TaskCodeLabel.Visibility = Visibility.Collapsed;

				StatusComboBox.SelectedItem = MaintenanceStatus.Planned;

				CreateTaskButton.Content = "Create Task";
				CreateTaskButton.Visibility = Visibility.Visible;
				CreateTaskButton.IsEnabled = true;
			}
			else
			{
				// EDIT Mode
				CreateTaskButton.Content = "Update Task";
			}

			LoadData();

			if (_task != null)
			{
				LoadTaskData();
			}
		}

		// Fields
		private void AircraftComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (AircraftComboBox.SelectedItem is AMS.Models.Aircraft.Aircraft aircraft)
			{
				if (aircraft.AircraftModelId == null)
				{
					WorkPackageComboBox.ItemsSource = null;
					WorkTasksListBox.ItemsSource = null;
					return;
				}

				var modelId = aircraft.AircraftModelId.Value;

				var workPackages = _context.WorkPackages
					.Where(wp => wp.AircraftModelId == modelId)
					.ToList();

				workPackages.Insert(0, new WorkPackage { Id = 0, WorkPackageName = "--- None ---" });

				WorkPackageComboBox.ItemsSource = workPackages;

				WorkTasksListBox.ItemsSource = _context.WorkTasks
					.Where(wt => wt.AircraftModelId == modelId)
					.ToList();
			}
		}

		private void WorkPackageComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			_isDueDateManuallyChanged = false;
			if (_isLoading) return;

			if (AircraftComboBox.SelectedItem is AMS.Models.Aircraft.Aircraft aircraft)
			{
				if (WorkPackageComboBox.SelectedItem is WorkPackage wp && wp.Id != 0)
				{
					var fullWp = _service.GetWorkPackageWithTasks(wp.Id);

					if (fullWp != null)
					{
						var packageTasks = fullWp.WorkTasks.ToList();

						WorkTasksListBox.ItemsSource = packageTasks;

						_selectedWorkTaskIds = packageTasks.Select(wt => wt.Id).ToList();

						WorkTasksListBox.SelectedItems.Clear();

						foreach (var wt in packageTasks)
						{
							WorkTasksListBox.SelectedItems.Add(wt);
						}
					}
				}
				else
				{
					WorkTasksListBox.ItemsSource = _context.WorkTasks
						.Where(wt => wt.AircraftModelId == aircraft.AircraftModelId)
						.ToList();
				}
			}
			else
			{
				WorkTasksListBox.ItemsSource = null;
			}

			int? workPackageId = null;

			if (WorkPackageComboBox.SelectedItem is WorkPackage selectedWp && selectedWp.Id != 0)
			{
				workPackageId = selectedWp.Id;
			}

			var calculatedDue = _service.CalculateDueDate(
				ScheduledDatePicker.SelectedDate ?? DateTime.Now,
				_selectedWorkTaskIds,
				workPackageId
			);

			if (!_isDueDateManuallyChanged && calculatedDue != null)
			{
				DueDatePicker.SelectedDate = calculatedDue.Value;
			}
		}

		private void OpenDescription_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
				return;

			var window = new DescriptionWindow(DescriptionTextBox.Text);

			if (window.ShowDialog() == true)
			{
				DescriptionTextBox.Text = window.DescriptionText;
			}
		}

		private void ScheduledDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			int? workPackageId = null;

			if (_isLoading) return;

			if (WorkPackageComboBox.SelectedItem is WorkPackage wp && wp.Id != 0)
			{
				workPackageId = wp.Id;
			}

			var calculatedDue = _service.CalculateDueDate(
				ScheduledDatePicker.SelectedDate ?? DateTime.Now,
				_selectedWorkTaskIds,
				workPackageId
			);

			if (!_isDueDateManuallyChanged && calculatedDue != null)
			{
				DueDatePicker.SelectedDate = calculatedDue.Value;
			}
		}

		private void DueDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (DueDatePicker.IsKeyboardFocusWithin)
			{
				_isDueDateManuallyChanged = true;
			}
		}

		// Buttons
		private void SelectWorkTasks_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
				return;

			_isDueDateManuallyChanged = false;

			if (_isLoading) return;

			if (AircraftComboBox.SelectedItem is not AMS.Models.Aircraft.Aircraft aircraft)
			{
				MessageBox.Show("Select aircraft first.");
				return;
			}

			var window = new WorkTaskSelectionWindow(aircraft.Id, _selectedWorkTaskIds);

			if (window.ShowDialog() == true)
			{
				_selectedWorkTaskIds = window.SelectedTasks
					.Select(t => t.Id)
					.ToList();

				_selectedToolTypeIds = _service
					.GetToolTypesFromWorkTasks(_selectedWorkTaskIds);

				var selectedTasks = _context.WorkTasks
					.Where(wt => _selectedWorkTaskIds.Contains(wt.Id))
					.ToList();

				WorkTasksListBox.ItemsSource = selectedTasks;

				int? workPackageId = null;

				if (WorkPackageComboBox.SelectedItem is WorkPackage wp && wp.Id != 0)
				{
					workPackageId = wp.Id;
				}

				var calculatedDue = _service.CalculateDueDate(
					ScheduledDatePicker.SelectedDate ?? DateTime.Now,
					_selectedWorkTaskIds,
					workPackageId
				);

				if (!_isDueDateManuallyChanged && calculatedDue != null)
				{
					DueDatePicker.SelectedDate = calculatedDue.Value;
				}
			}
		}

		private void CreateTask_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage maintenance tasks.");
				return;
			}

			try
			{
				if (AircraftComboBox.SelectedItem is not AMS.Models.Aircraft.Aircraft aircraft)
				{
					MessageBox.Show("Please select an aircraft.");
					return;
				}

				int? workPackageId = null;

				if (WorkPackageComboBox.SelectedItem is WorkPackage wp && wp.Id != 0)
				{
					workPackageId = wp.Id;
				}

				var scheduledDate = (ScheduledDatePicker.SelectedDate ?? DateTime.Now).Date;
				var dueDate = DueDatePicker.SelectedDate;

				if (dueDate != null && dueDate < scheduledDate)
				{
					MessageBox.Show("Due Date cannot be earlier than Scheduled Date.");
					return;
				}

				var calculatedDue = _service.CalculateDueDate(
					scheduledDate,
					_selectedWorkTaskIds,
					workPackageId
				);

				if (dueDate != null && calculatedDue != null && dueDate < calculatedDue)
				{
					var result = MessageBox.Show(
						"Selected Due Date is earlier than calculated required time.\nDo you want to proceed?",
						"Warning",
						MessageBoxButton.OKCancel,
						MessageBoxImage.Warning
					);

					if (result == MessageBoxResult.Cancel)
						return;
				}

				MaintenanceTask task;

				if (_task == null)
				{
					task = new MaintenanceTask();
				}
				else
				{
					task = _task;
				}

				task.Description = DescriptionTextBox.Text;
				task.AircraftId = aircraft.Id;
				task.WorkPackageId = workPackageId;
				task.ScheduledDate = scheduledDate;
				task.DueDate = dueDate;
				task.Status = (MaintenanceStatus)StatusComboBox.SelectedItem;

				var personnelIds = PersonnelListBox.SelectedItems
					.Cast<PersonnelModel>()
					.Select(p => p.Id)
					.ToList();

				var selectedWorkTaskIds = _selectedWorkTaskIds;

				if (_task == null)
				{
					_service.CreateTask(task, personnelIds, selectedWorkTaskIds, _selectedToolTypeIds);
				}
				else
				{
					_service.UpdateTask(task, personnelIds, selectedWorkTaskIds, _selectedToolTypeIds);
				}

				var message = _task == null
					? $"Maintenance task created: {task.TaskCode}"
					: $"Maintenance task updated: {task.TaskCode}";

				if (_task == null)
				{
					TaskCodeTextBlock.Visibility = Visibility.Visible;
					TaskCodeLabel.Visibility = Visibility.Visible;
					TaskCodeTextBlock.Text = task.TaskCode;
				}

				MessageBox.Show(message);

				if (_task != null)
				{
					Close();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
			}
		}

		private void OpenAircraftModels_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
				return;

			var window = new AMS.Views.Aircraft.AircraftModelListWindow();
			window.ShowDialog();
		}

		private void ManageToolTypes_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
				return;

			var window = new ToolTypeSelectionWindow(_selectedToolTypeIds);

			if (window.ShowDialog() == true)
			{
				_selectedToolTypeIds = window.SelectedToolTypeIds;
			}
		}

		private void AssignTools_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
				return;

			if (_task == null)
			{
				MessageBox.Show("Save task first before assigning tools.");
				return;
			}

			var window = new ToolAssignmentWindow(_task.Id);
			window.ShowDialog();
		}

		// Data
		public void LoadData()
		{
			AircraftComboBox.ItemsSource = _context.Aircraft.ToList();

			var workPackages = _context.WorkPackages.ToList();
			workPackages.Insert(0, new WorkPackage { Id = 0, WorkPackageName = "--- None ---" });

			WorkTasksListBox.ItemsSource = null;

			PersonnelListBox.ItemsSource = _context.Personnel
				.OrderBy(p => p.LastName)
				.ThenBy(p => p.FirstName)
				.ToList();
			StatusComboBox.ItemsSource = Enum.GetValues(typeof(MaintenanceStatus));
		}

		private void LoadTaskData()
		{
			_isLoading = true;
			_isDueDateManuallyChanged = true;

			TaskCodeTextBlock.Text = _task.TaskCode;
			DescriptionTextBox.Text = _task.Description;
			ScheduledDatePicker.SelectedDate = _task.ScheduledDate;
			DueDatePicker.SelectedDate = _task.DueDate;
			StatusComboBox.SelectedItem = _task.Status;

			AircraftComboBox.SelectedItem =
				AircraftComboBox.ItemsSource
				.Cast<AMS.Models.Aircraft.Aircraft>()
				.FirstOrDefault(a => a.Id == _task.AircraftId);

			if (_task.WorkPackageId != null)
			{
				WorkPackageComboBox.SelectedItem =
					WorkPackageComboBox.ItemsSource
					.Cast<WorkPackage>()
					.FirstOrDefault(w => w.Id == _task.WorkPackageId);
			}

			var selectedWorkTaskIds = _context.MaintenanceTaskWorkTasks
				.Where(x => x.MaintenanceTaskId == _task.Id)
				.Select(x => x.WorkTaskId)
				.ToList();

			_selectedWorkTaskIds = selectedWorkTaskIds;

			var selectedTasks = _context.WorkTasks
				.Where(wt => selectedWorkTaskIds.Contains(wt.Id))
				.ToList();

			WorkTasksListBox.ItemsSource = selectedTasks;
			WorkTasksListBox.SelectedItems.Clear();

			foreach (var wt in selectedTasks)
			{
				WorkTasksListBox.SelectedItems.Add(wt);
			}

			var assignedIds = _context.MaintenanceAssignments
				.Where(a => a.MaintenanceTaskId == _task.Id)
				.Select(a => a.PersonnelId)
				.ToList();

			foreach (var person in PersonnelListBox.Items.Cast<PersonnelModel>())
			{
				if (assignedIds.Contains(person.Id))
					PersonnelListBox.SelectedItems.Add(person);
			}

			_selectedToolTypeIds = _context.MaintenanceTaskToolTypes
				.Where(x => x.MaintenanceTaskId == _task.Id)
				.Select(x => x.ToolTypeId)
				.ToList();

			_isLoading = false;
		}
	}
}