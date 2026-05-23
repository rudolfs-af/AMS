using AMS.Data;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using AircraftEntity = AMS.Models.Aircraft.Aircraft;

namespace AMS.Views.Aircraft
{
	public partial class AircraftWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;
		private AircraftEntity? _aircraft;

		public AircraftWindow(AircraftEntity? aircraft = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft.");
				Close();
				return;
			}

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			AircraftModelComboBox.ItemsSource = _context.AircraftModels.ToList();

			_aircraft = aircraft;

			if (_aircraft != null)
			{
				LoadData();
			}
		}

		private void LoadData()
		{
			RegistrationTextBox.Text = _aircraft!.Registration;
			SerialNumberTextBox.Text = _aircraft.SerialNumber;
			YearTextBox.Text = _aircraft.YearOfManufacture.ToString();
			FlightMinutesTextBox.Text = (_aircraft.TotalFlightMinutes / 60.0).ToString("F1");
			LandingsTextBox.Text = _aircraft.TotalLandings.ToString();
			IsActiveCheckBox.IsChecked = _aircraft.IsActive;

			AircraftModelComboBox.SelectedItem =
				AircraftModelComboBox.ItemsSource
				.Cast<AMS.Models.Aircraft.AircraftModel>()
				.FirstOrDefault(m => m.Id == _aircraft.AircraftModelId);
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (!_currentUserService.CanManageAircraft)
			{
				MessageBox.Show("You do not have permission to manage aircraft.");
				return;
			}

			var exists = _context.Aircraft.Any(a => a.Registration == RegistrationTextBox.Text
				&& a.IsActive
				&& (_aircraft == null || a.Id != _aircraft.Id));

			if (exists)
			{
				MessageBox.Show("Active aircraft with same registration already exists.");
				return;
			}

			try
			{
				if (string.IsNullOrWhiteSpace(RegistrationTextBox.Text))
				{
					MessageBox.Show("Registration is required.");
					return;
				}

				int year = int.TryParse(YearTextBox.Text, out var y) ? y : 0;
				double hours = double.TryParse(FlightMinutesTextBox.Text, out var h) ? h : 0;
				int minutes = (int)(hours * 60);
				int landings = int.TryParse(LandingsTextBox.Text, out var l) ? l : 0;

				AircraftEntity aircraft;

				if (_aircraft == null)
				{
					aircraft = new AircraftEntity();
					_context.Aircraft.Add(aircraft);
				}
				else
				{
					aircraft = _aircraft;
				}

				if (AircraftModelComboBox.SelectedItem is AMS.Models.Aircraft.AircraftModel model)
				{
					aircraft.AircraftModelId = model.Id;
				}

				aircraft.Registration = RegistrationTextBox.Text;
				aircraft.SerialNumber = SerialNumberTextBox.Text;
				aircraft.YearOfManufacture = year;
				aircraft.TotalFlightMinutes = minutes;
				aircraft.TotalLandings = landings;
				aircraft.IsActive = IsActiveCheckBox.IsChecked ?? true;

				_context.SaveChanges();

				MessageBox.Show("Aircraft saved.");

				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}