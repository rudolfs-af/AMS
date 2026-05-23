using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using AMS.Data;
using AMS.Models.Aircraft;
using AMS.Services;

namespace AMS.Views.Aircraft
{
	public partial class AircraftModelWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly AircraftModelService _service;
		private readonly CurrentUserService _currentUserService;

		private readonly AircraftModel? _model;

		public AircraftModelWindow(AircraftModel? model = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft models.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<AircraftModelService>();

			_model = model;

			if (_model != null)
			{
				NameTextBox.Text = _model.AircraftModelName;
				Title = "Edit Aircraft Model";
			}
			else
			{
				Title = "Create Aircraft Model";
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft models.");
				return;
			}

			if (string.IsNullOrWhiteSpace(NameTextBox.Text))
			{
				MessageBox.Show("Name required");
				return;
			}

			if (_model == null)
			{
				var model = new AircraftModel
				{
					AircraftModelName = NameTextBox.Text
				};

				_service.Create(model);
			}
			else
			{
				_model.AircraftModelName = NameTextBox.Text;
				_context.SaveChanges();
			}

			DialogResult = true;
			Close();
		}
	}
}