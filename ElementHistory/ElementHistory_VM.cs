using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using IDCP.TransactionManagerSRD;

namespace IDCP.ElementHistory
{
	public class ElementHistory_VM : INotifyPropertyChanged
	{
		public string ID_Content { get; set { field = value; OnPropertyChanged(); } }
		public string ModelName_Content { get; set { field = value; OnPropertyChanged(); } }
		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			//
			//OnPropertyChanged(nameof(IsStartSearchReady));
		}
		public bool IsStartSearchReady
		{
			get;
			set { field = value; OnPropertyChanged(); }
		} = true;


		public List<TransactionLogSDRElement> ListViewSource { get => field.OrderByDescending(_ => _.DTime).ToList(); set { field = value; OnPropertyChanged(); } }
		public RelayCommand StartSearch
		{
			get => (new RelayCommand(obj =>
				  {
					  var a = Task.Run(() =>
					  {
						  IsStartSearchReady = false;
						  var model = new TransactionSRD_Model();

						  var a = (int)SearchIntervalSelectedItem.Value;
						  var trFiles = model.GetLastTransactionFilesByDays(DateTime.Now.AddMonths(-a));
						  ListViewSource = model.GetElementHistory(trFiles, ID_Content, ModelName_Content);
						  IsStartSearchReady = true;
					  });
				  }));

		}
		public class CmBoxElement()
		{
			public string Text { get; set; }
			public CmBoxElementEnum Value { get; set; }
		}
#nullable enable
		public CmBoxElement? SearchIntervalSelectedItem { get; set { field = value; OnPropertyChanged(); } }
		public List<CmBoxElement> SearchInterval { get; }
		= [ new CmBoxElement { Text = "Последние 3 дня", Value = CmBoxElementEnum.ThreeDays },
			new CmBoxElement { Text = "Последние 7 дней", Value = CmBoxElementEnum.AWeek },
			new CmBoxElement { Text = "За последний месяц", Value = CmBoxElementEnum.LastMonth },
			new CmBoxElement { Text = "За последние 3 месяца", Value = CmBoxElementEnum.LastThreeMonths },
			new CmBoxElement { Text = "За последний год", Value = CmBoxElementEnum.LastYear },
			new CmBoxElement { Text = "За все время", Value = CmBoxElementEnum.AllTime }];
		public enum CmBoxElementEnum
		{
			ThreeDays = 3,
			AWeek = 7,
			LastMonth = 31,
			LastThreeMonths = 92,
			LastYear = 366,
			AllTime = 8192
		}
	}


}
