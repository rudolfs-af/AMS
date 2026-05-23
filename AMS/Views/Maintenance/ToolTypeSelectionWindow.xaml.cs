using AMS.Data;
using AMS.Models.Warehouse.Items;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;

namespace AMS.Views.Maintenance
{
	public class ToolTypeItem
	{
		public int Id { get; set; }
		public string Name { get; set; } = "";
		public bool IsSelected { get; set; }
	}

	public partial class ToolTypeSelectionWindow : Window
	{
		private readonly AMSDbContext _context;

		private List<ToolTypeItem> _allToolTypes = new();

		public List<int> SelectedToolTypeIds { get; private set; } = new();

		public ToolTypeSelectionWindow(List<int> selectedIds)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			SelectedToolTypeIds = selectedIds.ToList();

			LoadData();
		}

		private void LoadData()
		{
			_allToolTypes = _context.ToolTypes
				.Select(t => new ToolTypeItem
				{
					Id = t.Id,
					Name = t.Name,
					IsSelected = SelectedToolTypeIds.Contains(t.Id)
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
			SelectedToolTypeIds = _allToolTypes
				.Where(t => t.IsSelected)
				.Select(t => t.Id)
				.ToList();

			DialogResult = true;
			Close();
		}
	}
}