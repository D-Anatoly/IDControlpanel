using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using IDCP.Dictionaries;

namespace IDCP.TransactionManagerSRD
{
	internal class TransactionSRD_Model
	{
		string BasePath = Properties.Resources.Transactions_FilePath;
		public List<TransactionSRDFileElement> GetTransactionSRDFolders()
		{
			List<TransactionSRDFileElement> output = new List<TransactionSRDFileElement>();
			var folders = Directory.EnumerateDirectories(BasePath);
			foreach (var folder in folders)
			{
				var folderName = folder.Replace(BasePath + "\\", string.Empty);
				output.Add
					(
						new TransactionSRDFileElement { IsFolder = true, Path = folder, Username = folderName }
					);
			}
			return output;
		}
		public List<TransactionSRDFileElement> GetTransactionSRDFiles(int month = 0, int year = 0, string path = null)
		{
			string thisMonth;
			string thisYear;
			string currentPath;

			if ((month == 0 || year == 0) && path is not null)
			{
				currentPath = path;
			}
			else if ((month == 0 || year == 0) && path is null)
			{
				DateTime dtNow = DateTime.Now;
				MonthDictionary.MonthDict.TryGetValue(dtNow.Month, out thisMonth);
				thisYear = dtNow.Year.ToString();
				currentPath = @$"{BasePath}\{thisMonth} {thisYear}";
			}
			else
			{
				MonthDictionary.MonthDict.TryGetValue(month, out thisMonth);
				thisYear = year.ToString();
				currentPath = @$"{BasePath}\{thisMonth} {thisYear}";
			}
			var files = Directory.EnumerateFiles(currentPath);
			return GetTransactionSRDFilesByPaths(files);
		}
		public List<TransactionSRDFileElement> GetTransactionSRDFiles(string path)
		{
			var files = Directory.EnumerateFiles(path);
			return GetTransactionSRDFilesByPaths(files);
		}
		public List<TransactionSRDFileElement> GetTransactionSRDFilesByPaths(IEnumerable<string> paths)
		{
			var collection = new List<TransactionSRDFileElement>();
			foreach (string _path in paths)
			{
				string path = _path.Substring(_path.LastIndexOf('\\') + 1);
				string[] parts = path.Split(' ');
				collection.Add
					(
						new TransactionSRDFileElement { Date = parts[0], Username = parts[1], Path = _path }
					);
			}
			collection = new List<TransactionSRDFileElement>(collection.OrderBy(_ => System.DateTime.Parse(_.Date)).Reverse());

			return collection;
		}



		public List<TransactionManagerSRD.TransactionLogSDRElement> GetTransactionSRDLogs(object input, string filterByModel = null)
		{

			if (input is not TransactionSRDFileElement) throw new Exception($"GetTransactionSDRLogs recieved {input.GetType()} (not TransactionSDRFileElement");

			var _input = input as TransactionSRDFileElement;
			var allLinesDecrypted = File.ReadAllLines(_input.Path);

			List<TransactionManagerSRD.TransactionLogSDRElement> logs = new List<TransactionManagerSRD.TransactionLogSDRElement>();

			foreach (string line in allLinesDecrypted)
			{
				try
				{
					var decrypted = Asyncs.Decrypt(line);
					string[] array = decrypted.Split('#');

					if (filterByModel is not null && !array[10].Contains(filterByModel)) continue;
					var a = new TransactionManagerSRD.TransactionLogSDRElement
					{
						DTime = DateTime.Parse(array[0]),
						AddedElementsCount = int.Parse(array[1]),
						ModifiedElementsCount = int.Parse(array[2]),
						DeletedElementsCount = int.Parse(array[3]),
						AddedIds = array[4],
						ModifiedIds = array[5],
						DeletedIds = array[6],
						TransactionName = array[7],
						Categories = array[8],
						ActiveView = array[9],
						ModelName = array[10],
						ModelPath = array[11]
					};

					logs.Add(a);
				}
				catch (Exception ex)
				{
					logs.Add
						(
							new TransactionManagerSRD.TransactionLogSDRElement
							{
								DTime = DateTime.MinValue,
								AddedIds = ex.Message,
								TransactionName = "ОШИБКА ЧТЕНИЯ IDCP",
								ModifiedIds = line
							}
						);
				}
			}
			return logs;
		}


		public class FolderEq
		{
			public FolderEq(string fullPath) => FullPath = fullPath;
			public string FullPath;
			public string Name
			{
				get
				{
					var lastChar = FullPath.ToArray().LastIndexOf("\\") + 1;
					return FullPath.Substring(lastChar);
				}
			}
			public int Month
			{
				get
				{
					string[] nameArray = Name.Split(' ');
					return MonthDictionary.MonthDict.FirstOrDefault(x => x.Value == nameArray[0]).Key;
				}
			}
			public int Year
			{
				get
				{
					string[] nameArray = Name.Split(' ');
					return int.Parse(nameArray[1]);
				}
			}
			public DateTime Date { get { return DateTime.Parse($"01.{Month}.{Year}"); } }
		}

		public IEnumerable<TransactionSRDFileElement> GetLastTransactionFilesByDays(DateTime startDate)
		{
			DateTime endDate = DateTime.Now;

			var allFolders = Directory.EnumerateDirectories(BasePath);
			List<string> folders = new List<string>();

			foreach (var folder in allFolders)
			{
				var obj = new FolderEq(folder);
				// минус 1 месяц т.к. название папки округляет до месяца, точная проверка в return
				if (obj.Date > startDate.AddMonths(-1) && obj.Date < endDate)
				{
					folders.Add(folder);
				}

			}

			var elements = new List<TransactionSRDFileElement>();
			foreach (var folder in folders)
			{
				var currentElements = GetTransactionSRDFiles(folder);
				elements.AddRange(currentElements);
			}
			return elements.Where(_ => DateTime.Parse(_.Date) >= startDate);
		}

		public List<TransactionLogSDRElement> GetElementHistory(IEnumerable<TransactionSRDFileElement> elements, string id, string modelname)
		{
			List<TransactionLogSDRElement> current = new List<TransactionLogSDRElement>();
			foreach (var element in elements)
			{
				var logs = GetTransactionSRDLogs(element, modelname).Cast<TransactionLogSDRElement>();

				foreach (var e in logs)
				{
					var deleted = e.DeletedIds.Split(';');
					if (deleted.Contains(id)) { e.SearchOperation = TransactionLogSDRElement.OperationEnum.Deleted; current.Add(e); continue; }
					var added = e.AddedIds.Split(';');
					if (added.Contains(id)) { e.SearchOperation = TransactionLogSDRElement.OperationEnum.Added; current.Add(e); continue; }
					var modified = e.ModifiedIds.Split(';');
					if (modified.Contains(id)) { e.SearchOperation = TransactionLogSDRElement.OperationEnum.Modified; current.Add(e); continue; }
				}
			}
			return current;
		}


	}

}
