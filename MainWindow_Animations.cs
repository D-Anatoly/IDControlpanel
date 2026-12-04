using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace IDCP
{
	public partial class MainWindow : Window
	{
		private async void Animation_ShowUserControl()
		{
			LogBox.VerticalAlignment = VerticalAlignment.Bottom;
			FrameworkElement lg = LogBox as FrameworkElement;
			DoubleAnimation anim = new DoubleAnimation
			{
				From = lg.ActualHeight,
				To = 650,
				Duration = TimeSpan.FromMilliseconds(500),
				EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
			};
			anim.Completed += Anim_OpenCommandManager_Completed;
			LogBox.BeginAnimation(FrameworkElement.HeightProperty, anim);


		}
		private void Anim_OpenCommandManager_Completed(object sender, EventArgs e) => MainHolder.Visibility = Visibility.Visible;


		private async void Animation_HideUserControl()
		{

			FrameworkElement lg = LogBox as FrameworkElement;
			DoubleAnimation anim = new DoubleAnimation
			{
				From = lg.ActualHeight,
				To = MainRow1.ActualHeight + MainRow200.ActualHeight,
				Duration = TimeSpan.FromMilliseconds(500),
				EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
			};

			MainHolder.Visibility = Visibility.Hidden;
			LogBox.BeginAnimation(FrameworkElement.HeightProperty, anim);
			anim.Completed += LogBoxAnim_Completed;
		}

		private void LogBoxAnim_Completed(object sender, EventArgs e)
		{
			LogBox.VerticalAlignment = VerticalAlignment.Stretch;
		}
	}
}
