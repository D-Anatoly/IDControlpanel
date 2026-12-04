using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;


namespace IDCP.TransactionManagerSRD
{
	internal class TransactionSRD_VM : INotifyPropertyChanged
	{
		public TransactionSRD_VM()
		{
			SharedPublisher.UserSelected += OnUserSelected;
			FillFiles();
		}

		private void FillFiles() => FilesByDate = new ObservableCollection<TransactionSRDFileElement>((new TransactionSRD_Model()).GetTransactionSRDFiles());
		private string UsernameSelectedHolder;
		private void OnUserSelected(object sender, SharedPublisher.UserSelectedEventArgs e)
		{
			if (e.IsValid) UsernameSelectedHolder = e.Username;
			else UsernameSelectedHolder = string.Empty;

			OnPropertyChanged(nameof(FilesByDate));
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		//public bool IsCommandActive
		//{
		//	get;
		//	set { field = value; OnPropertyChanged(); }
		//} = true;

		//public string Field1
		//{
		//	get;
		//	set
		//	{
		//		if (field != value)
		//		{
		//			field = value;
		//			OnPropertyChanged();
		//		}
		//	}
		//}


		public ObservableCollection<TransactionSRDFileElement> FilesByDate
		{
			get
			{
				if (UsernameSelectedHolder.IsWhiteSpace() || UsernameSelectedHolder is null) return field;
				else return new ObservableCollection<TransactionSRDFileElement>(field.Where(_ => _.Username == UsernameSelectedHolder));
			}
			set
			{
				field = value;
				if (value.Any() && (value.First() as TransactionSRDFileElement).IsFolder == true)
				{
					IsFolderViewOpened = true;
				}
				else
				{
					IsFolderViewOpened = false;
				}

				OnPropertyChanged();
			}
		}

		public ObservableCollection<TransactionLogSDRElement> Transactions
		{
			get; set
			{
				field = value;
				OnPropertyChanged(nameof(Transactions));
			}
		}
		public bool IsFolderViewOpened { get; set { field = value; OnPropertyChanged(); } }



		public bool IsResultsReady { get; set { field = value; OnPropertyChanged(); } }
		private CancellationTokenSource ReadLogsTaskHolder_TokenSource;
		public object SelectedFile
		{
			get; set
			{
				field = value;
				try
				{
					if (value is not null)
					{
						//string path = (field as TransactionSRDFile).Path;
						var model = new TransactionSRD_Model();
						if (value is TransactionSRDFileElement && (value as TransactionSRDFileElement).IsFolder)
						{
							var files = new ObservableCollection<TransactionSRDFileElement>
								(
									model.GetTransactionSRDFiles((value as TransactionSRDFileElement).Path)
								);
							FilesByDate = files;
						}
						else
						{
							IsResultsReady = false;

							if (ReadLogsTaskHolder_TokenSource is not null) ReadLogsTaskHolder_TokenSource.Cancel();
							var cts = new CancellationTokenSource();
							CancellationToken token = cts.Token;
							ReadLogsTaskHolder_TokenSource = cts;

							Task.Run(async () =>
							{
								var logs = model.GetTransactionSRDLogs(field);
								logs.Reverse();
								token.ThrowIfCancellationRequested();
								Transactions = new ObservableCollection<TransactionLogSDRElement>(logs);
								IsResultsReady = true;

							}, token);
						}

						//OnPropertyChanged();
					}
				}
				catch (Exception ex) { MessageBox.Show(ex.Message); }
			}
		}
		public object SelectedTransaction
		{
			get; set
			{
				field = value;
				try
				{
					//var model = new TransactionSRD_Model();
					if (field is TransactionLogSDRElement)
					{
						var element = field as TransactionLogSDRElement;
						DetailsBorderContentHandler(element);
						OnPropertyChanged();
					}
				}
				catch (Exception ex) { MessageBox.Show(ex.Source); }
			}
		}

		public double DetailsRowHeight { get => DetailsRowHeightPxl.Value; set { DetailsRowHeightPxl = new GridLength(value); } }
		public GridLength DetailsRowHeightPxl { get; private set { field = value; OnPropertyChanged(); } }

		private void DetailsBorderContentHandler(TransactionLogSDRElement selectedElement)
		{
			IsDetailBorderVisible = true;
			DetailsRowHeight = 220;
			var control = new TransactionDetails(this);

			DetailsBorderContent = control;

			control.label.Content = selectedElement.TransactionName;
			control.addedIds_TBox.Text = selectedElement.AddedIds;
			control.modifiedIds_TBox.Text = selectedElement.ModifiedIds;
			control.deletedIds_TBox.Text = selectedElement.DeletedIds;
			control.modelPath_TBox.Text = selectedElement.ModelPath;
		}

		private void DetailsBorderContentHandler_Close()
		{
			IsDetailBorderVisible = false;
			DetailsRowHeight = 0;
			DetailsBorderContent = null;
		}


#nullable enable
		public object? DetailsBorderContent
		{
			get; set
			{
				field = value;
				OnPropertyChanged();
			}
		}
		public bool IsDetailBorderVisible { get; set { field = value; OnPropertyChanged(); } }
#nullable disable


		public RelayCommand CloseDetailsCommand
		{
			get
			{
				return
				  (field = new RelayCommand(obj =>
				  {
					  this.DetailsBorderContentHandler_Close();
				  }));
			}
		}

		public RelayCommand OpenFolderExplorer
		{
			get
			{
				return
				  (field = new RelayCommand(obj =>
				  {
					  var model = new TransactionSRD_Model();
					  var folders = model.GetTransactionSRDFolders();
					  FilesByDate = new ObservableCollection<TransactionSRDFileElement>(folders);

					  //var a = model.GetLastTransactionFilesByDays(DateTime.Now.AddMonths(-1));
					  //model.GetElementHistory(a, "9178013", "ЯП-619-20_Шпалерная_Р_КЖ_R23");
					  //var b = 1;
				  }));
			}
		}

	}
}
