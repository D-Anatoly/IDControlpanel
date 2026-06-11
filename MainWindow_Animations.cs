using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace IDCP
{
	public partial class MainWindow : Window
	{
		private void Anim_OpenCommandManager()
		{
			FrameworkElement lg = LogBox as FrameworkElement;
			DoubleAnimation anim = new DoubleAnimation
			{

				From = lg.ActualHeight,
				To = 200,
				Duration = TimeSpan.FromMilliseconds(1000),
				EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
			};

			LogBox.BeginAnimation(FrameworkElement.HeightProperty, anim);

		}

	}
}
