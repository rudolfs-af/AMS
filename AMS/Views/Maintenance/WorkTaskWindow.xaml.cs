using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Models.Shared;
using AMS.Models.Warehouse.Items;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;

namespace AMS.Views.Maintenance
{
	public partial class WorkTaskWindow : Window
	{
		private readonly WorkTaskService _service;
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly WorkTask? _workTask;

		private List<ToolTypeItem> _allToolTypes = new();

		public WorkTaskWindow(WorkTask? workTask = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage work tasks.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<WorkTaskService>();

			_workTask = workTask;

			LoadAircraftModels();
			LoadToolTypes();

			if (_workTask != null)
			{
				Title = "Edit Work Task";
				LoadWorkTaskData();
			}
			else
			{
				Title = "Create Work Task";
			}
		}

		private void LoadAircraftModels()
		{
			AircraftModelComboBox.ItemsSource = _context.AircraftModels.ToList();
		}

		private void LoadToolTypes()
		{
			_allToolTypes = _context.ToolTypes
				.Select(t => new ToolTypeItem
				{
					Id = t.Id,
					Name = t.Name,
					IsSelected = false
				})
				.ToList();

			ToolTypesListBox.ItemsSource = _allToolTypes;
		}

		private void ToolTypeSearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{
			var text = ToolTypeSearchBox.Text.ToLower();

			ToolTypesListBox.ItemsSource = _allToolTypes
				.Where(t => t.Name.ToLower().Contains(text))
				.ToList();
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageMaintenance)
			{
				MessageBox.Show("You do not have permission to manage work tasks.");
				return;
			}

			if (string.IsNullOrWhiteSpace(NameTextBox.Text))
			{
				MessageBox.Show("Name is required");
				return;
			}

			if (!double.TryParse(DurationTextBox.Text, out double duration) || duration <= 0)
			{
				MessageBox.Show("Duration must be > 0");
				return;
			}

			if (AircraftModelComboBox.SelectedItem is not AMS.Models.Aircraft.AircraftModel model)
			{
				MessageBox.Show("Select aircraft model");
				return;
			}

			var selectedToolTypeIds = _allToolTypes
				.Where(t => t.IsSelected)
				.Select(t => t.Id)
				.ToList();

			WorkTask workTask;

			if (_workTask == null)
			{
				workTask = new WorkTask
				{
					WorkTaskName = NameTextBox.Text,
					Duration = duration,
					AircraftModelId = model.Id
				};

				_context.WorkTasks.Add(workTask);
				_context.SaveChanges();
			}
			else
			{
				workTask = _workTask;

				workTask.WorkTaskName = NameTextBox.Text;
				workTask.Duration = duration;
				workTask.AircraftModelId = model.Id;

				_context.SaveChanges();

				var existing = _context.WorkTaskToolTypes
					.Where(x => x.WorkTaskId == workTask.Id)
					.ToList();

				_context.WorkTaskToolTypes.RemoveRange(existing);
			}

			foreach (var id in selectedToolTypeIds)
			{
				_context.WorkTaskToolTypes.Add(new WorkTaskToolType
				{
					WorkTaskId = workTask.Id,
					ToolTypeId = id
				});
			}

			_context.SaveChanges();

			MessageBox.Show("Saved");
			DialogResult = true;
			Close();
		}

		private void LoadWorkTaskData()
		{
			NameTextBox.Text = _workTask!.WorkTaskName;
			DurationTextBox.Text = _workTask.Duration?.ToString();

			AircraftModelComboBox.SelectedItem =
				AircraftModelComboBox.ItemsSource
				.Cast<AMS.Models.Aircraft.AircraftModel>()
				.FirstOrDefault(m => m.Id == _workTask.AircraftModelId);

			var selectedIds = _context.WorkTaskToolTypes
				.Where(x => x.WorkTaskId == _workTask.Id)
				.Select(x => x.ToolTypeId)
				.ToList();

			foreach (var item in _allToolTypes)
			{
				if (selectedIds.Contains(item.Id))
					item.IsSelected = true;
			}
		}
	}
}