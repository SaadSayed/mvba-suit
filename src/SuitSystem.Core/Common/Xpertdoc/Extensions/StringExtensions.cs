using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Xpertdoc.Extensions
{
	public static class StringExtensions
	{
        [NotNull]
        public static string CombineAsEnglishSentence([NotNull] this IList<string> list, string delimiter = ", ", string lastDelimiter = " and ")
		{
			if (!list.Any())
			{
				return "";
			}

			var length = list.Count;

			if (length == 1)
			{
				return list[0];
			}

			return list.Take(length - 1).Join(delimiter) + lastDelimiter + list[length - 1];
		}

        [NotNull]
        public static string IfHasZeroDollarValueUse([CanBeNull] this string input, [NotNull] string value)
		{
			if (input is null)
			{
				return value;
			}
			return input.Trim('0', '.', '$').IsNullOrEmpty(true) ? value : input;
		}

        /// <summary>
        /// used in TaxRecordSummarySubTemplate
        /// </summary>
        /// <param name="input"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [NotNull]
        public static string IfIsNullOrEmptyUse([CanBeNull] this string input, [NotNull] string value)
		{
			return string.IsNullOrEmpty(input) ? value : input;
		}

        [NotNull]
        public static string IfThereIsNoneUse([CanBeNull] this string input, [NotNull] string value)
		{
            if (input is null)
            {
                return value;
            }
			return input.IsNullOrEmpty(true) ? value : input;
		}

        [NotNull]
        public static string IfThereIsNoneUse(this int? input, [NotNull] string value)
		{
			return input is null ? value : input.Value.ToString();
		}

        [NotNull]
        public static string SeparateWith([NotNull] this IEnumerable<string> input, [NotNull] string separator)
		{
			return input.Join(separator);
		}

        [NotNull]
        public static string ToEmptyIfDoesNotContainNonZeroDigits([NotNull] this string input)
		{
			if (Regex.IsMatch(input, "[1-9]+", RegexOptions.Compiled))
			{
				return input;
			}
			return "";
		}

        [NotNull]
        public static string ToOrdinal([NotNull] this string value)
		{
			return Convert.ToInt32(value).ToOrdinal();
		}
	}
}