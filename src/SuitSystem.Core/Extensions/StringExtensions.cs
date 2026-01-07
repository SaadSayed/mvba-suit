using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

namespace SuitSystem.Core.Extensions
{

	public static class StringExtensions
	{
		public static string RemoveLeadingAlphaZeroes([CanBeNull]this string accountNumber)
		{
			if (accountNumber is null)
			{
				return "";
			}

			return Regex.Replace(new string(accountNumber.Where(char.IsLetterOrDigit).ToArray()), "^[A-Za-z]*[0]*", "");
		}

		public static string RemoveLeadingZeroes([CanBeNull]this string accountNumber)
		{
			if (accountNumber is null)
			{
				return "";
			}

			return Regex.Replace(new string(accountNumber.Where(char.IsLetterOrDigit).ToArray()), "^[0]*", "");
		}

		public static string RemoveSymbols([CanBeNull] this string str)
		{
			if (str is null)
			{
				return "";
			}

			return new string(str.Where(y => char.IsLetterOrDigit(y) || char.IsWhiteSpace(y)).ToArray());
		}

		public static IEnumerable<string> SplitInParts(this string s, int partLength) {
			if (s is null)
				throw new ArgumentNullException(nameof(s));
			if (partLength <= 0)
				throw new ArgumentException("Part length has to be positive.", nameof(partLength));

			for (var i = 0; i < s.Length; i += partLength)
				yield return s.Substring(i, Math.Min(partLength, s.Length - i));
		}

		public static string EscapeLuceneSpecials(this string input)
		{
			// http://lucene.apache.org/core/2_9_4/queryparsersyntax.html#Escaping%20Special%20Characters
			// except *, which we explicitly allow for stemming
			var specials = new HashSet<char>("+-&|!(){}[]^\"~?:\\");
			var sb = new StringBuilder();
			foreach (var ch in input)
			{
				if (specials.Contains(ch))
				{
					sb.Append('\\');
				}
				sb.Append(ch);
			}
			return sb.ToString();
		}
		public static string EscapeSqlSpecials(this string input)
		{
			return input.Replace("'", "''").Replace("*","%");
		}
        
		public static string EmptyToNull([CanBeNull] this string input, bool trimFirst=false)
		{
            if (input is null)
                return null;
            var possiblyTrimmed = input;
            if (trimFirst)
                possiblyTrimmed = input.Trim();
            return possiblyTrimmed.Length == 0 ? null : input;
		}

		public static int ToBase10FromBase21([CanBeNull] this string number)
		{
			var converted = 0;
			if (string.IsNullOrEmpty(number))
			{
				return converted;
			}
// ReSharper disable once PossibleNullReferenceException
			foreach (var ch in number)
			{
				converted *= Int32Extensions.Base21Tokens.Length;
				converted += Int32Extensions.Base21Tokens.IndexOf(ch);
			}
			return converted;
		}

		public static int ToBase10FromUniqueKey([CanBeNull] this string number)
		{
			if (string.IsNullOrEmpty(number))
			{
				return 0;
			}
			return number.ToBase10FromBase21();
		}

		// https://stackoverflow.com/questions/5796383/insert-spaces-between-words-on-a-camel-cased-token

		public static string SplitCamelCase(this string value)
		{
//			return Regex.Replace(Regex.Replace(value, @"(\P{Ll})(\P{Ll}\p{Ll})", "$1 $2"), @"(\p{Ll})(\P{Ll})", "$1 $2");
			return Regex.Replace(value, "(\\B[A-Z])", " $1");
		}

		public static string ToIdFormattedString(this string value)
		{
			return new string((value ?? "").ToLower().Where(char.IsLetterOrDigit).ToArray());
        }

        public static string GetControlNumberFromRavenId(this string ravenId)
        {
            return ravenId.Split('/').Last();
        }
    }
}