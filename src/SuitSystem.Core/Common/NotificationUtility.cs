using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common
{
	public static class NotificationUtility
	{
		[NotNull]
		public static Notification GetErrorNotification(string message)
		{
			return Notification.ErrorFor(message);
		}

		[NotNull]
		public static Notification GetSuccessNotification(string message)
		{
			return Notification.InfoFor(message);
		}
	}
}