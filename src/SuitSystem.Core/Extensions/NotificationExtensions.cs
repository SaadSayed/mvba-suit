using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Extensions
{
    public static class NotificationExtensions
	{
		[NotNull]
		public static Alert BuildAlert<T>(this Notification notification, Operation operation)
		{
			var message = notification.IsValid ? Alert.Success(operation.GetMessage(typeof(T)))
			              	: Alert.Failure(notification.ToString());
			return message;
		}

		[NotNull]
		public static Alert ToAlert(this Notification notification, string optionalSuccessMessageText = "")
		{
			Alert message;
			if (notification.IsValid)
			{
				message = Alert.Success(optionalSuccessMessageText);
			}
			else
			{
				var result = notification.ToString();
				result = ReplaceTechiePhrases(result).SplitCamelCase();
                message = notification.HasErrors ? Alert.Failure(result) : Alert.Warning(result);
			}
			return message;
		}

        public static string ReplaceTechiePhrases(string result)
        {
            return result.Replace("cannot be null", "is required")
                .Replace("cannot be empty", "is required");
        }

        [NotNull]
		public static Alert ToAlert<T>(this Notification<T> notification, string optionalSuccessMessageText = "")
		{
			var message = notification.IsValid ? Alert.Success(optionalSuccessMessageText)
			              	: Alert.Failure(notification.ErrorsAndWarnings);
			return message;
		}
	}
}