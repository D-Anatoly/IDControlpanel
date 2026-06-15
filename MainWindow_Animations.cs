using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace IDCP
{
	public partial class MainWindow : Window
	{
		private async void Anim_OpenCommandManager()
		{

			FrameworkElement lg = LogBox as FrameworkElement;
			DoubleAnimation anim = new DoubleAnimation
			{
				From = lg.ActualHeight,
				To = 650,
				Duration = TimeSpan.FromMilliseconds(1000),
				EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
			};
			anim.Completed += Anim_OpenCommandManager_Completed;
			LogBox.BeginAnimation(FrameworkElement.HeightProperty, anim);


		}
		private void Anim_OpenCommandManager_Completed(object sender, EventArgs e)
		{
			AccessManagerHolder.Visibility = Visibility.Visible;
		}

		private async void Anim_CloseCommandManager()
		{

			FrameworkElement lg = LogBox as FrameworkElement;
			DoubleAnimation anim = new DoubleAnimation
			{
				From = lg.ActualHeight,
				To = MainRow1.ActualHeight + MainRow200.ActualHeight,
				Duration = TimeSpan.FromMilliseconds(1000),
				EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
			};

			AccessManagerHolder.Visibility = Visibility.Hidden;
			LogBox.BeginAnimation(FrameworkElement.HeightProperty, anim);
		}

	}
}
