using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace IDCP
{
	internal class Asyncs
	{

		static readonly int SEED = int.Parse(Properties.Resources.Seed);

		public static event EventHandler<LogsDecryptedEventArgs> LogsDecrypted;

		public class LogsDecryptedEventArgs : EventArgs
		{
			public List<ListBoxItem> lbItems;
		}

		async public void GetLogsAsync(string[] input)
		{
			var usersFile = File.ReadAllLines(Properties.Resources.Main_Usernames);

			input.Reverse();
			int counter_max = 999;
			int counter = 0;
			List<ListBoxItem> listBoxItems = new List<ListBoxItem>();

			// фикс повторящихся строк
			string _previousStr = null;
			foreach (string str in input)
			{
				if (_previousStr is not null)
				{
					if (str == _previousStr) { continue; }
				}
				_previousStr = str;

				counter++;
				//расшифровка
				string output = Decrypt(str);

				// проверка и запись в базу всех имен пользователей
				if (output.Contains("авторизовался"))
				{
					string name = Regex.Match(output, @"<([^>]*)").Groups[1].ToString() ?? "@default";
					WriteIfUserNew(Properties.Resources.Main_Usernames, name);
				}

				if (counter <= counter_max)
				{
					listBoxItems.Add(new ListBoxItem() { Content = $"{counter}. {output}" });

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