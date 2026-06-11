using CommunityToolkit.Mvvm.ComponentModel;

namespace IDCP
{
	public partial class MainViewModel : ObservableObject
	{
		//[ObservableProperty]
		//private bool manageAccess;

		////partial void OnManageAccessIsOpenChanged(bool oldValue, bool newValue)
		////{
		////	MessageBox.Show("OnManageAccessIsOpenChanged");
		////}

		//[RelayCommand]
		//private void Refresh()
		//{
		//	MessageBox.Show("RefreshLogCommand");
		//}

		//[RelayCommand]
		//private void ManageAccess_Open()
		//{
		//	ManageAccess = true;
		//}
		//public void GUID_Input_Animation(Brush brush, string color = "#FFFF7F7F", string errorText = "")
		//{
		//	var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF353535"));
		//	GUID_Input.Background = brush;
		//	ColorAnimation colorAnim = new ColorAnimation();
		//	colorAnim.From = (Color)ColorConverter.ConvertFromString(color);
		//	colorAnim.To = (Color)ColorConverter.ConvertFromString("#FF353535");
		//	colorAnim.Duration = new Duration(TimeSpan.FromSeconds(1));
		//	colorAnim.AutoReverse = false;
		//	brush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnim);

		//	ErrorGuidLabel.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
		//	ErrorGuidLabel.Content = errorText;
		//	ErrorGuidLabel.Visibility = Visibility.Visible;
		//}


	}
}
