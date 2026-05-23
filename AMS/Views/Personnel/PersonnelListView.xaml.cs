using AMS.Data;
using AMS.Models.HumanResources;
using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Personnel
{
	public partial class PersonnelListView : UserControl
	{
		private readonly AMSDbContext _context;
		private readonly bool _isManagementMode;
		private readonly PersonnelService _service;
		private readonly CurrentUserService _currentUserService;

		public string DisplayName => _isManagementMode ? "Manage Personnel" : "View Personnel";

		public PersonnelListView(bool isManagementMode)
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_service = App.ServiceProvider!
				.GetRequiredService<PersonnelService>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			_isManagementMode = isManagementMode && _currentUserService.CanManagePersonnel;

			TitleText.Text = _isManagementMode ? "Manage Personnel" : "View Personnel";

			if (!_isManagementMode)
			{
				ActionPanel.Visibility = Visibility.Collapsed;
			}

			LoadData();
		}

		private void LoadData()
		{
			PersonnelDataGrid.ItemsSource = _service.GetAll(_isManagementMode);
		}

		private void Add_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			var window = new PersonnelWindow();

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Edit_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (PersonnelDataGrid.SelectedItem is not AMS.Models.HumanResources.Personnel person)
				return;

			if (!person.IsActive)
			{
				MessageBox.Show("Cannot edit inactive Personnel");
				return;
			}

			var window = new PersonnelWindow(person);

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}

		private void Deactivate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (PersonnelDataGrid.SelectedItem is not AMS.Models.HumanResources.Personnel person)
				return;

			person.IsActive = false;
			_context.SaveChanges();

			LoadData();
		}

		private void Activate_Click(object sender, RoutedEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (PersonnelDataGrid.SelectedItem is not AMS.Models.HumanResources.Personnel person)
				return;

			person.IsActive = true;
			_context.SaveChanges();

			LoadData();
		}

		private void PersonnelDataGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (!_isManagementMode)
				return;

			if (PersonnelDataGrid.SelectedItem is not AMS.Models.HumanResources.Personnel person)
				return;

			if (!person.IsActive)
			{
				MessageBox.Show("Cannot edit inactive personnel.");
				return;
			}

			var window = new PersonnelWindow(person);

			if (window.ShowDialog() == true)
			{
				LoadData();
			}
		}
	}
}