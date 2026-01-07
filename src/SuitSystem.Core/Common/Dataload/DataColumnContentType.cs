using System;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataColumnContentType : NamedConstant<DataColumnContentType>
	{
        public static readonly DataColumnContentType Int = new DataColumnContentType("int", x => x.Length > 0 && x.All(char.IsDigit));
        public static readonly DataColumnContentType Zeroes = new DataColumnContentType("zeroes", x => x.Length > 0 && AllZeroes(x, 0, x.Length));
        public static readonly DataColumnContentType OptionalInt = new DataColumnContentType("optional-int", x => x.Length == 0 || x.All(char.IsDigit), true);
        public static readonly DataColumnContentType YearOrZeroesWith15LeadingZeroes = new DataColumnContentType("year-with-15-leading-zeroes", x => x.Length == 19 && AllZeroes(x, 0, 15) && (IsValidYYYY(x, 15) || AllZeroes(x, 15, 4)));
        public static readonly DataColumnContentType YearOrZeroesWith7LeadingZeroes = new DataColumnContentType("year-with-7-leading-zeroes", x => x.Length == 11 && AllZeroes(x, 0, 7) && (IsValidYYYY(x, 7) || AllZeroes(x, 7, 4)));
        public static readonly DataColumnContentType Year = new DataColumnContentType("year", x => x.Length == 4 && IsValidYYYY(x));
        public static readonly DataColumnContentType YearMonth = new DataColumnContentType("year-month", x => x.Length == 6 && IsValidYYYY(x) && IsValid_M_or_MM(x, 4));
        public static readonly DataColumnContentType OptionalYearMonth = new DataColumnContentType("optional-year-month", x => x.Length == 0 || YearMonth.IsValid(x), true);
        public static readonly DataColumnContentType OptionalYearMonthOrZero = new DataColumnContentType("optional-year-month-or-zero", x => x.Length == 1 && x == "0" || OptionalYearMonth.IsValid(x), true);
        public static readonly DataColumnContentType YearOrZeroes = new DataColumnContentType("year-or-zeroes", x => Zeroes.IsValid(x) || Year.IsValid(x));
        public static readonly DataColumnContentType OptionalYear = new DataColumnContentType("optional-year", x => x.Length == 0 || Year.IsValid(x), true);
        public static readonly DataColumnContentType String = new DataColumnContentType("string", x => true, true);
        public static readonly DataColumnContentType Char = new DataColumnContentType("char", x => x.Length == 1);
        public static readonly DataColumnContentType Date_YYYYMMDD = new DataColumnContentType("date", x => x.Length == 8 && IsValidYYYY(x) && IsValid_M_or_MM(x, 4) && IsValid_D_or_DD(x, 6));
        public static readonly DataColumnContentType Date_YYYYMMDD_OrZeroes = new DataColumnContentType("date-or-zeroes", x => Zeroes.IsValid(x) || Date_YYYYMMDD.IsValid(x));
        public static readonly DataColumnContentType Date_YYYYMMDD_OrZeroes_Or99991231 = new DataColumnContentType("date-or-zeroes-or-99991231", x => x == "99991231" || Date_YYYYMMDD_OrZeroes.IsValid(x));
        public static readonly DataColumnContentType Date_MMDDYY_OrZeroes = new DataColumnContentType("date-mmddyy-or-zeroes", x => Zeroes.IsValid(x) || x.Length == 6 && IsValid_M_or_MM(x, 0) && IsValid_D_or_DD(x, 2) && IsValidYY(x, 4));
        public static readonly DataColumnContentType Date_YYMMDD_OrZeroes = new DataColumnContentType("date-yymmdd-or-zeroes", x => Zeroes.IsValid(x) || x.Length == 6 && IsValidYY(x, 0) && IsValid_M_or_MM(x, 2) && IsValid_D_or_DD(x, 4));
        public static readonly DataColumnContentType FormattedDateTime = new DataColumnContentType("formatted-datetime", x => x.Length == 19 && x[10] == ' ' && IsValidSlashDate(x.Substring(0, 10)));
        public static readonly DataColumnContentType OptionalDate_MMDDYYYY = new DataColumnContentType("optional-date", x => x.Length == 0 || x.Length == 8 && IsValid_M_or_MM(x, 0) && IsValid_D_or_DD(x, 2) && IsValidYYYY(x, 4), true);
        public static readonly DataColumnContentType OptionalDate_YYYYMMDD = new DataColumnContentType("optional-date-yyyymmdd", x => x.Length == 0 || x.Length == 8 && IsValidYYYY(x, 0)&& IsValid_M_or_MM(x, 4) && IsValid_D_or_DD(x, 6), true);
        public static readonly DataColumnContentType SlashDelimitedDate = new DataColumnContentType("slash-delimited-date", IsValidSlashDate);
        public static readonly DataColumnContentType SlashDelimitedDateOr_01019999 = new DataColumnContentType("slash-delimited-date-or-01/01/9999", x => x == "01/01/9999" || IsValidSlashDate(x));
        public static readonly DataColumnContentType OptionalSlashDelimitedDate = new DataColumnContentType("optional-slash-delimited-date", x => x.Length == 0 || IsValidSlashDate(x), true);
        public static readonly DataColumnContentType Decimal = new DataColumnContentType("decimal", x => x.All(char.IsDigit));
        public static readonly DataColumnContentType DecimalWithLeadingSign = new DataColumnContentType("decimal-with-leading-sign", x => (x[0] == '+' || x[0] == '-') && x.Skip(1).All(char.IsDigit));
        public static readonly DataColumnContentType OptionallyNegativeDecimalWithoutDot = new DataColumnContentType("optionally-negative-decimal", x =>
        {
            // could be: 0000-1234
            if (x.Length == 0)
            {
                return false;
            }
            var trimmed = x.TrimStart('0');
            if (trimmed.Length == 0)
            {
                return true; // all zeroes
            }

            var hasDash = trimmed[0] == '-';
            if (hasDash && trimmed.Length == 1)
            {
                return false; // only -
            }
            var all = trimmed.Skip(hasDash ? 1 : 0).All(char.IsDigit);
            return all;
        }, true);
        public static readonly DataColumnContentType OptionalDecimal = new DataColumnContentType("optional-decimal", x => x.Length == 0 || x.All(char.IsDigit), true);
        public static readonly DataColumnContentType DecimalWithDot = new DataColumnContentType("decimal-with-dot", x => IsValidPositiveDecimalWithDot(x, 0));

        // Refactored to determine the start index and pass it to IsValidNumericBody, 
        // eliminating the need for Substring.
        public static readonly DataColumnContentType OptionallyNegativeDecimalWithDot = new DataColumnContentType(
            "optionally-negative-decimal-with-dot",
            x =>
            {
                if (string.IsNullOrEmpty(x)) return false;

                var startIndex = 0;
                if (x[0] == '-')
                {
                    startIndex = 1;
                }

                // Pass the string and the calculated offset (0 or 1)
                return IsValidPositiveDecimalWithDot(x, startIndex);
            }
        );
        public static readonly DataColumnContentType YN = new DataColumnContentType("y-n", x => x == "Y" || x == "N");
        public static readonly DataColumnContentType OptionalYN = new DataColumnContentType("optional-y-n", x => x.Length == 0 || x == "Y" || x == "N", true);
        public static readonly DataColumnContentType TF = new DataColumnContentType("t-f", x => x == "T" || x == "F");
        public static readonly DataColumnContentType TrueFalse = new DataColumnContentType("true-false", x => x == "True" || x == "False");

        private DataColumnContentType(string key, Func<string, bool> isValid, bool canBeBlank=false)
		{
			IsValid = isValid;
			CanBeBlank = canBeBlank;
			Add(key, this);
		}
		public Func<string, bool> IsValid { get; }
		public bool CanBeBlank { get; }

        /// <summary>
        /// Ensures the specified part (offset + length) falls entirely within the input string boundaries.
        /// </summary>
        private static bool CheckLengthAndBoundaries(string x, int offset, int length)
        {
            if (string.IsNullOrEmpty(x) || length < 1 || length > 2) return false;
            // Ensure the part starts at or after the start of the string, and ends within the string boundary.
            if (offset < 0 || offset >= x.Length || offset + length > x.Length) return false;
            return true;
        }

        private static bool AllZeroes(string x, int start, int length)
        {
            if (x is null || start + length > x.Length)
            {
                return false;
            }

            for (var i = start; i < start + length; i++)
            {
                if (x[i] != '0')
                {
                    return false;
                }
            }

            return true;
        }
        
        /// <summary>
        /// Validates a month part within a larger string using offset and length.
        /// Uses character validation to avoid string parsing and allocation overhead.
        /// </summary>
        /// <param name="x">The full input string containing the date.</param>
        /// <param name="offset">The starting index of the month part.</param>
        /// <param name="length">The required length (1 or 2). Defaults to 2 for strict validation (MM).</param>
        /// <returns>True if the month part is valid (1-12).</returns>
        private static bool IsValid_M_or_MM(string x, int offset, int length = 2)
        {
            if (!CheckLengthAndBoundaries(x, offset, length)) return false;

            // Calculate value manually (non-allocating)
            var m = 0;
            for (var i = 0; i < length; i++)
            {
                var c = x[offset + i];
                if (!char.IsDigit(c))
                {
                    return false;
                }
                m = m * 10 + (c - '0');
            }

            // Check range
            return m >= 1 && m <= 12;
        }

        /// <summary>
        /// Validates a day part within a larger string using offset and length.
        /// Uses character validation to avoid string parsing and allocation overhead.
        /// </summary>
        /// <param name="x">The full input string containing the date.</param>
        /// <param name="offset">The starting index of the day part.</param>
        /// <param name="length">The required length (1 or 2). Defaults to 2 for strict validation (DD).</param>
        /// <returns>True if the day part is valid (1-31).</returns>
        private static bool IsValid_D_or_DD(string x, int offset, int length = 2)
        {
            if (!CheckLengthAndBoundaries(x, offset, length)) return false;

            // Calculate value manually (non-allocating)
            var d = 0;
            for (var i = 0; i < length; i++)
            {
                var c = x[offset + i];
                if (!char.IsDigit(c))
                {
                    return false;
                }
                d = d * 10 + (c - '0');
            }

            // Check range
            return d >= 1 && d <= 31;
        }

        /// <summary>
        /// Validates two characters as a Year (YY) starting at the given index.
        /// Only checks for two digits, as per the original requirement (no range validation).
        /// </summary>
        private static bool IsValidYY(string x, int offset)
        {
            // Must have at least two characters available from the offset
            if (x.Length < offset + 2) return false;
            
            return char.IsDigit(x[offset]) && char.IsDigit(x[offset + 1]);
        }

        /// <summary>
        /// Validates if the two characters starting at 'offset' represent a century prefix '19' or '20'.
        /// </summary>
        private static bool IsValidCenturyPrefix(string x, int offset=0)
        {
            // Must have at least two characters available from the offset
            if (x.Length < offset + 2) return false;

            return (x[offset] == '1' && x[offset + 1] == '9') || (x[offset] == '2' && x[offset + 1] == '0');
        }

        private static bool IsValidYYYY(string x, int offset=0)
        {
            // The combination of the two checks confirms the year is 4 digits, numeric, and in the 1900-2099 range.

            return IsValidCenturyPrefix(x, offset) && IsValidYY(x, offset + 2);
        }

        /// <summary>
        /// Validates a slash-delimited date string (M/D/YYYY, MM/D/YYYY, M/DD/YYYY, or MM/DD/YYYY).
        /// Uses manual index and character validation to avoid string allocations.
        /// </summary>
        /// <param name="date">The date string (e.g., "7/5/2025" or "07/05/2025").</param>
        /// <returns>True if the date string is a valid slash-delimited date.</returns>
        private static bool IsValidSlashDate(string date)
        {
            if (string.IsNullOrWhiteSpace(date)) return false;

            var length = date.Length;

            // Fix 1: Minimum length check: 1/1/1000 is 8 chars. Maximum is 12/31/9999 (10 chars).
            if (length < 8 || length > 10) return false;

            var firstSlash = -1;
            var secondSlash = -1;

            // 1. Find the two slashes and their positions.
            for (var i = 0; i < length; i++)
            {
                if (date[i] == '/')
                {
                    if (firstSlash == -1)
                    {
                        firstSlash = i;
                    }
                    else if (secondSlash == -1)
                    {
                        secondSlash = i;
                    }
                    else // Found a third slash, invalid format
                    {
                        return false;
                    }
                }
            }

            // Ensure exactly two slashes were found
            if (firstSlash == -1 || secondSlash == -1) return false;

            // Calculate part lengths
            var monthLength = firstSlash;
            var dayLength = secondSlash - firstSlash - 1;
            var yearLength = length - secondSlash - 1;

            // Ensure parts have valid lengths (M/MM, D/DD, YYYY)
            if (monthLength == 0 || monthLength > 2 || dayLength == 0 || dayLength > 2 || yearLength != 4)
            {
                return false;
            }

            // --- 2. Validate Month (M or MM) ---
            if (!IsValid_M_or_MM(date, 0, monthLength))
            {
                return false;
            }

            // --- 3. Validate Day (D or DD) ---
            if (!IsValid_D_or_DD(date, firstSlash + 1, dayLength))
            {
                return false;
            }

            // --- 4. Validate Year (YYYY) ---
            var yearStart = secondSlash + 1;

            return IsValidYYYY(date, yearStart);
        }

        /// <summary>
        /// Validates the core numeric body (digits and at most one dot) by iterating 
        /// over the string starting from a specified index. This avoids creating substrings.
        /// </summary>
        /// <param name="x">The full input string.</param>
        /// <param name="startIndex">The index to begin character validation.</param>
        /// <returns>True if the body is a valid decimal format (no more than one dot, contains at least one digit).</returns>
        private static bool IsValidPositiveDecimalWithDot(string x, int startIndex)
        {
            // If the remaining body is empty (e.g., input was just "-" and startIndex is 1), it's invalid.
            if (x.Length <= startIndex)
            {
                return false;
            }

            var dotCount = 0;
            var digitFound = false;

            // Iterate from the start index up to the end of the string.
            for (var i = startIndex; i < x.Length; i++)
            {
                var c = x[i];

                if (char.IsDigit(c))
                {
                    digitFound = true;
                }
                else if (c == '.')
                {
                    dotCount++;
                    if (dotCount > 1)
                    {
                        return false; // Fail fast: more than one dot
                    }
                }
                else
                {
                    // Fail fast: invalid character found (e.g., a letter or whitespace)
                    return false;
                }
            }

            // Final check: the body must contain at least one digit (to reject strings like "." or "-.")
            return digitFound;
        }
    }
}