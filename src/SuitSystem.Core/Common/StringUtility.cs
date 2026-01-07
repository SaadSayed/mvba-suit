using System;
using System.Web;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common
{
	public static class StringUtility
	{
		[CanBeNull]
		[Pure]
        [ContractAnnotation("str:null => null")]
        public static string EmptyToNull([CanBeNull] string str, bool trimFirst)
		{
			if (str is null)
			{
				return null;
			}
			var value = str;
			if (trimFirst)
			{
				value = str.Trim();
			}
			return value.Length == 0 ? null : str;
		}

		[NotNull]
		[Pure]
		public static string EscapeForHtml([CanBeNull] this string input)
		{
			if (input is null)
			{
				return "";
			}
			return HttpUtility.HtmlEncode(input);
		}

		[NotNull]
		[Pure]
		public static string NullToEmpty([CanBeNull] string str)
		{
			return str ?? "";
		}

		[CanBeNull]
		[Pure]
		[ContractAnnotation("str:null => null; str:notnull => notnull")]
		public static string NullTrim([CanBeNull] string str)
		{
			return str?.Trim();
		}

		[CanBeNull]
		[Pure]
		[ContractAnnotation("str:null => null; str:notnull => notnull")]
		public static string ToCamelCase([CanBeNull] string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			str = char.ToLower(str[0]) + str.Substring(1);
			return str;
		}

		[NotNull]
		[Pure]
		[ContractAnnotation("dateTime:null => null; dateTime:notnull => notnull")]
		public static string ToShortDateString(DateTime? dateTime)
		{
			return dateTime is null ? "" : dateTime.Value.ToShortDateString();
		}

		[CanBeNull]
		[Pure]
		[ContractAnnotation("str:null => null; str:notnull => notnull")]
		public static string ToTitleCase([CanBeNull] string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			str = char.ToUpper(str[0]) + str.Substring(1).ToLower();
			return str;
		}
	}
}