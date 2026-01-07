using JetBrains.Annotations;

using MvbaCore;

// ReSharper disable CheckNamespace

namespace System
// ReSharper restore CheckNamespace
{
	public static class TimeExtensions
	{
        [NotNull]
		public static string GetDisplayTime([CanBeNull] this int? time)
		{
			if (time is null)
			{
				return "";
			}
			var minutes = time % 60;
			var hours = time / 60;
			if (hours < 12)
			{
				return $"{hours:00}:{minutes:00} AM";
			}
			if (hours > 12)
			{
				hours -= 12;
			}
			return $"{hours:0}:{minutes:00} PM";
		}

        [NotNull]
		public static Tuple<int?, Notification> GetTime([CanBeNull] this string formattedTime)
		{
			if (string.IsNullOrEmpty(formattedTime))
			{
				return new Tuple<int?, Notification>(null, Notification.Empty);
			}
			formattedTime = formattedTime.Trim().ToLower();
			var isAM = false;
			var isPM = false;
			if (formattedTime.Contains("a") && formattedTime.Contains("m"))
			{
				var startIndex = formattedTime.IndexOf("a", StringComparison.OrdinalIgnoreCase);
				formattedTime = formattedTime.Remove(startIndex);
				isAM = true;
			}
			if (formattedTime.Contains("p") && formattedTime.Contains("m"))
			{
				var startIndex = formattedTime.IndexOf("p", StringComparison.OrdinalIgnoreCase);
				formattedTime = formattedTime.Remove(startIndex);
				isPM = true;
			}
			if (!formattedTime.Contains(":"))
			{
				if (formattedTime.Length <= 2)
				{
					formattedTime = $"0:{formattedTime}";
				}
				else switch (formattedTime.Length)
				{
					case 3:
						formattedTime = $"{formattedTime.Substring(0, 1)}:{formattedTime.Substring(1)}";
						break;
					case 4:
						formattedTime = $"{formattedTime.Substring(0, 2)}:{formattedTime.Substring(2)}";
						break;
					default:
						return new Tuple<int?, Notification>(null, Notification.ErrorFor("Not a valid time format!").ToNotification<int?>());
				}
			}

			var success = TimeSpan.TryParse(formattedTime, out var timespan);
			if (!success)
			{
				return new Tuple<int?, Notification>(null, Notification.ErrorFor("Not a valid time format!").ToNotification<int?>());
			}
			var totalMinutes = (int?)timespan.TotalMinutes;
			if (totalMinutes < 720 && isPM || !(isPM || isAM) && totalMinutes <= 300)
			{
				totalMinutes += 720;
			}
			return new Tuple<int?, Notification>(totalMinutes, Notification.Empty);
		}
	}
}