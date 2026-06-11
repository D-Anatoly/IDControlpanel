using System.Windows;
using System.Windows.Input;

namespace IDCP
{
	public partial class MainWindow : Window
	{
		private void Exit_Clicked(object sender, MouseButtonEventArgs e) => this.Close();
		private void Minimize_Clicked(object sender, MouseButtonEventArgs e) => this.WindowState = WindowState.Minimized;
		private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshLog();
		private void DragZone_LeftButtonPressed(object sender, System.Windows.Input.MouseButtonEventArgs e) => this.DragMove();



	}
}
