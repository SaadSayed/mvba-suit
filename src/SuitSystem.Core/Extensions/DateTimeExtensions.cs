using System;
using System.Globalization;

using JetBrains.Annotations;

namespace SuitSystem.Core.Extensions
{
	public static class DateTimeExtensions
	{
		public static string DisplayAs_19760923_UNDERSCORE_211532(this DateTime dateTime)
		{
			return dateTime.ToString("yyyyMMdd_HHmmss");
        }

        public static DateTime? TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(this DateTime? dateTime)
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

		public static int GetCurrentTaxYear(this DateTime currentDate)
		{
			return currentDate.Year - (currentDate.Month >= 2 ? 1 : 2);
		}

		public static DateTime GetDelinquencyDate(int taxYear, DateTime? delinquencyDate = null)
		{
			return delinquencyDate ?? new DateTime(taxYear + 1, 2, 1, 0, 0, 0, DateTimeKind.Local);
		}

        [CanBeNull]
        public static DateTime? TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC([CanBeNull] this DateTime? dateTime)
		{
			if (dateTime is null)
			{
				return null;
			}
			if (dateTime.Value.Kind == DateTimeKind.Unspecified)
			{
				var dt = dateTime.Value;
				return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
			}
			return dateTime.Value.Kind == DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeFromUtc(dateTime.Value, TimeZoneInfo.Local) 
				: dateTime;
		}

		public static DateTime ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC(this DateTime dateTime)
        {
            if (dateTime.Kind == DateTimeKind.Unspecified)
            {
                return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
            }
            if (dateTime.Kind == DateTimeKind.Utc)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(dateTime, TimeZoneInfo.Local);
            }

            return dateTime;
        }

		public static DateTime ConvertToLocalDateTimeIfTimeZoneIsUTC(this DateTime dateTime)
		{
			return dateTime.Kind == DateTimeKind.Utc
				? ConvertUTCToLocalDateTime(dateTime)
				: dateTime;
		}

		public static DateTime? TryConvertToLocalDateTimeIfTimeZoneIsUTC(this DateTime? dateTime)
		{
			return dateTime?.Kind == DateTimeKind.Utc
				? ConvertUTCToLocalDateTime(dateTime.Value)
				: dateTime;
		}

		public static DateTime ConvertUTCToLocalDateTime(this DateTime dateTime)
		{
			return dateTime.Kind == DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeFromUtc(dateTime, TimeZoneInfo.Local)
				: dateTime;
		}

		public static DateTime? TryConvertUTCToLocalDateTime(this DateTime? dateTime)
		{
			return dateTime?.Kind == DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeFromUtc(dateTime.Value, TimeZoneInfo.Local)
				: dateTime;
		}

		public static DateTime ConvertLocalToUTCDateTime(this DateTime dateTime)
		{
			return dateTime.Kind != DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeToUtc(dateTime, TimeZoneInfo.Local)
				: dateTime;
		}

		public static DateTime? TryConvertLocalToUTCDateTime(this DateTime? dateTime)
		{
			return !(dateTime is null) && dateTime.Value.Kind != DateTimeKind.Utc
				? TimeZoneInfo.ConvertTimeToUtc(dateTime.Value, TimeZoneInfo.Local)
				: dateTime;
		}
		
	
		public static string ToIso8601String(this DateTime? dateTime)
		{
            if (dateTime is null)
            {
                return "";
            }

            return dateTime.Value.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToIso8601String();
		}

		public static string ToIso8601String(this DateTime dateTime)
        {
            var dt = dateTime.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            if (dateTime.Hour == 0 && dateTime.Minute == 0 && dateTime.Second == 0)
            {
                dt = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0, DateTimeKind.Local);
            }

            var iso8601String = dt.ToString("s", CultureInfo.InvariantCulture) + dt.ToString("zzz");
            return iso8601String;
        }
	}
}