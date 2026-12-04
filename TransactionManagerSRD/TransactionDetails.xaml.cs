using System.Windows;
using System.Windows.Controls;

namespace IDCP.TransactionManagerSRD
{
	/// <summary>
	/// Логика взаимодействия для TransactionDetails.xaml
	/// </summary>
	public partial class TransactionDetails : UserControl
	{
		public TransactionDetails(object dataContext)
		{
			InitializeComponent();
			this.DataContext = dataContext;
		}


		private void AddedIds_Button_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(addedIds_TBox.Text, TextDataFormat.UnicodeText);
		private void ModifiedIds_Button_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(modifiedIds_TBox.Text, TextDataFormat.UnicodeText);
		private void DeletedIds_Button_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(deletedIds_TBox.Text, TextDataFormat.UnicodeText);
		private void ModelPath_Button_Click(object sender, System.Windows.RoutedEventArgs e) => Clipboard.SetText(modelPath_TBox.Text, TextDataFormat.UnicodeText);
	}
}
