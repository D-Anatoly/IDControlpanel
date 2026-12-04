using System.Windows.Controls;

using static IDCP.TransactionsLogVM;

namespace IDCP
{
	/// <summary>
	/// Логика взаимодействия для TransactionsLogManager.xaml
	/// </summary>
	public partial class TransactionsLogManager : UserControl
	{

		public TransactionsLogManager()
		{
			InitializeComponent();
			DataContext = new TransactionsLogVM();




			//ListBox_ChooseFile.ItemsSource = AllFiles;
		}



		private void ListViewTransactions_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			TransactionsLogVM vm = new TransactionsLogVM();
			var selectedItem = ListBox_ChooseFile.SelectedItem;
			if (selectedItem is TransactionFilesListElement)
			{
				var path = ((TransactionFilesListElement)selectedItem).Path;
				vm.CreateLogElements(path);
				ListBox_Logs.ItemsSource = vm.VisibleLogs;
			}
		}
	}
}
