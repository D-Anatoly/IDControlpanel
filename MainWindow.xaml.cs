using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;

using static IDCP.Asyncs;

namespace IDCP
{
	/// <summary>
	/// Логика взаимодействия для MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
		public MainWindow()
		{
			InitializeComponent();

			Asyncs.LogsDecrypted += OnLogsDecrypted;
			RefreshLog();
		}
		static List<ListBoxItem> lbEmpty = new List<ListBoxItem>();


		private async void OnLogsDecrypted(object sender, LogsDecryptedEventArgs args)
		{
			var d = (MainViewModel)(this.DataContext);
			d.LogBoxCollection.Clear();
			d.LogBoxCollection = new ObservableCollection<LogElement>(args.lbItems);
			//this.OnPropertyChanged(nameof(LogBoxCollection));
		}

		public async void RefreshLog()
		{
			Encoding encoding = Encoding.GetEncoding(1251);
			string[] input = File.ReadAllLines(Properties.Resources.Main_LogsPath, encoding);

			(new Asyncs()).GetLogsAsync(input);

			//KnownUsersListBox.ItemsSource = File.ReadAllLines(Properties.Resources.Main_Usernames).ToList().OrderBy(_ => _);
		}

		private void Manage_Click(object sender, RoutedEventArgs e) => ManageControlVisibility<AccessManager>();
		private void Requests_Click(object sender, RoutedEventArgs e) => ManageControlVisibility<RequestsManager>();
		private void ManageControlVisibility<T>() where T : UserControl, new()
		{
			if (MainHolder.Visibility == Visibility.Hidden)
			{
				T usercontrol = new T();
				MainHolder.Child = usercontrol;

				Animation_ShowUserControl();
			}
			else
			{
				if (MainHolder.Child is T)
				{
					Animation_HideUserControl();
				}
				else
				{
					T requestsManager = new T();
					MainHolder.Child = requestsManager;
				}
			}
		}

		private void TransactionLog_Click(object sender, RoutedEventArgs e)
		{
			//isTransactionManagerOpened = !isTransactionManagerOpened;
		}

		private void FilterClicked(object sender, RoutedEventArgs e)
		{

			var listBox = sender as ListBox;
			var selectedObject = listBox.SelectedItem;
			if (selectedObject is not null)
			{
				var eventsFilter = (EventsFilter)selectedObject;
				eventsFilter.IsShown = !eventsFilter.IsShown;

				listBox.UnselectAll();

				RefreshLog();
			}
		}

		private void KnownUsersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			//ListBox lbox = e.Source as ListBox;
			//var _username = lbox.SelectedItem.ToString();
			//if (isTransactionManagerOpened)
			//{
			//	UserSelected.Invoke(this, new UserSelectedEventArgs() { Username = _username });
			//}
			//else
			//{
			//	RefreshLog();
			//	((MainViewModel)(this.DataContext)).SortLogBoxBySelectedUser(_username);
			//}
		}


	}
}
