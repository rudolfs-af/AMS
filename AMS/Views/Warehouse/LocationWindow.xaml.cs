using AMS.Models.Warehouse.Locations;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AMS.Views.Warehouse
{
	public partial class LocationWindow : Window
	{
		private readonly WarehouseLocationService _service;
		private readonly WarehouseLocation? _location;

		public LocationWindow(WarehouseLocation? location = null)
		{
			InitializeComponent();

			_service = App.ServiceProvider!
				.GetRequiredService<WarehouseLocationService>();

			_location = location;

			if (_location != null)
			{
				CodeBox.Text = _location.Code;
				DescriptionBox.Text = _location.Description;
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(CodeBox.Text))
			{
				MessageBox.Show("Code required");
				return;
			}

			if (_location == null)
			{
				_service.Create(new WarehouseLocation
				{
					Code = CodeBox.Text,
					Description = DescriptionBox.Text
				});
			}
			else
			{
				_location.Code = CodeBox.Text;
				_location.Description = DescriptionBox.Text;

				_service.Update(_location);
			}

			DialogResult = true;
			Close();
		}
	}
}