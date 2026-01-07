using System;

namespace SuitSystem.Core.Common.Extensions
{
	internal static class DateTimeExtensions
	{
		private static DateTime ConvertLocalToUTCDateTime(this DateTime dateTime)
		{
			return dateTime.Kind != DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeToUtc(dateTime, TimeZoneInfo.Local)
				: dateTime;
		}

		public static DateTime? ConvertToUTCDateTimeIfTimeZoneIsNotUTC(this DateTime? dateTime)
		{
			return !(dateTime is null) &&
			       (dateTime.Value.Kind == DateTimeKind.Unspecified || dateTime.Value.Kind == DateTimeKind.Local)
				? ConvertLocalToUTCDateTime(dateTime.Value)
				: dateTime;
		}

		public static DateTime ConvertToUTCDateTimeIfTimeZoneIsNotUTC(this DateTime dateTime)
		{
			return dateTime.Kind == DateTimeKind.Unspecified || dateTime.Kind == DateTimeKind.Local
				? ConvertLocalToUTCDateTime(dateTime)
				: dateTime;
		}
	}
}