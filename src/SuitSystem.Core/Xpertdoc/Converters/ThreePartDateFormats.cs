using System.Text;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	public static class ThreePartDateFormats
	{
		private static string FormatDate_9_February_COMMA_2012(int? day, string month, int? year)
		{
			var date = new StringBuilder();
			date.Append(day.HasValue ? day.ToString().ToOrdinal() : "______");
			date.Append(" day of ");
			date.Append(string.IsNullOrEmpty(month) ? "___________________" : month);
			date.Append(", ");
			date.Append(year?.ToString() ?? "___________");
			return date.ToString();
		}

		public static string FormatDate_February_9_COMMA_2012(int? day, string month, int? year)
		{
			var date = new StringBuilder();
			date.Append(string.IsNullOrEmpty(month) ? "___________________" : month);
			date.Append(" ");
			date.Append(day.HasValue ? day.ToString() : "______");
			date.Append(", ");
			date.Append(year?.ToString() ?? "___________");
			return date.ToString();
		}

		public static string GetDate(int? day, string month, int? year)
		{
			return FormatDate_9_February_COMMA_2012(day, month, year);
		}
	}
}