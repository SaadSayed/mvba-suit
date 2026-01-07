using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes
{
	public static class StringExtensions
	{
		public static string[] GetComparableLines(this string serializedObject)
		{
			serializedObject = Regex.Replace(serializedObject, "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}", "--guid removed--", RegexOptions.Multiline | RegexOptions.IgnoreCase);
			serializedObject = Regex.Replace(serializedObject, "Generated[a-zA-Z ]+[0-9]+", "--id removed--", RegexOptions.Multiline | RegexOptions.IgnoreCase);
			var separator = new[] { '\n', '\r' };
			var comparableLines = serializedObject
				.Trim()
				.Split(separator, StringSplitOptions.RemoveEmptyEntries)
				.Where(x=>!x.Contains(@"""$id"""))
				.Where(x=>!x.Contains(@"""$ref"""))
				.ToArray();

			for (var i = 0; i < comparableLines.Length; i++)
			{
				var comparableLine = comparableLines[i];
				if (comparableLine.TrimStart().StartsWith(@"""$type"":"))
				{
					comparableLines[i] = "-- $type removed --";
				}
				else if (comparableLine.TrimStart().StartsWith(@"""OutputPath"": "))
				{
					comparableLines[i] = "-- output path removed --";
				}
				else if (Regex.IsMatch(comparableLine, "\"CauseNumber\": \"[A-Z]{6}\""))
				{
					comparableLines[i] = "-- cause number removed --";
				}
				else if (Regex.IsMatch(comparableLine, "\"CreateDate\": \"\\\\/Date\\([0-9]{13}-[0-9]{4}\\)\\\\/\"") ||
				         Regex.IsMatch(comparableLine, "\"CreateDate\": \"[0-9]{4}-[0-9]{2}-[0-9]{2}.*"))
				{
					comparableLines[i] = "-- create date removed --";
				}
				else if (Regex.IsMatch(comparableLine, "\"LetterDate\": \"\\\\/Date\\([0-9]{13}-[0-9]{4}\\)\\\\/\"") ||
				         Regex.IsMatch(comparableLine, "\"LetterDate\": \"[0-9]{4}-[0-9]{2}-[0-9]{2}.*"))
				{
					comparableLines[i] = "-- letter date removed --";
				}
				else if (Regex.IsMatch(comparableLine, "\"ControlNumber\": \"[A-Z]{6}\""))
				{
					comparableLines[i] = "-- control number removed --";
				}
			}

			return comparableLines;
		}
	}
}