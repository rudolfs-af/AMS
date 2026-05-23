using AMS.Data;
using AMS.Models.Warehouse;
using AMS.Models.Warehouse.Locations;
using AMS.Models.Warehouse.SpareParts;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class SparePartWindow : Window
	{
		private readonly SparePartService _service;
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly SparePart? _part;

		public SparePartWindow(SparePart? part = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage spare parts.");
				Close();
				return;
			}

			_service = App.ServiceProvider!
				.GetRequiredService<SparePartService>();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_part = part;

			TypeComboBox.ItemsSource = _context.SparePartTypes.ToList();
			ConditionComboBox.ItemsSource = Enum.GetValues(typeof(SparePartCondition));
			StatusComboBox.ItemsSource = Enum.GetValues(typeof(SparePartStatus));
			LocationComboBox.ItemsSource = _context.WarehouseLocations.ToList();

			if (_part != null)
			{
				SerialBox.Text = _part.SerialNumber;

				TypeComboBox.SelectedItem = TypeComboBox.Items
					.Cast<SparePartType>()
					.FirstOrDefault(t => t.Id == _part.SparePartTypeId);

				ConditionComboBox.SelectedItem = _part.Condition;
				StatusComboBox.SelectedItem = _part.Status;

				LocationComboBox.SelectedItem = LocationComboBox.Items
					.Cast<WarehouseLocation>()
					.FirstOrDefault(l => l.Id == _part.WarehouseLocationId);
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageWarehouse)
				return;

			if (TypeComboBox.SelectedItem is not SparePartType type ||
				string.IsNullOrWhiteSpace(SerialBox.Text) ||
				ConditionComboBox.SelectedItem == null ||
				StatusComboBox.SelectedItem == null)
			{
				MessageBox.Show("Required fields missing");
				return;
			}

			var selectedCondition = (SparePartCondition)ConditionComboBox.SelectedItem;
			var selectedStatus = (SparePartStatus)StatusComboBox.SelectedItem;
			var selectedLocation = LocationComboBox.SelectedItem as WarehouseLocation;

			if (selectedStatus == SparePartStatus.InStock && selectedLocation == null)
			{
				MessageBox.Show("Select a warehouse location for stock items.");
				return;
			}

			if (_part == null)
			{
				var newPart = new SparePart
				{
					SerialNumber = SerialBox.Text,
					SparePartTypeId = type.Id,
					Condition = selectedCondition,
					Status = SparePartStatus.InStock,
					WarehouseLocationId = selectedLocation?.Id
				};

				_service.Receive(newPart);
			}
			else
			{
				var originalCondition = _part.Condition;
				var originalStatus = _part.Status;

				_part.SerialNumber = SerialBox.Text;
				_part.SparePartTypeId = type.Id;
				_part.Condition = selectedCondition;
				_part.Status = selectedStatus;
				_part.WarehouseLocationId = selectedLocation?.Id;

				_service.Update(_part);

				if (originalCondition != selectedCondition)
				{
					_service.ChangeCondition(_part.Id, selectedCondition);
				}

				if (originalStatus != selectedStatus)
				{
					_service.ChangeStatus(_part.Id, selectedStatus);
				}
			}

			DialogResult = true;
			Close();
		}
	}
}