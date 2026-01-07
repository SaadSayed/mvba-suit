using System;

using JetBrains.Annotations;

using SuitSystem.Core.Extensions;

// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Common.Xpertdoc.Extensions
{
	public static class DateExtensions
	{
		public static readonly string DefaultDateEmptyString = "";

		/// <summary>
		///     09/1976
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		[NotNull]
		public static string DisplayAs_09_1976(this DateTime? date)
		{
			return !(date is null) ? date.Value.DisplayAs_09_1976() : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_09_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("MM/yyyy");
		}

        /// <summary>
        ///     23rd day of September, 1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_23rd_day_of_September_1976(this DateTime? date)
		{
			return !(date is null) ? DisplayAs_23rd_day_of_September_1976(date.Value) : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_23rd_day_of_September_1976(this DateTime date)
        {
            var localDate = date.ConvertToLocalDateTimeIfTimeZoneIsUTC();
            return $"{localDate.GetDay().ToOrdinal()} day of {localDate.GetMonth()}, {localDate.GetYear()}";
        }

        /// <summary>
        ///     9/23/1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_9_23_1976(this DateTime? date)
		{
			return !(date is null) ? DisplayAs_9_23_1976(date.Value) : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_9_23_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToShortDateString();
		}

        /// <summary>
        ///     09/23/1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_09_23_1976(this DateTime? date)
		{
			return !(date is null) ? DisplayAs_09_23_1976(date.Value) : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_09_23_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("MM/dd/yyyy");
		}

        /// <summary>
        ///     Monday, September 23, 1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_Monday_September_23_1976(this DateTime? date)
		{
			return !(date is null) ? DisplayAs_Monday_September_23_1976(date.Value) : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_Monday_September_23_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("dddd, MMMM d, yyyy");
		}

        /// <summary>
        ///         September, 1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_September_1976(this DateTime? date)
		{
			return !(date is null) ? date.Value.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_09_1976() : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_September_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("MMMM, yyyy");
		}

        /// <summary>
        ///     September 23, 1976
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [NotNull]
        public static string DisplayAs_September_23_1976(this DateTime? date)
		{
			return !(date is null) ? DisplayAs_September_23_1976(date.Value) : DefaultDateEmptyString;
		}

        [NotNull]
        public static string DisplayAs_September_23_1976(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("MMMM d, yyyy");
		}

        [NotNull]
        public static string GetDay(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().Day.ToString();
		}

        [NotNull]
        public static string GetDay(this DateTime? date)
		{
			return date is null ? "" : GetDay(date.Value);
		}

        [NotNull]
        public static string GetMonth(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("MMMM");
		}

        [NotNull]
        public static string GetMonth(this DateTime? date)
		{
			return date is null ? "" : GetMonth(date.Value);
		}

        [NotNull]
        public static string GetMonthNumber(this DateTime? date)
		{
			return date is null ? "" : date.Value.ConvertToLocalDateTimeIfTimeZoneIsUTC().Month.ToString();
		}

        [NotNull]
        public static string GetYear(this DateTime date)
		{
			return date.ConvertToLocalDateTimeIfTimeZoneIsUTC().Year.ToString();
		}

        [NotNull]
        public static string GetYear(this DateTime? date)
		{
			return date is null ? "" : GetYear(date.Value);
		}

        public static int GetTotalMonthsBetween(this DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date must be before or equal to the end date.");
            }

            var months = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            // Adjust for cases where the end date is in the next year but before the next month
            if (endDate.Day < startDate.Day)
            {
                months--;
            }

            return months;
        }
    }
}