using AMS.Data;
using AMS.Models.Warehouse;
using AMS.Models.Warehouse.SpareParts;
using AMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class SparePartAssignmentWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly int _maintenanceTaskId;
		private readonly SparePartService _service;

		public ObservableCollection<SparePartVM> Parts { get; set; }

		public SparePartAssignmentWindow(AMSDbContext context, int maintenanceTaskId)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_service = App.ServiceProvider!
				.GetRequiredService<SparePartService>();

			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to assign spare parts");
				Close();
				return;
			}

			_context = context;
			_maintenanceTaskId = maintenanceTaskId;

			LoadData();
			PartsGrid.ItemsSource = Parts;
		}

		private void LoadData()
		{
			var data = _context.SpareParts
				.Include(p => p.SparePartType)
				.Where(p =>
					(p.Status == SparePartStatus.InStock ||
					 p.Status == SparePartStatus.Reserved) &&
					p.Condition != SparePartCondition.Red)
				.ToList();

			Parts = new ObservableCollection<SparePartVM>(
				data.Select(p => new SparePartVM(p))
			);
		}

		private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{
			var text = SearchBox.Text.ToLower();

			PartsGrid.ItemsSource = Parts
				.Where(p =>
					p.SerialNumber.ToLower().Contains(text) ||
					p.TypeName.ToLower().Contains(text))
				.ToList();
		}

		private void Assign_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
				return;

			var selected = Parts
				.Where(p => p.IsSelected && p.CanSelect)
				.Select(p => p.Id)
				.ToList();

			foreach (var id in selected)
			{
				_service.AssignToMaintenanceTask(id, _maintenanceTaskId);
			}

			DialogResult = true;
		}

		private void Cancel_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
		}
	}

	public class SparePartVM
	{
		public int Id { get; set; }
		public string SerialNumber { get; set; }
		public string TypeName { get; set; }

		public SparePartCondition Condition { get; set; }
		public SparePartStatus Status { get; set; }

		public bool IsSelected { get; set; }

		public bool CanSelect =>
			Status == SparePartStatus.InStock &&
			Condition != SparePartCondition.Red;

		public SparePartVM(SparePart p)
		{
			Id = p.Id;
			SerialNumber = p.SerialNumber;
			TypeName = p.SparePartType?.Name ?? "";
			Condition = p.Condition;
			Status = p.Status;
		}

		public string ConditionColor => Condition switch
		{
			SparePartCondition.Green => "#2E7D32",
			SparePartCondition.Yellow => "#F9A825",
			SparePartCondition.Red => "#C62828",
			_ => "Black"
		};

		public string StatusDisplay => Status switch
		{
			SparePartStatus.Reserved => "Reserved ⚠",
			SparePartStatus.InStock => "Available",
			_ => Status.ToString()
		};
	}
}