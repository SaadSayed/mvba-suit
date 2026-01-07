using System;
using System.Globalization;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataloadFileFieldValue
	{
		public string StringValue { get; }
		public int LineNumber { get; }
		// ReSharper disable once MemberCanBePrivate.Global
		public DataColumnContentType ContentType { get; }
		public int Length => StringValue.Length;

		public DataloadFileFieldValue(string stringValue, int lineNumber, DataColumnContentType contentType)
		{
			StringValue = stringValue;
			LineNumber = lineNumber;
			ContentType = contentType;
		}

		public override string ToString()
		{
			return StringValue;
		}

        [CanBeNull]
        public decimal? TryGetDecimalValue(int numDecimalPlaces)
        {
            if (string.IsNullOrEmpty(StringValue))
            {
                return null;
            }

            // Keep TrimStart('0') logic as it is required to handle non-standard input formats 
            // like "0000-12345" where the sign is not at the beginning, ensuring correct parsing.
            var trimmedValue = StringValue.TrimStart('0');

            // Handle the "all zero" case, e.g., StringValue="000", trimmedValue=""
            if (trimmedValue.Length == 0)
            {
                trimmedValue = StringValue;
            }

            if (!decimal.TryParse(trimmedValue, out var result))
            {
                return null;
            }

            // Check for decimal point based on ContentType or presence of a dot in the trimmed value.
            var hasDot = ContentType == DataColumnContentType.DecimalWithDot
                         || ContentType == DataColumnContentType.OptionallyNegativeDecimalWithDot;

            if (hasDot || numDecimalPlaces <= 0)
            {
                return result;
            }

            // Optimized Divisor Calculation: 
            // Replace the loop with Math.Pow(10, N) for better performance and readability.
            var divisor = (decimal)Math.Pow(10, numDecimalPlaces);

            // Safety check for division by zero, although highly unlikely for positive N
            if (divisor == 0)
            {
                return null;
            }

            result /= divisor;
            return result;
        }

		public decimal GetDecimalValue(int numDecimalPlaces)
		{
			var dv = TryGetDecimalValue(numDecimalPlaces)??0;

			return dv;
		}

		public int GetIntValue()
		{
			var iv = int.Parse(StringValue);

			return iv;
		}

		public bool GetBooleanValue()
		{
			var bv = bool.Parse(StringValue);
			return bv;
		}

		public DateTime GetDate(string format = "yyyyMMdd")
		{
			if (ContentType == DataColumnContentType.SlashDelimitedDate ||
			    ContentType == DataColumnContentType.OptionalSlashDelimitedDate ||
                ContentType == DataColumnContentType.SlashDelimitedDateOr_01019999)
			{
				format = "M/d/yyyy";
			}
            else if (ContentType == DataColumnContentType.OptionalDate_MMDDYYYY)
            {
                format = "MMddyyyy";
            }
			return DateTime.ParseExact(StringValue, format, new DateTimeFormatInfo());
		}

        [CanBeNull]
        public DateTime? TryGetDate(string format = "yyyyMMdd")
		{
			if (ContentType == DataColumnContentType.SlashDelimitedDate ||
			    ContentType == DataColumnContentType.OptionalSlashDelimitedDate ||
                ContentType == DataColumnContentType.SlashDelimitedDateOr_01019999)
			{
				format = "M/d/yyyy";
            }
            else if (ContentType == DataColumnContentType.OptionalDate_MMDDYYYY)
            {
                format = "MMddyyyy";
            }

            if (!DateTime.TryParseExact(StringValue, format, new DateTimeFormatInfo(), DateTimeStyles.AssumeLocal, out var parsedDate))
			{
				return null;
			}

			return parsedDate;
		}

		public string Substring(int startIndex, int length)
		{
			return StringValue.Substring(startIndex, length);
		}
		public string Substring(int startIndex)
		{
			return StringValue.Substring(startIndex);
		}
	}
}