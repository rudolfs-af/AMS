using AMS.Data;
using AMS.Models.HumanResources;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

using PersonnelModel = AMS.Models.HumanResources.Personnel;

namespace AMS.Views.Personnel
{
	public partial class PersonnelWindow : Window
	{
		private readonly PersonnelModel? _person;
		private readonly PersonnelService _service;
		private readonly CurrentUserService _currentUserService;

		public PersonnelWindow(PersonnelModel? person = null)
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManagePersonnel)
			{
				MessageBox.Show("You do not have permission to manage personnel.");
				Close();
				return;
			}

			_service = App.ServiceProvider!
				.GetRequiredService<PersonnelService>();

			_person = person;

			if (_person != null)
			{
				PersonnelNumberBox.Text = _person.PersonnelNumber;
				FirstNameBox.Text = _person.FirstName;
				LastNameBox.Text = _person.LastName;
				LicenseBox.Text = _person.LicenseNumber;
				IsActiveCheckBox.IsChecked = _person.IsActive;
			}
			else
			{
				IsActiveCheckBox.IsChecked = true;
			}
		}

		private void Save_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(PersonnelNumberBox.Text) ||
				string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
				string.IsNullOrWhiteSpace(LastNameBox.Text))
			{
				MessageBox.Show("Personnel Number, First Name and Last Name are required");
				return;
			}

			if (_service.ExistsPersonnelNumber(PersonnelNumberBox.Text, _person?.Id))
			{
				MessageBox.Show("Personnel Number must be unique");
				return;
			}

			if (_person == null)
			{
				var newPerson = new PersonnelModel
				{
					PersonnelNumber = PersonnelNumberBox.Text,
					FirstName = FirstNameBox.Text,
					LastName = LastNameBox.Text,
					LicenseNumber = LicenseBox.Text,
					IsActive = IsActiveCheckBox.IsChecked == true
				};

				_service.Create(newPerson);
			}
			else
			{
				_person.PersonnelNumber = PersonnelNumberBox.Text;
				_person.FirstName = FirstNameBox.Text;
				_person.LastName = LastNameBox.Text;
				_person.LicenseNumber = LicenseBox.Text;
				_person.IsActive = IsActiveCheckBox.IsChecked == true;

				_service.Update(_person);
			}

			DialogResult = true;
			Close();
		}
	}
}