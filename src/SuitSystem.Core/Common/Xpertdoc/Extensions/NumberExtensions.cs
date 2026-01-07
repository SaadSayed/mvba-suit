using System;
using System.Collections.Generic;

using JetBrains.Annotations;

// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Common.Xpertdoc.Extensions
{
	public static class NumberExtensions
	{
		private static readonly Dictionary<int, string> NumberOrdinals = new Dictionary<int, string>
		                                                                 {
			                                                                 { 1, "First" },
			                                                                 { 2, "Second" },
			                                                                 { 3, "Third" },
			                                                                 { 4, "Fourth" },
			                                                                 { 5, "Fifth" },
			                                                                 { 6, "Sixth" },
			                                                                 { 7, "Seventh" },
			                                                                 { 8, "Eighth" },
			                                                                 { 9, "Ninth" },
			                                                                 { 10, "Tenth" }
		                                                                 };

        [NotNull]
        public static string FormatAsDecimalValue(this decimal value, int digitsToTheRightOfTheDecimal)
		{
			return value.ToString("N" + digitsToTheRightOfTheDecimal);
		}

        [NotNull]
        public static string FormatAsDecimalValue(this decimal? value, int digitsToTheRightOfTheDecimal)
		{
			return value is null ? "" : value.Value.FormatAsDecimalValue(digitsToTheRightOfTheDecimal);
		}

        [NotNull]
        public static string FormatAsDollarValue(this decimal value)
		{
			return value.ToString("C");
		}
        [NotNull]
        public static string FormatAsDollarValue(this decimal value, int numDecimalPlaces)
		{
			return value.ToString("C"+numDecimalPlaces);
		}
        [NotNull]
        public static string FormatAsDollarValue(this int value)
		{
			return value.ToString("C0");
		}
        [NotNull]
        public static string FormatAsDollarValue(this decimal? value)
		{
			return value is null ? "" : value.Value.FormatAsDollarValue();
		}
        [NotNull]
        public static string FormatAsDollarValueWithNoCents(this decimal? value)
		{
			return value is null ? "" : value.Value.FormatAsDollarValueWithNoCents();
		}

        [NotNull]
        public static string FormatAsDollarValueWithNoCents(this decimal value)
		{
			return value.ToString("C0");
		}

        [NotNull]
        public static string FormatAsTwoDigitDecimalValue(this decimal value)
		{
			return value.FormatAsDecimalValue(2);
		}

		public static string FormatAsTwoDigitDecimalValue(this decimal? value)
		{
			return value is null ? "" : value.Value.FormatAsDecimalValue(2);
		}

		public static string FormatAsVerbalDollarValue(this decimal value)
		{
			// based on: http://stackoverflow.com/questions/309884/code-golf-number-to-words
			if (value == 0)
			{
				return "zero";
			}
			var unitLookup = " ONE TWO THREE FOUR FIVE SIX SEVEN EIGHT NINE".Split();
			var teenLookup = " ELEVEN TWELVE THIR# FOUR# FIF# SIX# SEVEN# EIGH# NINE#".Replace("#", "TEEN").Split();
			var tenLookup = " TEN TWENTY THIRTY FORTY FIFTY SIXTY SEVENTY EIGHTY NINETY".Split();
			var thousandLookup = " THOUSAND M# B# TR# QUADR# QUINT# SEXT# SEPT# OCT#".Replace("#", "ILLION").Split();
			var negativePrefix = value < 0 ? "MINUS " : "";
			var p = 0;
			value = Math.Abs(value);

            var dollarPortion = Math.Truncate(value);
			var decimalPortion = Math.Truncate((value - dollarPortion) * 100);
			var isSingleDollar = dollarPortion > 0m && dollarPortion < 2m;

			var result = "AND ";
			result += decimalPortion.ToString().PadLeft(2, '0');
			result += "/100s Dollar" + (isSingleDollar ? "" : "s");

			if (value < 1)
			{
				result = "ZERO " + result;
			}

			while (value != 0)
			{
				var group = (int)(value % 1000);
				if (group != 0)
				{
					var hundreds = group / 100;
					var tens = (group - hundreds * 100) / 10;
					var ones = group - hundreds * 100 - tens * 10;
					var hundredString = "";
					if (hundreds != 0)
					{
						hundredString = unitLookup[hundreds] + " HUNDRED";
						if (tens != 0 || ones != 0)
						{
							hundredString += " ";
						}
					}
					var tenString = GetTensString(tens, ones);
					var oneString = GetOnesString(tens, ones);

					if (p != 0)
					{
						result = " " + result;
					}

					result = $"{hundredString}{tenString}{oneString} {thousandLookup[p]}{result}";
				}
				value /= 1000;
				p++;
			}

			return negativePrefix + result;

            string GetTensString(int tens, int ones)
            {
                var tenString = "";
                if (tens != 0)
                {
                    if (tens == 1 && ones != 0)
                    {
                        tenString = teenLookup[ones];
                    }
                    else
                    {
                        tenString = tenLookup[tens] + (ones != 0 ? "-" : "");
                    }
                }

                return tenString;
            }

            string GetOnesString(int tens, int ones)
            {
                var oneString = "";
                if (tens != 1)
                {
                    oneString = unitLookup[ones];
                }

                return oneString;
            }
        }

		public static decimal RoundUpToNearestPenny(this decimal value)
		{
			return Math.Ceiling(value * 100m) / 100.00m;
		}

		public static string ToEmptyIfDoesNotContainNonZeroDigits(this int input)
		{
			return input != 0 ? input.ToString() : "";
		}

		public static string ToOrdinal(this int value)
		{
			// http://stackoverflow.com/questions/20156/is-there-an-easy-way-to-create-ordinals-in-c
			switch (value % 100)
			{
				case 11:
				case 12:
				case 13:
					return value + "th";
			}

			switch (value % 10)
			{
				case 1:
					return value + "st";
				case 2:
					return value + "nd";
				case 3:
					return value + "rd";
				default:
					return value + "th";
			}
		}

		public static string ToOrdinalText(this int value)
		{
			return NumberOrdinals.TryGetValue(value, out var ordinal) ? ordinal : "Another";
		}
	}
}