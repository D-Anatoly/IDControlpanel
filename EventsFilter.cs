using System.Collections.ObjectModel;
using System.Linq;

namespace IDCP
{
	public class EventsFilter
	{
		public string Title { get; private set; }
		public FiltersEnum Name { get; private set; }
		public bool IsShown { get; set; } = true;
		public static ObservableCollection<EventsFilter> EventsSettings = new ObservableCollection<EventsFilter>()
		{
			new EventsFilter(){ Title="Авторизации", Name=FiltersEnum.Auth },
			new EventsFilter(){ Title="Открытие модели", Name=FiltersEnum.ModelOpened },
			new EventsFilter(){ Title="Закрытие модели", Name=FiltersEnum.ModelClosed },
			new EventsFilter(){ Title="Использование команд", Name=FiltersEnum.CommandUsed},
			new EventsFilter(){ Title="Черный список", Name=FiltersEnum.BlacklistMessage }
		};

		public enum FiltersEnum
		{
			Auth,
			ModelOpened,
			ModelClosed,
			CommandUsed,
			BlacklistMessage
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
