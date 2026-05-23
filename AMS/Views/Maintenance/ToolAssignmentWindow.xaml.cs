using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Models.Warehouse.Items;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Maintenance
{
	public partial class ToolAssignmentWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly ToolAssignmentService _service;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _canManageWarehouse;

		private readonly int _taskId;

		public ToolAssignmentWindow(int taskId)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_canManageWarehouse = _currentUserService.CanManageWarehouse;

			if (!_canManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage tools.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<ToolAssignmentService>();

			_taskId = taskId;

			ToolTypeFilter.ItemsSource = _context.ToolTypes.ToList();

			LoadData();
		}

		private void LoadData()
		{
			var personnel = _context.Personnel
				.OrderBy(p => p.LastName)
				.ToList();

			PersonnelComboBox.ItemsSource = personnel;

			var assigned = _context.MaintenanceAssignments
				.FirstOrDefault(a => a.MaintenanceTaskId == _taskId);

			if (assigned != null)
			{
				var person = personnel.FirstOrDefault(p => p.Id == assigned.PersonnelId);
				if (person != null)
					PersonnelComboBox.SelectedItem = person;
			}
			else if (personnel.Any())
			{
				PersonnelComboBox.SelectedIndex = 0;
			}

			ApplyFilter();
			LoadAssignments();
		}

		private void ApplyFilter()
		{
			var tools = _context.Tools
				.Where(t => t.IsActive)
				.ToList();

			var activeAssignments = _context.MaintenanceToolAssignments
				.Where(a => a.ReturnedAt == null)
				.ToList();

			var requiredTypeIds = _context.MaintenanceTaskToolTypes
				.Where(x => x.MaintenanceTaskId == _taskId)
				.Select(x => x.ToolTypeId)
				.ToList();

			ToolTypeFilter.IsEnabled = !requiredTypeIds.Any();

			var text = SearchBox.Text?.ToLower();

			var filtered = tools.AsEnumerable();

			if (requiredTypeIds.Any())
			{
				filtered = filtered.Where(t => requiredTypeIds.Contains(t.ToolTypeId));
			}

			if (!string.IsNullOrWhiteSpace(text))
			{
				filtered = filtered.Where(t =>
					(t.Name != null && t.Name.ToLower().Contains(text)) ||
					(t.SerialNumber != null && t.SerialNumber.ToLower().Contains(text)));
			}

			if (ToolTypeFilter.IsEnabled && ToolTypeFilter.SelectedItem is ToolType type)
			{
				filtered = filtered.Where(t => t.ToolTypeId == type.Id);
			}

			var toolView = filtered.Select(t =>
			{
				var assignment = activeAssignments
					.FirstOrDefault(a => a.ToolId == t.Id);

				return new
				{
					Tool = t,
					Display = assignment == null
						? $"{t.SerialNumber} | {t.Name} | Available"
						: $"{t.SerialNumber} | {t.Name} | In use by {assignment.PersonnelName}",
					IsAvailable = assignment == null
				};
			}).ToList();

			ToolComboBox.ItemsSource = toolView;
		}

		private void LoadAssignments()
		{
			AssignmentsGrid.ItemsSource = _service
				.GetActiveAssignmentsForTask(_taskId);
		}

		private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			ApplyFilter();
		}

		private void ToolTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			ApplyFilter();
		}

		private void Assign_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageWarehouse)
				return;

			var selected = ToolComboBox.SelectedItem;

			if (selected == null)
			{
				MessageBox.Show("Select tool");
				return;
			}

			dynamic item = selected;

			if (!item.IsAvailable)
			{
				MessageBox.Show("Tool is already assigned");
				return;
			}

			if (PersonnelComboBox.SelectedItem is not AMS.Models.HumanResources.Personnel person)
			{
				MessageBox.Show("Select personnel");
				return;
			}

			try
			{
				var tool = item.Tool;
				_service.AssignTool(_taskId, tool.Id, person.Id);
				LoadData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void Return_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageWarehouse)
				return;

			if (AssignmentsGrid.SelectedItem is not MaintenanceToolAssignment assignment)
			{
				MessageBox.Show("Select assignment");
				return;
			}

			try
			{
				_service.ReturnTool(assignment.Id);
				LoadData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void Ok_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = true;
			Close();
		}

		private void Cancel_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
	}
}