using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using FluentAssert;

using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Tests.Core
{
	public static class PacerDataReader
	{
		public static string ReadPacerDataFile(string fileNameWithoutPath)
		{
			var partialPath = Path.Combine(@"Core\PacerData", fileNameWithoutPath + ".txt");
// ReSharper disable once AssignNullToNotNullAttribute
			var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);
			var text = File.ReadAllText(fullPath);
			return text;
		}

		public static string[] ReadPacerDataFileLines(string fileNameWithoutPath)
		{
			var text = File.ReadAllLines(Path.Combine(@"Core\PacerData", fileNameWithoutPath + ".txt"));
			return text;
		}

		public static void VerifyContent(object obj, string fileNameWithoutPath)
		{
			var partialPath = Path.Combine(@"Core\PacerData\Json", fileNameWithoutPath + ".json");
// ReSharper disable once AssignNullToNotNullAttribute
			var path = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            	// 		{ // note <<-- uncomment this block to update the test data
            	// 			// note: remember to set the file type to 'Content' 'Copy Always'
            	// 			path = "../../" + partialPath;
            	// var json = JsonReaderWriter.SerializeForComparison(obj)
            	// 				.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            	// 				.ToArray();
            	// 			File.WriteAllLines(path, json);
            	// 		}
            const string dateTimePattern = @"""(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2})-(\d{2}:\d{2})""";

			var expectedLines = File.ReadAllLines(path)
			                        .Where(x => !x.TrimStart().StartsWith("\"Id\""))
                                    .Select(x=> Regex.Replace(x, dateTimePattern, "$1", RegexOptions.IgnoreCase))
			                        .ToList();
			var serialized = JsonReaderWriter.SerializeForComparison(obj);
			var actualLines = serialized
			                             .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
			                             .Where(x => !x.TrimStart().StartsWith("\"Id\""))
                                         .Select(x => Regex.Replace(x, dateTimePattern, "$1", RegexOptions.IgnoreCase))
			                             .ToList();

			for (var i = 0; i < actualLines.Count; i++)
			{
				var i1 = i;
				actualLines[i].ShouldBeEqualTo(expectedLines[i], () => "in file " + Path.GetFullPath(path) + " at line " + i1 + ": expected '" + expectedLines[i1] + "' but was '" + actualLines[i1] + "'");
			}
		}
	}
}