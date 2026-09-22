using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;

namespace IDCP
{
	public partial class MainViewModel : ObservableObject
	{
		public ObservableCollection<EventsFilter> EventsFilterRouted { get; set; } = EventsFilter.EventsSettings;
	}
}
