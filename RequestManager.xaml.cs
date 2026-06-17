using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
namespace IDCP
{
	/// <summary>
	/// Логика взаимодействия для Window1.xaml
	/// </summary>
	public partial class RequestManager : UserControl
	{
		string[] CommandsArray { get; set; }

		public RequestManager()
		{
			InitializeComponent();

			CommandsList.ItemsSource = File.ReadAllLines(Properties.Resources.AllKnownCommands);
			RefreshCommandsOnWait();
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
			var command = CommandsList.SelectedItem;
			if (command != null) return command.ToString();
			else return null;

		}


		private void SendGrantAccess(string username, string commandname, string hours)
		{
			string guid = Guid.NewGuid().ToString();
			string message = Asyncs.Crypt($"{guid} <{username}> {commandname} {hours}");
			File.AppendAllText(Properties.Resources.CommandsToPublish, message);
		}

		public void RefreshCommandsOnWait()
		{
			string[] allCryptedLines = File.ReadAllLines(Properties.Resources.CommandsToPublish);
			List<string> allDecryptedLines = new List<string>();
			foreach (string _ in allCryptedLines)
			{
				string dec = Asyncs.Decrypt(_);
				if (dec.Contains("<"))
				{
					var parts = dec.Split(' ');
					if (parts[3] == "0")
					{
						allDecryptedLines.Add($"{parts[1]} утратит доступ к {parts[2]}");
					}
					else
					{
						allDecryptedLines.Add($"{parts[1]} получит доступ к {parts[2]} на {parts[3]} час(ов)");
					}
				}
			}
			CommandsOnWait.ItemsSource = allDecryptedLines;
		}

		private void Confirm_SendRequest_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}
