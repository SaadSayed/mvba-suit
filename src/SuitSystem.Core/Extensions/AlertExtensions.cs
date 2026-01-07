using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Extensions
{
    public static class AlertExtensions
    {
        [NotNull]
        public static Alert BuildAlert<T>(this Alert alert, Operation operation)
        {
            var message = alert.IsSuccess() 
                ? Alert.Success(operation.GetMessage(typeof(T)))
                : alert;
            return message;
        }

        [NotNull]
        public static Alert ToAlert(this Alert alert, string optionalSuccessMessageText = "")
        {
            Alert message;
            if (alert.IsSuccess())
            {
                message = Alert.Success(optionalSuccessMessageText);
            }
            else
            {
                var result = alert.Text;
                result = ReplaceTechiePhrases(result).SplitCamelCase();
                message = Alert.Failure(result);
            }
            return message;
        }

        [NotNull]
        public static Notification ToNotification(this Alert alert)
        {
            if (alert.IsSuccess())
            {
                return Notification.InfoFor(alert.Text);
            }

            if (alert.IsWarning())
            {
                return Notification.WarningFor(alert.Text);
            }

            return Notification.ErrorFor(alert.Text);
        }

        public static string ReplaceTechiePhrases(string result)
        {
            return result.Replace("cannot be null", "is required")
                .Replace("cannot be empty", "is required");
        }
    }
}