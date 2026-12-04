using System;

namespace IDCP
{
	public static class SharedPublisher
	{
		public static event EventHandler<UserSelectedEventArgs>? UserSelected;
#nullable enable
		public class UserSelectedEventArgs : EventArgs
		{
			public string? Username;
			public bool IsValid;
		}

		public static void UserSelectedInvoke(string username, bool isValid) => UserSelected?.Invoke(nameof(SharedPublisher), new UserSelectedEventArgs { Username = username, IsValid = isValid });


	}
}
