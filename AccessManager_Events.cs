using System.Windows.Controls;

namespace IDCP
{
	public partial class AccessManager : UserControl
	{
		private void DaysListBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			var s = (TextBox)sender;
			if (s.Text.Length > 0) HoursListBox.Text = string.Empty;
		}

		private void HoursListBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			var s = (TextBox)sender;
			if (s.Text.Length > 0) DaysListBox.Text = string.Empty;
		}


		private void CheckBoxIsReturnAccess_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			if ((bool)CheckBoxIsReturnAccess.IsChecked)
			{

				HoursListBox.IsEnabled = false;
				HoursListBox.Text = string.Empty;
				DaysListBox.IsEnabled = false;
				DaysListBox.Text = string.Empty;
			}
			else
			{
				HoursListBox.IsEnabled = true;
				DaysListBox.IsEnabled = true;
			}
		}




	}
}
