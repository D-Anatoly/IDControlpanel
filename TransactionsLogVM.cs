using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace IDCP
{
	public class TransactionsLogVM : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
		public ObservableCollection<TransactionLogElement> VisibleLogs { get; set; }
		//private ObservableCollection<TransactionFilesListElement> _allFiles { get; set; }
		public ObservableCollection<TransactionFilesListElement> AllFiles { get; set; }

		public TransactionsLogVM()
		{
			//MainWindow.UserSelected += MainWindow_UserSelected;
			GetTransactionsFiles();
		}

		//private void MainWindow_UserSelected(object sender, MainWindow.UserSelectedEventArgs e)
		//{
		//	GetTransactionsFiles(e.Username);
		//}
		private void GetTransactionsFiles(string pattern = null)
		{
			var paths = Directory.EnumerateFiles(Properties.Resources.Transactions_FilePath).Reverse();
			var collection = new ObservableCollection<TransactionFilesListElement>();
			foreach (string _path in paths)
			{
				string path = _path.Substring(_path.LastIndexOf('\\') + 1);
				string[] parts = path.Split(' ');
				collection.Add(
					new TransactionFilesListElement { Date = parts[0], Username = parts[1], Path = _path }
					);
			}
			collection = new ObservableCollection<TransactionFilesListElement>(collection.OrderBy(_ => System.DateTime.Parse(_.Date)).Reverse());
			if (pattern is not null)
			{
				collection = new ObservableCollection<TransactionFilesListElement>(collection.Where(_ => _.Username.Contains(pattern))
					.OrderBy(_ => System.DateTime.Parse(_.Date)).Reverse()
					//.OrderBy(_ => _.Date.Substring(3, 2)).Reverse()
					//.OrderBy(_ => _.Date.Substring(6, 4))
					);
			}
			AllFiles = collection;
			OnPropertyChanged(nameof(AllFiles));
		}


		public ObservableCollection<TransactionLogElement> CreateLogElements(string path)
		{
			var collection = new ObservableCollection<TransactionLogElement>();


			IEnumerable<string> lines = Enumerable.Reverse(File.ReadAllLines(path));
			foreach (string line in lines)
			{
				string decrypted = Asyncs.Decrypt(line);
				string[] parts = decrypted.Split('#');

				collection.Add(new TransactionLogElement
				{
					Time = parts[0],
					ElementsCount = parts[1],
					Categories = parts[2],
					TransactionName = parts[3],
					ActiveView = parts[4],
					ModelName = parts[5],
					ModelPath = parts.Count() > 6 ? parts[6] : null
				});
			}
			VisibleLogs = collection;
			return collection;
		}


		public class TransactionFilesListElement
		{
			public string Date { get; set; }
			public string Username { get; set; }
			public string Path { get; set; }
		}
		public class TransactionLogElement
		{
			public string Time { get; set; }
			public string ElementsCount { get; set; }
			public string Categories { get; set; }
			public string TransactionName { get; set; }
			public string ActiveView { get; set; }
			public string ModelName { get; set; }
			public string ModelPath { get; set; }
		}

	}
}
