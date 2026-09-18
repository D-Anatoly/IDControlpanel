using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace IDCP
{
	/// <summary>
	/// Логика взаимодействия для Window1.xaml
	/// </summary>
	public partial class RequestsManager : UserControl
	{
		string[] CommandsArray { get; set; }

		public RequestsManager()
		{
			InitializeComponent();

			FillChooseRequestWindow();
			RefreshPendingList();

		}

		private void RefreshPendingList()
		{
			RequestsOutputList.Tag = "Ожидают выполнения";

			var cryptedStrings = File.ReadLines(Properties.Resources.Requests_PendingPath);
			List<string> uncryptedStrings = new List<string>();
			List<ListBoxItem> pendings = new List<ListBoxItem>();

			foreach (string _ in cryptedStrings)
			{
				if (!_.IsWhiteSpace())
				{
					string[] raw = Asyncs.Decrypt(_).Split(' ');

					ListBoxItem lbi = new ListBoxItem { Content = $"Запрос <{raw[1]}> пользователю {raw[0]} от {raw[2]} {raw[3]}" };
					pendings.Add(lbi);
				}
			}
			pendings.Reverse();
			RequestsOutputList.ItemsSource = pendings;
		}

		// для сортировки отчетов, они приходят не по порядку
		private class ResponseTag()
		{
			public string Path { get; set; }
			public string DateTimeForSort { get; set; }
		}
		private void RefreshResponseList()
		{
			RequestsOutputList.Tag = "Просмотр отчетов";

			//var allFiles = Directory.GetFiles(Properties.Resources.Requests_ResponsePath);
			var allFiles = Directory.GetFiles($@"{Properties.Resources.Requests_ResponsePath}");

			List<ListBoxItem> responses = new List<ListBoxItem>();
			foreach (string _ in allFiles)
			{
				string[] raw = _.Replace(Properties.Resources.Requests_ResponsePath, " ").Split(' ');

				string hoursAddZero = raw[4].Count() == 1 ? $"0{raw[4]}" : raw[4];
				string dateTimeToSortFormula = $"{raw[3]}{raw[2]}{raw[1]}{hoursAddZero}{raw[5]}{raw[6]}";

				ListBoxItem lbi = new ListBoxItem
				{
					Content = $"Отчет <{raw[8]}> пользователя <{raw[7]}> от {raw[1]}.{raw[2]}.{raw[3]} {raw[4]}:{raw[5]}:{raw[6]}",
					Tag = new ResponseTag { Path = _, DateTimeForSort = dateTimeToSortFormula }
				};
				responses.Add(lbi);
			}


			responses = responses.OrderBy(_ => (_.Tag as ResponseTag).DateTimeForSort).Reverse().ToList();


			RequestsOutputList.ItemsSource = responses;
		}



		private void FillChooseRequestWindow()
		{
			List<ListBoxItem> requests = new List<ListBoxItem>
			{
				new ListBoxItem { Content="Запросить доступ к командам", Tag = "RequestShowAccess" },
				new ListBoxItem { Content="Запросить установленную версию плагина", Tag = "GetPluginVersion" }
			};
			RequestsList.ItemsSource = requests;
		}


		private string GetUsername()
		{
			Window mainWindow = Window.GetWindow(this);
			MainWindow w = (MainWindow)mainWindow;
			var result = w.KnownUsersListBox.SelectedItem;
			if (result != null) return result.ToString();

			else return null;
		}
		private string GetSelectedCommand()
		{
			var command = RequestsList.SelectedItem;
			if (command != null)
			{
				ListBoxItem lbi = (ListBoxItem)command;
				return lbi.Tag.ToString();
			}
			else return null;

		}





		private void Confirm_SendRequest_Click(object sender, RoutedEventArgs e)
		{
			string username = GetUsername();
			string selectedCommand = GetSelectedCommand();
			if (GetUsername() == null || GetSelectedCommand() == null) return;


			// Формат: <username> RequestID DateTime
			// Формат: diachenko_as RequestShowAccess 16.06.2026 16:14
			string uncrypted = $"<{username}> {selectedCommand} {DateTime.Now.ToString()}";
			string crypted = Asyncs.Crypt(uncrypted);
			File.AppendAllText(Properties.Resources.Requests_PendingPath, crypted);
			RefreshPendingList();
		}

		private void ChangeViewMode_Click(object sender, RoutedEventArgs e)
		{
			if (RequestsOutputList.Tag.ToString() == "Ожидают выполнения")
			{
				RefreshResponseList();
				ChangeViewMode.Content = "Показать запросы";
			}
			else
			{
				RefreshPendingList();
				ChangeViewMode.Content = "Показать отчеты";
			}

		}


		private void RequestsOutput_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			try
			{
				if (RequestsOutputList.Tag.ToString() == "Просмотр отчетов")
				{
					ListBoxItem item = (ListBoxItem)RequestsOutputList.SelectedItem;
					ResponseTag responseTag = item.Tag as ResponseTag;
					string path = responseTag.Path;

					if (File.Exists(path))
					{
						string[] content = File.ReadAllLines(path);

						string f = Asyncs.Decrypt(content[0]);
						MessageBox.Show(f);
					}
				}
			}
			catch (Exception ex) { }
		}
	}
}
