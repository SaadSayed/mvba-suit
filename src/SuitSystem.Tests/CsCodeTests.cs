using System.IO;
using System.Linq;
using System.Text;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Tests.Core;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Tests
{
	[TestFixture]
	public class CsCodeTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Should_use__is__for_null_tests_except_in_Linq_expressions()
		{
			if (!EnvironmentExtensions.IsProgrammerBox())
			{
				return;
			}

			var allCsFiles = Directory.GetFiles(Path.Combine(PathUtility.AppBase, "src"), "*.cs", SearchOption.AllDirectories);
			var log = new StringBuilder();
			foreach (var file in allCsFiles)
			{
				CheckForNullComparisons(file, log);
			}

			if (log.Length > 0)
			{
				Assert.Fail(log.ToString());
			}
		}

		private static void CheckForNullComparisons(string file, StringBuilder log)
		{
			var matches = File.ReadAllLines(file)
				.Where(x => x.Contains("== null"))  // *** do not replace
				.Where(x => !x.Contains("// *** do not replace"))
				.ToList();
			if (!matches.Any())
			{
				return;
			}

			log.AppendLine("use is instead of == for null comparisons in file " + file+":");
			log.AppendLine("unless the comparison is in a linq expression, in which case append \"// *** do not replace == with is here\" to the line");
			foreach (var line in matches)
			{
				log.AppendLine("\t" + line);
			}
		}

		[Test][Retry(2)]
		public void Should_use_NOT_is__for_NOT_null_tests_except_in_Linq_expressions()
		{
			if (!EnvironmentExtensions.IsProgrammerBox())
			{
				return;
			}

			var allCsFiles = Directory.GetFiles(Path.Combine(PathUtility.AppBase, "src"), "*.cs", SearchOption.AllDirectories);
			var log = new StringBuilder();
			foreach (var file in allCsFiles)
			{
				CheckForNotNullComparisons(file, log);
			}

			if (log.Length > 0)
			{
				Assert.Fail(log.ToString());
			}
		}

		private static void CheckForNotNullComparisons(string file, StringBuilder log)
		{
			var matches = File.ReadAllLines(file)
                .Where(x=> !x.Contains("Assert.That("))
                .Where(x=> !x.Contains("Debug.Assert("))
				.Where(x => x.Contains("!= null"))  // *** do not replace
				.Where(x => !x.Contains("// *** do not replace"))
				.ToList();
			if (!matches.Any())
			{
				return;
			}

			log.AppendLine("use !(x is null) instead of x != ... for null comparisons in file " + file+":");
			log.AppendLine("unless the comparison is in a linq expression, in which case append \"// *** do not replace != with is check here\" to the line");
			foreach (var line in matches)
			{
				log.AppendLine("\t" + line);
			}
		}
	}
}