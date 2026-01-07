using System;
using System.Globalization;

using JetBrains.Annotations;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Extensions
{
    public static class StringExtensions
    {
        private const string NullDropDownListValue = "-NONE-";

        [NotNull]
        public static string ToDropDownListValue([CanBeNull] this string value)
        {
            return value ?? NullDropDownListValue;
        }
        public static decimal GetDollarAmount([CanBeNull] this string value)
        {
            return value.TryGetDollarAmount()??0;
        }

        public static decimal GetDecimal([CanBeNull] this string value)
        {
            return decimal.TryParse(value, out var amount) ? amount : 0;
        }
        public static decimal? TryGetDecimal([CanBeNull] this string value)
        {
            return decimal.TryParse(value, out var amount) ? amount : (decimal?)null;
        }

        public static int? TryGetInt([CanBeNull] this string value)
        {
            return int.TryParse(value, out var amount) ? amount : (int?)null;
        }

        public static decimal? TryGetDollarAmount([CanBeNull] this string value)
        {
            return decimal.TryParse(value, NumberStyles.Currency, CultureInfo.CreateSpecificCulture("en-US"), out var amount) ? amount : (decimal?)null;
        }

        public static int GetYear([NotNull]this string yearString)
        {
            return int.Parse(yearString);
        }

        [NotNull]
        public static Tuple<int?, Alert> TryGetYearOrAlert([CanBeNull] this string taxYearStr, [NotNull] string fieldDescription = "tax year")
        {
            if (string.IsNullOrEmpty(taxYearStr))
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'" + taxYearStr + "' is not a valid " + fieldDescription + "."));
            }

            var taxYear = taxYearStr.TryGetYear();
            if (!taxYear.HasValue)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'" + taxYearStr + "' is not a valid " + fieldDescription + "."));
            }
            return taxYear.TryGetYearOrAlert(fieldDescription);
        }

        [NotNull]
        public static Tuple<int?, Alert> TryGetMonthOrAlert([CanBeNull] this string monthStr, [NotNull] string fieldDescription = "month")
        {
            if (string.IsNullOrEmpty(monthStr))
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'" + monthStr + "' is not a valid " + fieldDescription + "."));
            }

            var month = monthStr.TryGetMonth();
            if (!month.HasValue)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'" + monthStr + "' is not a valid " + fieldDescription + "."));
            }
            return month.TryGetMonthOrAlert(fieldDescription);
        }

        [CanBeNull]
        public static int? TryGetYear([CanBeNull] this string yearString)
        {
            if (int.TryParse(yearString, out var year))
            {
                return year;
            }

            return null;
        }

        [CanBeNull]
        public static int? TryGetMonth([CanBeNull] this string monthString)
        {
            if (int.TryParse(monthString, out var month))
            {
                return month;
            }

            return null;
        }

        public static int GetMonth([NotNull] this string monthString)
        {
            return int.Parse(monthString);
        }

        [CanBeNull]
        public static DateTime? TryGetDate([CanBeNull] this string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return null;
            }

            if (DateTime.TryParse(dateString, out var date))
            {
                if (date.Kind == DateTimeKind.Unspecified)
                {
                    date = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, DateTimeKind.Local);
                }
                return date;
            }

            return null;
        }

        [NotNull]
        public static Tuple<DateTime?, Alert> TryGetDateOrAlert([CanBeNull] this string dateString, [NotNull] string dateDescriptionForError)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return new Tuple<DateTime?, Alert>(null, Alert.Failure("'" + dateString + "' is not a valid " + dateDescriptionForError));
            }

            if (!DateTime.TryParse(dateString, out var date))
            {
                return new Tuple<DateTime?, Alert>(null, Alert.Failure("'" + dateString + "' is not a valid " + dateDescriptionForError));
            }

            if (date.Kind == DateTimeKind.Unspecified)
            {
                date = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, DateTimeKind.Local);
            }

            if (date.Year < Core.Constants.Years.MinDateYear)
            {
                return new Tuple<DateTime?, Alert>(null, Alert.Failure(dateDescriptionForError.ToTitleCase() + " cannot be earlier than " + Core.Constants.Years.MinDateYear));
            }

            if (date.Year > Core.Constants.Years.MaxDateYear)
            {
                return new Tuple<DateTime?, Alert>(null, Alert.Failure(dateDescriptionForError.ToTitleCase() + " cannot be later than " + Core.Constants.Years.MaxDateYear));
            }

            return new Tuple<DateTime?, Alert>(date, null);

        }

        public static DateTime GetDate([NotNull] this string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                throw new ArgumentException("argument to GetDate cannot be null or empty", nameof(dateString));
            }

            if (!DateTime.TryParse(dateString, out var date))
            {
                throw new ArgumentException("argument to GetDate must be a valid date", nameof(dateString));
            }

            if (date.Kind == DateTimeKind.Unspecified)
            {
                date = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, DateTimeKind.Local);
            }
            return date;

        }
    }
}