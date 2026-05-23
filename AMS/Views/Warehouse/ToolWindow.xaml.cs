using AMS.Data;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.Locations;
using AMS.Services;
using AMS.Services.Validation;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class ToolWindow : Window
	{
		private readonly ToolService _service;
		private readonly ConsumableService _locationService;
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private readonly Tool? _tool;

		public ToolWindow(Tool? tool = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageWarehouse)
			{
				MessageBox.Show("You do not have permission to manage tools.");
				Close();
				return;
			}

			_service = App.ServiceProvider!
				.GetRequiredService<ToolService>();

			_locationService = App.ServiceProvider!
				.GetRequiredService<ConsumableService>();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_tool = tool;

			LocationComboBox.ItemsSource = _locationService.GetLocations();
			ToolTypeComboBox.ItemsSource = _context.ToolTypes.ToList();

			if (_tool != null)
			{
				PartNumberBox.Text = _tool.PartNumber;
				NameBox.Text = _tool.Name;
				ManufacturerBox.Text = _tool.Manufacturer;
				ModelBox.Text = _tool.Model;
				InventoryBox.Text = _tool.InventoryNumber;
				SerialBox.Text = _tool.SerialNumber;

				CalibrationDatePicker.SelectedDate = _tool.CalibrationDate;
				CalibrationDuePicker.SelectedDate = _tool.CalibrationDueDate;
				CalibrationLocationBox.Text = _tool.CalibrationLocation;
				RemarksBox.Text = _tool.Remarks;

				LocationComboBox.SelectedItem = LocationComboBox.Items
					.Cast<WarehouseLocation>()
					.FirstOrDefault(l => l.Id == _tool.WarehouseLocationId);

				ToolTypeComboBox.SelectedItem = ToolTypeComboBox.Items
					.Cast<ToolType>()
					.FirstOrDefault(t => t.Id == _tool.ToolTypeId);
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			var location = LocationComboBox.SelectedItem as WarehouseLocation;
			var selectedToolType = ToolTypeComboBox.SelectedItem as ToolType;

			var message = RequiredFieldsValidator.GetMessage(new Dictionary<string, bool>
			{
				{ "Serial Number", !string.IsNullOrWhiteSpace(SerialBox.Text) },
				{ "Name", !string.IsNullOrWhiteSpace(NameBox.Text) },
				{ "Location", location != null }
			});

			if (message != null)
			{
				MessageBox.Show(message);
				return;
			}

			if (_tool == null)
			{
				var newTool = new Tool
				{
					PartNumber = PartNumberBox.Text,
					Name = NameBox.Text,
					Manufacturer = ManufacturerBox.Text,
					Model = ModelBox.Text,
					InventoryNumber = InventoryBox.Text,
					SerialNumber = SerialBox.Text,
					WarehouseLocationId = location.Id,
					ToolTypeId = selectedToolType?.Id ?? 0,
					CalibrationDate = CalibrationDatePicker.SelectedDate,
					CalibrationDueDate = CalibrationDuePicker.SelectedDate,
					CalibrationLocation = CalibrationLocationBox.Text,
					Remarks = RemarksBox.Text,
					IsActive = true
				};

				_service.Create(newTool);
			}
			else
			{
				_tool.PartNumber = PartNumberBox.Text;
				_tool.Name = NameBox.Text;
				_tool.Manufacturer = ManufacturerBox.Text;
				_tool.Model = ModelBox.Text;
				_tool.InventoryNumber = InventoryBox.Text;
				_tool.SerialNumber = SerialBox.Text;
				_tool.WarehouseLocationId = location.Id;
				_tool.ToolTypeId = selectedToolType?.Id ?? 0;
				_tool.CalibrationDate = CalibrationDatePicker.SelectedDate;
				_tool.CalibrationDueDate = CalibrationDuePicker.SelectedDate;
				_tool.CalibrationLocation = CalibrationLocationBox.Text;
				_tool.Remarks = RemarksBox.Text;

				_service.Update(_tool);
			}

			DialogResult = true;
			Close();
		}

		private void ManageTypes_Click(object sender, RoutedEventArgs e)
		{
			var window = new ToolTypeWindow();
			window.Owner = this;

			window.ShowDialog();

			ToolTypeComboBox.ItemsSource = _context.ToolTypes.ToList();
		}
	}
}