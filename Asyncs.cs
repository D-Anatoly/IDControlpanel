using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace IDCP
{
	public class Asyncs
	{

		static readonly int SEED = int.Parse(Properties.Resources.Seed);

		public static event EventHandler<LogsDecryptedEventArgs> LogsDecrypted;

		public class LogsDecryptedEventArgs : EventArgs
		{
			public List<LogElement> lbItems;
		}
		public class LogElement
		{
			public string TextToShow { get => $"{Position}. {Text}"; }
			private int Position;
			private string Text;

			public LogCategory Category = LogCategory.Undefined;
			public LogSubCategory SubCategory = LogSubCategory.Undefined;
			public string _category { get => Category.ToString(); }
			public string _subcategory { get => SubCategory.ToString(); }
			public bool HighlightYellow { get; set; }
			public bool HighlightRed { get; set; }
			public LogElement(int position, string input)
			{
				Position = position;
				if (input.Contains("заблокирован")) HighlightYellow = true;
				if (input.Contains("СЕРВЕРНУЮ")) HighlightRed = true;

				if (input.StartsWith("#") || input.Count(_ => _ == '#') == 2)
				{
					string[] parts = input.Split('#');

					if (parts[1].StartsWith("AUTH"))
					{ Text = parts[2]; Category = LogCategory.Auth; SubCategory = LogSubCategory.AUTH; }

					else if (parts[1].StartsWith("MODEL"))
					{
						Text = parts[2]; Category = LogCategory.Model;
						if (parts[1].EndsWith("_BL")) SubCategory = LogSubCategory.MODEL_BL;
						else if (parts[1].EndsWith("_OPENED")) SubCategory = LogSubCategory.MODEL_OPENED;
						else if (parts[1].EndsWith("_CLOSED")) SubCategory = LogSubCategory.MODEL_CLOSED;

					}
					else if (parts[1].StartsWith("COMMAND"))
					{
						Text = parts[2]; Category = LogCategory.Command;
						if (parts[1].EndsWith("_GETACCESS")) SubCategory = LogSubCategory.COMMAND_GETACCESS;
						else if (parts[1].EndsWith("_ERROR")) SubCategory = LogSubCategory.COMMAND_ERROR;
						else if (parts[1].EndsWith("_GET")) SubCategory = LogSubCategory.COMMAND_GET;
						else if (parts[1].EndsWith("_DENIED")) SubCategory = LogSubCategory.COMMAND_DENIED;

					}
					else
					{
						Text = parts[2];
						Category = LogCategory.Undefined;
						SubCategory = LogSubCategory.Undefined;
					}
				}
				else
				{
					Text = input;
					Category = LogCategory.Undefined;
					SubCategory = LogSubCategory.Undefined;
				}
			}
		}
		public enum LogCategory
		{
			Undefined,
			Auth,
			Model,
			Command

		}
		public enum LogSubCategory
		{
			Undefined,
			AUTH,
			MODEL_BL,
			MODEL_OPENED,
			MODEL_CLOSED,
			COMMAND_GETACCESS,
			COMMAND_ERROR,
			COMMAND_GET,
			COMMAND_DENIED
		}

		async public void GetLogsAsync(string[] input)
		{
			var usersFile = File.ReadAllLines(Properties.Resources.Main_Usernames);

			input.Reverse();
			int counter_max = 1500;
			int counter = 0;
			List<LogElement> listBoxItems = new List<LogElement>();

			// фикс повторящихся строк
			string _previousStr = null;
			foreach (string str in input)
			{
				if (_previousStr is not null)
				{
					if (str == _previousStr) { continue; }
				}
				_previousStr = str;
				List<string> total = new List<string>();
				//расшифровка
				string output = Decrypt(str);

				}

				string output = string.Concat(total.Select(x => (char)(int.Parse(x) - SEED)));
				List<string> total = new List<string>();
				//кодировка
				byte[] bytes = Encoding.GetEncoding(28591).GetBytes(output);
				output = Encoding.UTF8.GetString(bytes);

				}

				string output = string.Concat(total.Select(x => (char)(int.Parse(x) - SEED)));
				List<string> total = new List<string>();
				//кодировка
				byte[] bytes = Encoding.GetEncoding(28591).GetBytes(output);
				output = Encoding.UTF8.GetString(bytes);

				}

				string output = string.Concat(total.Select(x => (char)(int.Parse(x) - SEED)));
				List<string> total = new List<string>();
				//кодировка
				byte[] bytes = Encoding.GetEncoding(28591).GetBytes(output);
				output = Encoding.UTF8.GetString(bytes);

				}

				string output = string.Concat(total.Select(x => (char)(int.Parse(x) - SEED)));

				//кодировка
				byte[] bytes = Encoding.GetEncoding(28591).GetBytes(output);
				output = Encoding.UTF8.GetString(bytes);

				// проверка и запись в базу всех имен пользователей
				if (output.Contains("авторизовался"))
				{
					string name = Regex.Match(output, @"<([^>]*)").Groups[1].ToString() ?? "@default";
					WriteIfUserNew(Properties.Resources.Main_Usernames, name);
				}
				//проверка фильтры
				if (!EventsFilter.CheckString(output)) { continue; }

				counter++;
				if (counter <= counter_max)
				{

					listBoxItems.Add(new LogElement(counter, output));

				}
				else { break; }
			}
			LogsDecrypted.Invoke(this, new LogsDecryptedEventArgs { lbItems = listBoxItems });
		}

		private void WriteIfUserNew(string Main_Usernames, string name)
		{
			List<string> allKnownUsers = File.ReadAllLines(Main_Usernames).ToList();
			if (!allKnownUsers.Contains(name))
			{
				File.AppendAllText(Main_Usernames, name + "\r\n");
			}
		}

		public static string[] GetKnownUsers(ItemCollection items)
		{
			List<string> users = new List<string>();

			foreach (ListBoxItem item in items)
			{
				var matchParam = Regex.Match(item.Content.ToString(), @"<([^>]*)");
				users.Add(matchParam.Groups[1].ToString());

			}
			return users.Distinct().ToArray();

		}


		public static string Decrypt(string str)
		{
			char[] inputChar = str.ToCharArray();

			var len = inputChar.Length;
			List<string> total = new List<string>();
			for (int i = 0; i < len; i += 4)
			{
				total.Add($"{inputChar[i].ToString() + inputChar[i + 1].ToString() + inputChar[i + 2].ToString() + inputChar[i + 3].ToString()}");
			}

			string output = string.Concat(total.Select(x => (char)(int.Parse(x) - SEED)));


			byte[] bytes = Encoding.GetEncoding(28591).GetBytes(output);
			output = Encoding.UTF8.GetString(bytes);
			return output;
		}

		public static string Crypt(string str)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(str);
			List<int> _output = new List<int>();
			foreach (byte b in bytes)
			{
				_output.Add(b + SEED);
			}
			string output = string.Join("", _output);
			output = output + "\r\n";
			return output;
		}
	}
}