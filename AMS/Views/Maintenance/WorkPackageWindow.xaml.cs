using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Models.Aircraft;
using AMS.Services;

namespace AMS.Views.Maintenance
{
	public partial class WorkPackageWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly WorkPackageService _service;
		private readonly WorkPackage? _workPackage;

		private bool _isOverride = false;

		public WorkPackageWindow(WorkPackage? workPackage = null)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<WorkPackageService>();

			_workPackage = workPackage;

			LoadData();

			if (_workPackage != null)
			{
				LoadWorkPackageData();
				this.Title = "Edit Work Package";
			}
			else
			{
				this.Title = "Create Work Package";
			}
		}

		private void LoadData()
		{
			AircraftModelComboBox.ItemsSource = _context.AircraftModels.ToList();
		}

		private void LoadWorkPackageData()
		{
			NameTextBox.Text = _workPackage!.WorkPackageName;
			DescriptionTextBox.Text = _workPackage.Description;

			AircraftModelComboBox.SelectedItem =
				AircraftModelComboBox.ItemsSource
				.Cast<AircraftModel>()
				.FirstOrDefault(m => m.Id == _workPackage.AircraftModelId);

			// Load all tasks for selected model
			var allTasks = _context.WorkTasks
				.Where(t => t.AircraftModelId == _workPackage.AircraftModelId)
				.ToList();

			WorkTasksListBox.ItemsSource = allTasks;

			// Load selected tasks
			var selectedTasks = _context.WorkPackages
				.Where(wp => wp.Id == _workPackage.Id)
				.SelectMany(wp => wp.WorkTasks)
				.ToList();

			WorkTasksListBox.SelectedItems.Clear();

			foreach (var task in selectedTasks)
			{
				WorkTasksListBox.SelectedItems.Add(task);
			}

			var calculated = selectedTasks.Sum(t => t.Duration ?? 0);

			if (_workPackage.Duration != null)
			{
				_isOverride = true;
				OverrideCheckBox.IsChecked = true;
				DurationTextBox.IsEnabled = true;
				DurationTextBox.Text = _workPackage.Duration.Value.ToString("F1");
			}
			else
			{
				_isOverride = false;
				OverrideCheckBox.IsChecked = false;
				DurationTextBox.IsEnabled = false;
				DurationTextBox.Text = calculated.ToString("F1");
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(NameTextBox.Text))
			{
				MessageBox.Show("Name is required");
				return;
			}

			if (AircraftModelComboBox.SelectedItem is not AircraftModel model)
			{
				MessageBox.Show("Select aircraft model");
				return;
			}

			var selectedTasks = WorkTasksListBox.SelectedItems
				.Cast<WorkTask>()
				.ToList();

			double calculated = selectedTasks.Sum(t => t.Duration ?? 0);

			double? duration = null;

			if (_isOverride)
			{
				if (!double.TryParse(DurationTextBox.Text, out double parsed) || parsed <= 0)
				{
					MessageBox.Show("Entered duration is < 0. Enter valid duration");
					return;
				}

				duration = parsed;
			}

			if (_workPackage == null)
			{
				var wp = new WorkPackage
				{
					WorkPackageName = NameTextBox.Text,
					Description = DescriptionTextBox.Text,
					Duration = duration,
					AircraftModelId = model.Id,
					WorkTasks = selectedTasks
				};

				_service.Create(wp);
			}
			else
			{
				_workPackage.WorkPackageName = NameTextBox.Text;
				_workPackage.Description = DescriptionTextBox.Text;
				_workPackage.Duration = duration;
				_workPackage.AircraftModelId = model.Id;

				var existing = _context.WorkPackages
					.Where(wp => wp.Id == _workPackage.Id)
					.SelectMany(wp => wp.WorkTasks)
					.ToList();

				foreach (var t in existing)
					_workPackage.WorkTasks.Remove(t);

				foreach (var t in selectedTasks)
					_workPackage.WorkTasks.Add(t);

				_context.SaveChanges();
			}

			this.DialogResult = true;
			this.Close();
		}

		private void AircraftModelComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (AircraftModelComboBox.SelectedItem is not AircraftModel model)
				return;

			var tasks = _context.WorkTasks
				.Where(t => t.AircraftModelId == model.Id)
				.ToList();

			WorkTasksListBox.ItemsSource = tasks;

			if (_workPackage != null)
			{
				var selectedIds = _context.WorkPackages
					.Where(wp => wp.Id == _workPackage.Id)
					.SelectMany(wp => wp.WorkTasks)
					.Select(t => t.Id)
					.ToList();

				foreach (var task in tasks)
				{
					if (selectedIds.Contains(task.Id))
						WorkTasksListBox.SelectedItems.Add(task);
				}
			}

			UpdateCalculatedDuration();
		}

		private void WorkTasksListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			UpdateCalculatedDuration();
		}

		private void UpdateCalculatedDuration()
		{
			if (_isOverride)
				return;

			var selectedTasks = WorkTasksListBox.SelectedItems
				.Cast<WorkTask>()
				.ToList();

			var total = selectedTasks.Sum(t => t.Duration ?? 0);

			DurationTextBox.Text = total.ToString("F1");
		}
		private void OverrideCheckBox_Checked(object sender, RoutedEventArgs e)
		{
			_isOverride = true;
			DurationTextBox.IsEnabled = true;
		}

		private void OverrideCheckBox_Unchecked(object sender, RoutedEventArgs e)
		{
			_isOverride = false;
			DurationTextBox.IsEnabled = false;
			UpdateCalculatedDuration();
		}

	}
}