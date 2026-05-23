using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Maintenance
{
	public partial class MaintenanceTaskListView : UserControl
	{
		public string DisplayName => "Maintenance Tasks";

		private int _currentPage = 1;
		private int _pageSize = 20;
		private string _sortColumn = "ScheduledDate";
		private bool _sortDescending = true;

		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly bool _canManageMaintenance;

		public MaintenanceTaskListView()
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_canManageMaintenance = _currentUserService.CanManageMaintenance;

			// STATUS FILTER
			StatusFilterComboBox.ItemsSource = new List<string> { "All status" }
				.Concat(Enum.GetNames(typeof(MaintenanceStatus)));
			StatusFilterComboBox.SelectedIndex = 0;

			// AIRCRAFT FILTER
			var aircraftList = _context.Aircraft.ToList();
			aircraftList.Insert(0, new AMS.Models.Aircraft.Aircraft { Id = -1, Registration = "All aircraft" });

			AircraftFilterComboBox.ItemsSource = aircraftList;
			AircraftFilterComboBox.SelectedIndex = 0;

			ApplyFilters();
		}

		private void CreateTask_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
			{
				MessageBox.Show("You do not have permission to create tasks.");
				return;
			}

			var window = new MaintenanceTaskWindow();

			window.ShowDialog();

			ApplyFilters();
		}

		private void TasksDataGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (TasksDataGrid.SelectedItem is not MaintenanceTask task)
				return;

			if (!_canManageMaintenance)
			{
				MessageBox.Show("You do not have permission to edit tasks.");
				return;
			}

			var window = new MaintenanceTaskWindow(task);
			window.ShowDialog();
			ApplyFilters();
		}

		private void DeleteTask_Click(object sender, RoutedEventArgs e)
		{
			if (!_canManageMaintenance)
			{
				MessageBox.Show("You do not have permission to delete tasks.");
				return;
			}

			if (TasksDataGrid.SelectedItem == null)
			{
				MessageBox.Show("Please select a task to delete.");
				return;
			}

			if (TasksDataGrid.SelectedItem is MaintenanceTask task)
			{
				var confirm = MessageBox.Show(
					$"Delete task {task.TaskCode}?",
					"Confirm",
					MessageBoxButton.YesNo);

				if (confirm != MessageBoxResult.Yes)
					return;

				var assignments = _context.MaintenanceAssignments
					.Where(a => a.MaintenanceTaskId == task.Id);

				var hasWorkTasks = _context.MaintenanceTaskWorkTasks
					.Any(x => x.MaintenanceTaskId == task.Id);

				if (hasWorkTasks)
				{
					var confirmFullDelete = MessageBox.Show(
						"This task has assigned Work Tasks. Delete anyway?",
						"Warning",
						MessageBoxButton.YesNo);

					if (confirmFullDelete != MessageBoxResult.Yes)
						return;
				}

				var workTaskLinks = _context.MaintenanceTaskWorkTasks
					.Where(x => x.MaintenanceTaskId == task.Id);

				_context.MaintenanceAssignments.RemoveRange(assignments);
				_context.MaintenanceTasks.Remove(task);

				_context.SaveChanges();

				ApplyFilters();
			}
		}

		// SEARCH, FILTERS and SORTING
		private void ApplyFilters()
		{
			var text = SearchTextBox.Text?.ToLower() ?? "";
			var statusText = StatusFilterComboBox.SelectedItem?.ToString();
			var aircraft = AircraftFilterComboBox.SelectedItem as AMS.Models.Aircraft.Aircraft;
			var today = DateTime.Today;

			var query = _context.MaintenanceTasks
				.Include(t => t.Aircraft)
				.Include(t => t.WorkPackage)
				.AsQueryable();

			if (!string.IsNullOrWhiteSpace(text))
			{
				query = query.Where(t =>
					t.TaskCode.ToLower().Contains(text) ||
					(t.Description != null && t.Description.ToLower().Contains(text)) ||
					t.Status.ToString().ToLower().Contains(text) ||
					t.Aircraft.Registration.ToLower().Contains(text) ||
					(t.WorkPackage != null && t.WorkPackage.WorkPackageName.ToLower().Contains(text))
				);
			}

			if (!string.IsNullOrEmpty(statusText) && statusText != "All status")
			{
				var status = Enum.Parse<MaintenanceStatus>(statusText);
				query = query.Where(t => t.Status == status);
			}

			if (aircraft != null && aircraft.Id != -1)
			{
				query = query.Where(t => t.AircraftId == aircraft.Id);
			}

			var totalCount = query.Count();
			var maxPage = (int)Math.Ceiling((double)totalCount / _pageSize);

			if (_currentPage > maxPage)
			{
				_currentPage = maxPage == 0 ? 1 : maxPage;
			}

			query = _sortColumn switch
			{
				"TaskCode" => _sortDescending ? query.OrderByDescending(t => t.TaskCode) : query.OrderBy(t => t.TaskCode),
				"Status" => _sortDescending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
				"Aircraft.Registration" => _sortDescending ? query.OrderByDescending(t => t.Aircraft.Registration) : query.OrderBy(t => t.Aircraft.Registration),
				"ScheduledDate" => _sortDescending ? query.OrderByDescending(t => t.ScheduledDate) : query.OrderBy(t => t.ScheduledDate),
				"CompletedDate" => _sortDescending ? query.OrderByDescending(t => t.CompletedDate) : query.OrderBy(t => t.CompletedDate),
				"WorkPackage.Name" => _sortDescending ? query.OrderByDescending(t => t.WorkPackage.WorkPackageName) : query.OrderBy(t => t.WorkPackage.WorkPackageName),
				_ => query.OrderByDescending(t => t.ScheduledDate)
			};

			var items = query
				.Skip((_currentPage - 1) * _pageSize)
				.Take(_pageSize)
				.ToList();

			TasksDataGrid.ItemsSource = items;

			PageInfoTextBlock.Text = $"Page {_currentPage} of {maxPage}";
		}

		private void SearchTextBox_TextChanged(object sender, RoutedEventArgs e)
		{
			_currentPage = 1;
			ApplyFilters();
		}

		private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			_currentPage = 1;
			ApplyFilters();
		}

		private void AircraftFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			_currentPage = 1;
			ApplyFilters();
		}

		private void TasksDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
		{
			e.Handled = true;

			var column = e.Column.SortMemberPath;

			if (_sortColumn == column)
			{
				_sortDescending = !_sortDescending;
			}
			else
			{
				_sortColumn = column;
				_sortDescending = false;
			}

			_currentPage = 1;
			ApplyFilters();
		}

		// DETAILED BOTTOM INFO
		private void TasksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (TasksDataGrid.SelectedItem is not MaintenanceTask task)
			{
				TaskDetailHost.Content = null;
				return;
			}

			TaskDetailHost.Content = new MaintenanceTaskInlineView(task);
		}

		// PAGINATION
		private void NextPage_Click(object sender, RoutedEventArgs e)
		{
			_currentPage++;
			ApplyFilters();
		}

		private void PrevPage_Click(object sender, RoutedEventArgs e)
		{
			if (_currentPage > 1)
			{
				_currentPage--;
				ApplyFilters();
			}
		}
	}
}