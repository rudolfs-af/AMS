using AMS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AMS.Views
{
	public partial class MainWindow : Window
	{
		private readonly Stack<UserControl> _navigationStack = new();
		private readonly CurrentUserService _currentUserService;
		public static MainWindow? Instance { get; private set; }
		private string _currentViewName = "Home";

		public MainWindow()
		{
			InitializeComponent();
			Instance = this;

			_currentUserService = App.ServiceProvider!
				.GetRequiredService<CurrentUserService>();

			SetUserLabel();
			InitializeHomeState();
			UpdateDashboardVisibility();
		}

		private void MainWindow_Loaded(object sender, RoutedEventArgs e)
		{
			SetUserLabel();
			InitializeHomeState();
			UpdateDashboardVisibility();
		}

		private void SetUserLabel()
		{
			var fullName = _currentUserService.CurrentUser?.Personnel?.FullName
				?? _currentUserService.CurrentUser?.Username
				?? "Unknown";

			var roleName = _currentUserService.CurrentRole?.RoleName ?? "-";

			UserTextBlock.Text = $"{fullName} ({roleName})";
		}

		private void Logout_Click(object sender, RoutedEventArgs e)
		{
			var app = (App)Application.Current;

			app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

			_currentUserService.Clear();
			Close();

			var loginWindow = new LoginWindow();
			var loginResult = loginWindow.ShowDialog();

			if (loginResult == true)
			{
				var mainWindow = new MainWindow();
				app.MainWindow = mainWindow;
				app.ShutdownMode = ShutdownMode.OnMainWindowClose;
				mainWindow.Show();
				mainWindow.Activate();
			}
			else
			{
				app.Shutdown();
			}
		}

		private void UpdateDashboardVisibility()
		{
			var role = _currentUserService.CurrentRole;

			if (role == null)
			{
				MaintenanceButton.Visibility = Visibility.Collapsed;
				PersonnelButton.Visibility = Visibility.Collapsed;
				AircraftButton.Visibility = Visibility.Collapsed;
				WarehouseButton.Visibility = Visibility.Collapsed;
				return;
			}

			MaintenanceButton.Visibility =
				role.CanManageMaintenance
				? Visibility.Visible
				: Visibility.Collapsed;

			PersonnelButton.Visibility =
				role.CanManagePersonnel || role.CanManageRoles
				? Visibility.Visible
				: Visibility.Collapsed;

			AircraftButton.Visibility =
				role.CanManageAircraft
				? Visibility.Visible
				: Visibility.Collapsed;

			WarehouseButton.Visibility =
				role.CanManageWarehouse
				? Visibility.Visible
				: Visibility.Collapsed;
		}

		private void InitializeHomeState()
		{
			_navigationStack.Clear();

			MainContent.Content = null;
			MainContent.Visibility = Visibility.Collapsed;
			DashboardGrid.Visibility = Visibility.Visible;

			BreadcrumbPanel.Children.Clear();
			UpdateBreadcrumb();
		}

		public void ShowView(UserControl view)
		{
			if (MainContent.Content is UserControl currentView)
			{
				_navigationStack.Push(currentView);
			}

			DashboardGrid.Visibility = Visibility.Collapsed;
			MainContent.Visibility = Visibility.Visible;

			MainContent.Content = view;

			_currentViewName = view.GetType().Name;
			UpdateBreadcrumb();
		}

		public void Navigate(UserControl view)
		{
			ShowView(view);
		}

		private void Maintenance_Click(object sender, RoutedEventArgs e)
		{
			ShowView(new Maintenance.MaintenanceMenuView());
		}

		private void Personnel_Click(object sender, RoutedEventArgs e)
		{
			ShowView(new Personnel.PersonnelMenuView());
		}

		private void Aircraft_Click(object sender, RoutedEventArgs e)
		{
			ShowView(new Aircraft.AircraftMenuView());
		}

		private void Warehouse_Click(object sender, RoutedEventArgs e)
		{
			ShowView(new Warehouse.WarehouseMenuView());
		}

		private string GetDisplayName(UserControl view)
		{
			var prop = view.GetType().GetProperty("DisplayName");
			return prop?.GetValue(view)?.ToString() ?? view.GetType().Name;
		}

		private void AddBreadcrumbItem(string text, Action action)
		{
			var txt = new TextBlock
			{
				Text = text,
				Foreground = Brushes.LightBlue,
				TextDecorations = TextDecorations.Underline,
				Cursor = System.Windows.Input.Cursors.Hand,
				Margin = new Thickness(5, 0, 5, 0),
				VerticalAlignment = VerticalAlignment.Center
			};

			txt.MouseLeftButtonUp += (s, e) => action();
			BreadcrumbPanel.Children.Add(txt);
		}

		private void AddSeparator()
		{
			BreadcrumbPanel.Children.Add(new TextBlock
			{
				Text = ">",
				Foreground = Brushes.White,
				Margin = new Thickness(2, 0, 2, 0),
				VerticalAlignment = VerticalAlignment.Center
			});
		}

		private void NavigateToIndex(int index)
		{
			var items = _navigationStack.Reverse().ToList();

			if (index < 0 || index >= items.Count)
				return;

			_navigationStack.Clear();

			for (int i = 0; i < index; i++)
			{
				_navigationStack.Push(items[i]);
			}

			MainContent.Content = items[index];
			UpdateBreadcrumb();
		}

		private void UpdateBreadcrumb()
		{
			BreadcrumbPanel.Children.Clear();

			AddBreadcrumbItem("Home", InitializeHomeState);

			int index = 0;

			foreach (var view in _navigationStack.Reverse())
			{
				int capturedIndex = index;

				AddSeparator();

				AddBreadcrumbItem(
					GetDisplayName(view),
					() => NavigateToIndex(capturedIndex)
				);

				index++;
			}

			if (MainContent.Content is UserControl current)
			{
				AddSeparator();

				BreadcrumbPanel.Children.Add(new TextBlock
				{
					Text = GetDisplayName(current),
					Foreground = Brushes.White,
					FontWeight = FontWeights.Bold,
					Margin = new Thickness(5, 0, 5, 0),
					VerticalAlignment = VerticalAlignment.Center
				});
			}
		}

		public void RefreshUserState()
		{
			SetUserLabel();
			UpdateDashboardVisibility();
		}
	}
}