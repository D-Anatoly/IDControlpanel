using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

		public MainWindow()
		{
			InitializeComponent();


			Asyncs.LogsDecrypted += OnLogsDecrypted;
			RefreshLog();
		}
		static List<ListBoxItem> lbEmpty = new List<ListBoxItem>();


		private async void OnLogsDecrypted(object sender, LogsDecryptedEventArgs args)
		{
			LogBox.ItemsSource = lbEmpty;
			LogBox.ItemsSource = args.lbItems;
		}

		public async void RefreshLog()
		{
			Encoding encoding = Encoding.GetEncoding(1251);
			string[] input = File.ReadAllLines(Properties.Resources.Main_LogsPath, encoding);


			(new Asyncs()).GetLogsAsync(input);

			KnownUsersListBox.ItemsSource = File.ReadAllLines(Properties.Resources.Main_Usernames).ToList().OrderBy(_ => _);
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
	}
}
