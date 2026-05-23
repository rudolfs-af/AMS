using AMS.Data;
using AMS.Models.Warehouse.Items;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class ToolTypeWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;

		public ToolTypeWindow()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage tool types.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			LoadData();
		}

		private void LoadData()
		{
			TypesList.ItemsSource = _context.ToolTypes.ToList();
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
				return;

			if (string.IsNullOrWhiteSpace(NameBox.Text))
				return;

			_context.ToolTypes.Add(new ToolType
			{
				Name = NameBox.Text
			});

			_context.SaveChanges();

			NameBox.Clear();
			LoadData();
		}

		private void Delete_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
				return;

			if (TypesList.SelectedItem is not ToolType type)
				return;

			_context.ToolTypes.Remove(type);
			_context.SaveChanges();

			LoadData();
		}
	}
}