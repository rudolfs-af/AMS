using System.Windows;

namespace AMS.Views.Maintenance
{
	public partial class DescriptionWindow : Window
	{
		public string DescriptionText => DescriptionTextBox.Text;

		public DescriptionWindow(string text)
		{
			InitializeComponent();
			DescriptionTextBox.Text = text;
		}
		private void Ok_Click(object sender, RoutedEventArgs e)
		{
			this.DialogResult = true;
		}
	}
}