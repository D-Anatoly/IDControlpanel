using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace IDCP
{
	public class TransactionsLogVM
	{
		public ObservableCollection<TransactionLogElement> VisibleLogs { get; set; }
		private ObservableCollection<TransactionFilesListElement> _allFiles { get; set; }
		public ObservableCollection<TransactionFilesListElement> AllFiles { get => GetTransactionsFiles(); }
		private ObservableCollection<TransactionFilesListElement> GetTransactionsFiles()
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
			return collection;
		}


		public ObservableCollection<TransactionLogElement> CreateLogElements(string path)
		{
			var collection = new ObservableCollection<TransactionLogElement>();

			var lines = File.ReadAllLines(path).Reverse();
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
					ModelName = parts[5]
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
		}

	}
}
