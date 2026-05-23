using AMS.Models.Warehouse.Items;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class ToolSelectionWindow : Window
	{
		private readonly AMS.Data.AMSDbContext _context;

		private List<ToolType> _allToolTypes = new();

		public List<ToolType> SelectedToolTypes { get; private set; } = new();

		private readonly List<int> _preselectedIds;

		public ToolSelectionWindow(List<int> preselectedIds)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMS.Data.AMSDbContext>();

			_preselectedIds = preselectedIds ?? new List<int>();

			LoadData();
		}

		private void LoadData()
		{
			_allToolTypes = _context.Set<ToolType>().ToList();

			ToolsGrid.ItemsSource = _allToolTypes;

			foreach (var type in _allToolTypes)
			{
				if (_preselectedIds.Contains(type.Id))
				{
					ToolsGrid.SelectedItems.Add(type);
				}
			}
		}

		private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{
			var text = SearchBox.Text.ToLower();

			var filtered = _allToolTypes
				.Where(t => t.Name.ToLower().Contains(text))
				.ToList();

			ToolsGrid.ItemsSource = filtered;

			ToolsGrid.SelectedItems.Clear();

			foreach (var type in filtered)
			{
				if (_preselectedIds.Contains(type.Id))
				{
					ToolsGrid.SelectedItems.Add(type);
				}
			}
		}

		private void Confirm_Click(object sender, RoutedEventArgs e)
		{
			SelectedToolTypes = ToolsGrid.SelectedItems
				.Cast<ToolType>()
				.ToList();

			DialogResult = true;
			Close();
		}
	}
}