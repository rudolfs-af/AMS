using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Personnel
{
	public partial class PersonnelMenuView : UserControl
	{
		private readonly CurrentUserService _currentUserService;

		public PersonnelMenuView()
		{
			InitializeComponent();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUserService.CanManagePersonnel)
			{
				ManagePersonnelButton.Visibility = Visibility.Collapsed;
			}

			if (!_currentUserService.CanManageRoles)
			{
				AccessControlButton.Visibility = Visibility.Collapsed;
			}
		}

		public string DisplayName => "Personnel";

		private void UpdateVisibility()
		{
			ManagePersonnelButton.Visibility = _currentUserService.CanManagePersonnel
				? Visibility.Visible
				: Visibility.Collapsed;

			AccessControlButton.Visibility = _currentUserService.CanManageRoles
				? Visibility.Visible
				: Visibility.Collapsed;
		}

		private void ViewPersonnel_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new PersonnelListView(false));
		}

		private void ManagePersonnel_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new PersonnelListView(true));
		}

		private void AccessControl_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Instance?.Navigate(new AccessControlView());
		}
	}
}