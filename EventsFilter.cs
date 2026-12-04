using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace IDCP
{
	public class EventsFilter : INotifyPropertyChanged
	{
		public string Title { get; private set; }
		public FiltersEnum Name { get; private set; }
		public bool _isShown { get; set; } = true;
		public bool IsShown
		{
			get => _isShown;
			set
			{
				if (_isShown == value)
					return;

				_isShown = value;
				OnPropertyChanged();
			}
		}

		public static ObservableCollection<EventsFilter> EventsSettings = new ObservableCollection<EventsFilter>()
		{
			new EventsFilter(){ Title="Авторизации", Name=FiltersEnum.Auth },
			new EventsFilter(){ Title="Открытие модели", Name=FiltersEnum.ModelOpened },
			new EventsFilter(){ Title="Закрытие модели", Name=FiltersEnum.ModelClosed },
			new EventsFilter(){ Title="Использование команд", Name=FiltersEnum.CommandUsed},
			new EventsFilter(){ Title="Черный список", Name=FiltersEnum.BlacklistMessage }
		};

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(
				this,
				new PropertyChangedEventArgs(propertyName));
		}

		public enum FiltersEnum
		{
			Auth,
			ModelOpened,
			ModelClosed,
			CommandUsed,
			BlacklistMessage
		}
		public static void ReverseSelection()
		{
			foreach (var filter in EventsSettings)
			{
				filter.IsShown = !filter.IsShown;
			}
		}

		public static bool CheckString(string str)
		{
			if (EventsSettings.Where(_ => _.Name == FiltersEnum.Auth).First().IsShown == false && str.Contains("авторизовался"))
				return false;

			if (EventsSettings.Where(_ => _.Name == FiltersEnum.ModelOpened).First().IsShown == false && str.Contains("открывает"))
				return false;

			if (EventsSettings.Where(_ => _.Name == FiltersEnum.ModelClosed).First().IsShown == false && str.Contains("закрывает"))
				return false;

			if (EventsSettings.Where(_ => _.Name == FiltersEnum.CommandUsed).First().IsShown == false && str.Contains("использовал"))
				return false;

			if (EventsSettings.Where(_ => _.Name == FiltersEnum.BlacklistMessage).First().IsShown == false && str.Contains("заблокирован"))
				return false;

			return true;
		}
	}

}
