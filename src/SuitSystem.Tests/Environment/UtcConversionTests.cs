using System.IO;
using System.Linq;
using System.Text;

using NUnit.Framework;

using SuitSystem.Core.Utilities;
using SuitSystem.Tests.Core;

namespace SuitSystem.Tests.Environment
{
	[TestFixture]
	public class UtcConversionTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void All_RavenDb_Converters_should_explicitly_convert_dates_to_Utc()
		{
			var sb = new StringBuilder();
			var dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "CaseIndexWindowsService");
			// ReSharper disable once AssignNullToNotNullAttribute
			dataDir = Path.Combine(dataDir, "Converters");
			var files = Directory.GetFiles(dataDir, "*.cs");
			if (!files.Any())
			{
				Assert.Fail("Did not find the Converters code directory!");
			}
			foreach(var file in files)
			{
				var dateLines = File.ReadAllLines(file)
					.Where(x=>x.Contains("Date"))
					.Where(x=> !x.Contains("Date)"))
					.Where(x=> !x.Contains("result.ActivitiesWithDate = item.BankruptcyCaseHistory"))
					.Where(x=> !x.Contains("Date.HasValue)"))
					.ToList();
				var unconvertedLines = dateLines
					.Where(x => !x.Contains("ConvertToUTCDateTimeIfTimeZoneIsNotUTC"))
					.ToList();
				foreach (var line in unconvertedLines)
				{
					sb.AppendLine("file: " + Path.GetFileName(file) + " " + line.Trim() + " needs ConvertToUTCDateTimeIfTimeZoneIsNotUTC()");
				}
			}

			if (sb.Length > 0)
			{
				Assert.Fail(sb.ToString());
			}
		}
	}
}
