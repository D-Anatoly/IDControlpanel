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
			AccessManager accessManager = new AccessManager();
			AccessManagerHolder.Child = accessManager;


			Asyncs.LogsDecrypted += OnLogsDecrypted;
			RefreshLog();
		}
		static List<ListBoxItem> lbEmpty = new List<ListBoxItem>();

		// Обновляет окно с логами
		private async void OnLogsDecrypted(object sender, LogsDecryptedEventArgs args)
		{
			LogBox.ItemsSource = lbEmpty;
			LogBox.ItemsSource = args.lbItems;
		}

		static List<System.Windows.Controls.ItemCollection> LogBoxRaw;

		// запускает обновление лога
		public async void RefreshLog()
		{
			Encoding encoding = Encoding.GetEncoding(1251);
			string[] input = File.ReadAllLines(Properties.Resources.LogsPath, encoding);


			(new Asyncs()).GetLogsAsync(input);

			KnownUsersListBox.ItemsSource = File.ReadAllLines(Properties.Resources.UsersFilePath).ToList().OrderBy(_ => _);
		}



		private void Manage_Click(object sender, RoutedEventArgs e)
		{
			Anim_OpenCommandManager();
		}
	}
}
