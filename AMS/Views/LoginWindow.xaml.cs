using AMS.Data;
using AMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AMS.Views
{
	public partial class LoginWindow : Window
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;

		public LoginWindow()
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();
		}

		private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
				DragMove();
		}

		private void Close_Click(object sender, RoutedEventArgs e)
		{
			Close();
		}

		private void Login_Click(object sender, RoutedEventArgs e)
		{
			var username = UsernameBox.Text.Trim();
			var password = PasswordBox.Password;

			if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
			{
				MessageBox.Show("Enter username and password.");
				return;
			}

			var user = _context.UserAccounts
				.Include(u => u.Role)
				.Include(u => u.Personnel)
				.FirstOrDefault(u => u.Username == username && u.IsActive);

			if (user == null)
			{
				MessageBox.Show("Invalid username or inactive account.");
				return;
			}

			if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
			{
				MessageBox.Show("Invalid password.");
				return;
			}

			_currentUserService.SetCurrentUser(user);
			DialogResult = true;
			Close();
		}

		private void Cancel_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
	}
}