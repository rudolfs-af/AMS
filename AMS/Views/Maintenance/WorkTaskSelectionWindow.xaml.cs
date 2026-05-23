using AMS.Data;
using AMS.Models.Maintenance;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AMS.Views.Maintenance
{
	public partial class WorkTaskSelectionWindow : Window
	{
		private readonly AMSDbContext _context;

		public List<WorkTask> SelectedTasks { get; private set; } = new();

		public WorkTaskSelectionWindow(int aircraftId, List<int> selectedIds)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			// Get ModelId first
			var modelId = _context.Aircraft
				.Where(a => a.Id == aircraftId)
				.Select(a => a.AircraftModelId)
				.FirstOrDefault();

			if (modelId == null)
				return;

			var tasks = _context.WorkTasks
				.Where(wt => wt.AircraftModelId == modelId)
				.ToList();

			WorkTasksListBox.ItemsSource = tasks;

			foreach (var wt in tasks)
			{
				if (selectedIds.Contains(wt.Id))
				{
					WorkTasksListBox.SelectedItems.Add(wt);
				}
			}
		}

		private void Ok_Click(object sender, RoutedEventArgs e)
		{
			SelectedTasks = WorkTasksListBox.SelectedItems
				.Cast<WorkTask>()
				.ToList();

			DialogResult = true;
			Close();
		}

	}
}
