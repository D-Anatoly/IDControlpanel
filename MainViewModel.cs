using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

using CommunityToolkit.Mvvm.ComponentModel;

using IDCP.ElementHistory;
using IDCP.TransactionManagerSRD;

using static IDCP.Asyncs;

namespace IDCP
{
	public partial class MainViewModel : ObservableObject, INotifyPropertyChanged
	{
		public ObservableCollection<EventsFilter> EventsFilterRouted { get; set { field = value; OnPropertyChanged(); } } = EventsFilter.EventsSettings;
		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public ObservableCollection<LogElement> LogBoxCollection
		{
			get
			{
				if (SelectedUser is null) return field;

				return new ObservableCollection<LogElement>(field.Where(_ => (_.TextToShow.ToString()).Contains(SelectedUser)));
			}
			set
			{
				field = value;
				OnPropertyChanged();
			}
		} = new ObservableCollection<LogElement>();

		public ObservableCollection<string> Users
		{
			get =>
				new ObservableCollection<string>(File.ReadAllLines(Properties.Resources.Main_Usernames).ToList().OrderBy(_ => _));
		}
		public string SelectedUser
		{
			get; set
			{
				field = value;
				OnPropertyChanged();

				string? username = value;
				bool isValid = username is null ? false : true;
				SharedPublisher.UserSelectedInvoke(username, isValid);
			}
		}

		//public void SortLogBoxBySelectedUser(string username)
		//{
		//	var _new = LogBoxCollection.Where(_ => _.Content.ToString().Contains(username));
		//	LogBoxCollection = new ObservableCollection<ListBoxItem>(_new);
		//}


		/////////////////////////////////////////////////////////////////////////////////////////////
		public RelayCommand OpenOldTransactionCommand
		{
			get
			{
				return (field = new RelayCommand(obj =>
				{
					isTransactionManagerOpened = !isTransactionManagerOpened ?? true;
				}));
			}
		}


		public RelayCommand OpenSRDCommand
		{
			get
			{
				return (field = new RelayCommand(obj =>
				{
					isTransactionSRDOpened = !isTransactionSRDOpened ?? true;
				}));
			}
		}
		public RelayCommand UsersResetSelection
		{
			get
			{
				return (field = new RelayCommand(obj =>
				{
					SelectedUser = null;
				}));
			}
		}

		public RelayCommand ReverseFiltersCommand
		{
			get
			{
				return (field = new RelayCommand(obj =>
				{
					EventsFilter.ReverseSelection();
					OnPropertyChanged(nameof(EventsFilterRouted));
					LogBoxCollection = LogBoxCollection;

					//var _a = EventsFilterRouted;
					//EventsFilterRouted = new ObservableCollection<EventsFilter>(EventsFilterRouted);
				}));
			}
		}
		public RelayCommand OpenElementHistoryCommand
		{
			get
			{
				return (field = new RelayCommand(obj =>
				{
					var a = new ElementHistory_View();
					a.Show();

				}));
			}
		}

		bool _isTransactionManagerOpened { get; set; } = false;
		public UserControl? TLManager_Holder { get; set { field = value; OnPropertyChanged(); } }
		public Visibility TransactionLogBorderVisibility { get; set { field = value; OnPropertyChanged(); } } = Visibility.Visible;
		public UserControl TransactionLogBorderChild { get; set { field = value; OnPropertyChanged(); } } = null;


		public bool? isTransactionManagerOpened
		{
			get => _isTransactionManagerOpened; set
			{
				if (_isTransactionManagerOpened)
				{
					TransactionLogBorderVisibility = Visibility.Visible;
					TransactionLogBorderChild = null;
					_isTransactionManagerOpened = false;
					TLManager_Holder = default;
				}
				else
				{
					//Animation_HideUserControl();
					TransactionsLogManager tlm = new();
					TransactionLogBorderVisibility = Visibility.Visible;
					TransactionLogBorderChild = tlm;
					_isTransactionManagerOpened = true;

					TLManager_Holder = tlm;
				}
			}
		}

		public bool? isTransactionSRDOpened
		{
			get; set
			{
				field = value;
				if (_isTransactionManagerOpened)
				{
					TransactionLogBorderVisibility = Visibility.Hidden;
					TransactionLogBorderChild = null;
					_isTransactionManagerOpened = false;
					TLManager_Holder = default;
				}
				else
				{
					//Animation_HideUserControl();
					TransactionSRD_View tlm = new();
					TransactionLogBorderVisibility = Visibility.Visible;
					TransactionLogBorderChild = tlm;
					_isTransactionManagerOpened = true;

					TLManager_Holder = tlm;
				}
			}
		}
	}


}
