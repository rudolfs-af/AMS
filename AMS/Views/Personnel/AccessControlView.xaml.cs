using AMS.Data;
using AMS.Models.HumanResources;
using AMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AMS.Views.Personnel
{
	public partial class AccessControlView : UserControl
	{
		public string DisplayName => "Access Control";

		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUser;
		private Role? _selectedRole;
		private UserAccount? _selectedUser;

		public AccessControlView()
		{
			InitializeComponent();

			_context = App.ServiceProvider!
				.GetRequiredService<AMSDbContext>();

			_currentUser = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			if (!_currentUser.CanManageRoles)
			{
				IsEnabled = false;
				return;
			}

			LoadData();
		}

		private void LoadData()
		{
			RolesGrid.ItemsSource = _context.Roles
				.OrderBy(r => r.RoleName)
				.ToList();

			UsersGrid.ItemsSource = _context.UserAccounts
				.Include(u => u.Personnel)
				.Include(u => u.Role)
				.OrderBy(u => u.Username)
				.ToList();

			PersonnelComboBox.ItemsSource = _context.Personnel
				.OrderBy(p => p.LastName)
				.ToList();

			UserRoleComboBox.ItemsSource = _context.Roles
				.OrderBy(r => r.RoleName)
				.ToList();
		}

		private void AddRole_Click(object sender, RoutedEventArgs e)
		{
			var roleName = RoleNameBox.Text.Trim();

			if (string.IsNullOrWhiteSpace(roleName))
			{
				MessageBox.Show("Enter role name.");
				return;
			}

			if (_context.Roles.Any(r => r.RoleName == roleName))
			{
				MessageBox.Show("Role already exists.");
				return;
			}

			_context.Roles.Add(new Role
			{
				RoleName = roleName,
				CanManageMaintenance = CanManageMaintenanceBox.IsChecked == true,
				CanManageWarehouse = CanManageWarehouseBox.IsChecked == true,
				CanManageAircraft = CanManageAircraftBox.IsChecked == true,
				CanManagePersonnel = CanManagePersonnelBox.IsChecked == true,
				CanManageRoles = CanManageRolesBox.IsChecked == true
			});

			_context.SaveChanges();

			RoleNameBox.Clear();
			CanManageMaintenanceBox.IsChecked = false;
			CanManageWarehouseBox.IsChecked = false;
			CanManageAircraftBox.IsChecked = false;
			CanManagePersonnelBox.IsChecked = false;
			CanManageRolesBox.IsChecked = false;
			_selectedRole = null;

			LoadData();
		}

		private void CreateUser_Click(object sender, RoutedEventArgs e)
		{
			var username = UsernameBox.Text.Trim();
			var password = PasswordBox.Password;

			if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
			{
				MessageBox.Show("Enter username and password.");
				return;
			}

			if (PersonnelComboBox.SelectedItem is not AMS.Models.HumanResources.Personnel personnel)
			{
				MessageBox.Show("Select personnel.");
				return;
			}

			if (UserRoleComboBox.SelectedItem is not Role role)
			{
				MessageBox.Show("Select role.");
				return;
			}

			if (_context.UserAccounts.Any(u => u.Username == username))
			{
				MessageBox.Show("Username already exists.");
				return;
			}

			if (_context.UserAccounts.Any(u => u.PersonnelId == personnel.Id))
			{
				MessageBox.Show("This personnel already has a user account.");
				return;
			}

			_context.UserAccounts.Add(new UserAccount
			{
				Username = username,
				PasswordHash = PasswordHelper.HashPassword(password),
				IsActive = true,
				PersonnelId = personnel.Id,
				RoleId = role.Id
			});

			_context.SaveChanges();

			UsernameBox.Clear();
			PasswordBox.Clear();
			PersonnelComboBox.SelectedItem = null;
			UserRoleComboBox.SelectedItem = null;
			_selectedUser = null;

			LoadData();
		}

		private void ToggleActive_Click(object sender, RoutedEventArgs e)
		{
			if (UsersGrid.SelectedItem is not UserAccount user)
			{
				MessageBox.Show("Select user.");
				return;
			}

			user.IsActive = !user.IsActive;
			_context.SaveChanges();
			LoadData();
		}

		private void RolesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (RolesGrid.SelectedItem is not Role role)
			{
				_selectedRole = null;
				return;
			}

			_selectedRole = role;

			RoleNameBox.Text = role.RoleName;
			CanManageMaintenanceBox.IsChecked = role.CanManageMaintenance;
			CanManageWarehouseBox.IsChecked = role.CanManageWarehouse;
			CanManageAircraftBox.IsChecked = role.CanManageAircraft;
			CanManagePersonnelBox.IsChecked = role.CanManagePersonnel;
			CanManageRolesBox.IsChecked = role.CanManageRoles;
		}
		private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (UsersGrid.SelectedItem is not UserAccount user)
			{
				_selectedUser = null;
				return;
			}

			_selectedUser = user;

			UsernameBox.Text = user.Username;
			PersonnelComboBox.SelectedItem = user.Personnel;
			UserRoleComboBox.SelectedItem = user.Role;

			ResetPasswordBox.Clear();
			ConfirmResetPasswordBox.Clear();
		}
		private void UpdateRole_Click(object sender, RoutedEventArgs e)
		{
			if (_selectedRole == null)
			{
				MessageBox.Show("Select role.");
				return;
			}

			var roleName = RoleNameBox.Text.Trim();

			if (string.IsNullOrWhiteSpace(roleName))
			{
				MessageBox.Show("Enter role name.");
				return;
			}

			if (_context.Roles.Any(r => r.RoleName == roleName && r.Id != _selectedRole.Id))
			{
				MessageBox.Show("Role already exists.");
				return;
			}

			_selectedRole.RoleName = roleName;
			_selectedRole.CanManageMaintenance = CanManageMaintenanceBox.IsChecked == true;
			_selectedRole.CanManageWarehouse = CanManageWarehouseBox.IsChecked == true;
			_selectedRole.CanManageAircraft = CanManageAircraftBox.IsChecked == true;
			_selectedRole.CanManagePersonnel = CanManagePersonnelBox.IsChecked == true;
			_selectedRole.CanManageRoles = CanManageRolesBox.IsChecked == true;

			_context.SaveChanges();

			_currentUser.Reload(_context);
			MainWindow.Instance?.RefreshUserState();

			LoadData();
		}
		private void DeleteRole_Click(object sender, RoutedEventArgs e)
		{
			if (_selectedRole == null)
			{
				MessageBox.Show("Select role.");
				return;
			}

			if (_selectedRole.RoleName == "Admin")
			{
				MessageBox.Show("Admin role cannot be deleted");
				return;
			}

			if (_currentUser.CurrentRole != null && _selectedRole.Id == _currentUser.CurrentRole.Id)
			{
				MessageBox.Show("You cannot delete the role currently assigned to your account");
				return;
			}

			var viewerRole = _context.Roles.FirstOrDefault(r => r.RoleName == "Viewer");

			if (viewerRole == null)
			{
				viewerRole = new Role
				{
					RoleName = "Viewer",
					CanManageMaintenance = false,
					CanManageWarehouse = false,
					CanManageAircraft = false,
					CanManagePersonnel = false,
					CanManageRoles = false
				};

				_context.Roles.Add(viewerRole);
				_context.SaveChanges();
			}

			var affectedUsers = _context.UserAccounts
				.Where(u => u.RoleId == _selectedRole.Id)
				.ToList();

			foreach (var user in affectedUsers)
			{
				user.RoleId = viewerRole.Id;
			}

			_context.Roles.Remove(_selectedRole);
			_context.SaveChanges();

			_selectedRole = null;
			RoleNameBox.Clear();
			CanManageMaintenanceBox.IsChecked = false;
			CanManageWarehouseBox.IsChecked = false;
			CanManageAircraftBox.IsChecked = false;
			CanManagePersonnelBox.IsChecked = false;
			CanManageRolesBox.IsChecked = false;

			_currentUser.Reload(_context);
			MainWindow.Instance?.RefreshUserState();

			LoadData();
		}
		private void UpdateUser_Click(object sender, RoutedEventArgs e)
		{
			if (_selectedUser == null)
			{
				MessageBox.Show("Select user");
				return;
			}

			var username = UsernameBox.Text.Trim();

			if (string.IsNullOrWhiteSpace(username))
			{
				MessageBox.Show("Enter username");
				return;
			}

			if (PersonnelComboBox.SelectedItem is not AMS.Models.HumanResources.Personnel personnel)
			{
				MessageBox.Show("Select personnel");
				return;
			}

			if (UserRoleComboBox.SelectedItem is not Role role)
			{
				MessageBox.Show("Select role");
				return;
			}

			if (_context.UserAccounts.Any(u => u.Username == username && u.Id != _selectedUser.Id))
			{
				MessageBox.Show("Username already exists");
				return;
			}

			if (_context.UserAccounts.Any(u => u.PersonnelId == personnel.Id && u.Id != _selectedUser.Id))
			{
				MessageBox.Show("This personnel already has a user account");
				return;
			}

			_selectedUser.Username = username;
			_selectedUser.PersonnelId = personnel.Id;
			_selectedUser.RoleId = role.Id;

			if (!string.IsNullOrWhiteSpace(PasswordBox.Password))
			{
				_selectedUser.PasswordHash = PasswordHelper.HashPassword(PasswordBox.Password);
			}

			_context.SaveChanges();

			_currentUser.Reload(_context);
			MainWindow.Instance?.RefreshUserState();

			LoadData();
		}

		private void ResetPassword_Click(object sender, RoutedEventArgs e)
		{
			if (_selectedUser == null)
			{
				MessageBox.Show("Select user.");
				return;
			}

			var newPassword = ResetPasswordBox.Password;
			var confirmPassword = ConfirmResetPasswordBox.Password;

			if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
			{
				MessageBox.Show("Enter new password and confirm it.");
				return;
			}

			if (newPassword != confirmPassword)
			{
				MessageBox.Show("Passwords do not match.");
				return;
			}

			_selectedUser.PasswordHash = PasswordHelper.HashPassword(newPassword);
			_context.SaveChanges();

			ResetPasswordBox.Clear();
			ConfirmResetPasswordBox.Clear();

			MessageBox.Show("Password reset.");
		}
	}
}