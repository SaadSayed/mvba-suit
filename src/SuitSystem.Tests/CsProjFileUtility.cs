using System.Collections.Generic;
using System.IO;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Tests.Core;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Tests
{
	[TestFixture]
	public class CsProjFileUtility : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Rewrite_proj_files_with_wildcards()
		{
			if (!EnvironmentExtensions.IsProgrammerBox())
			{
				return;
			}

			foreach (var file in new[]
			{
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Core", "SuitSystem.Core.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Web", "SuitSystem.Web.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Tests", "SuitSystem.Tests.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Web.Tests", "SuitSystem.Web.Tests.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Tests.Slow", "SuitSystem.Tests.Slow.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Tests.Dataload", "SuitSystem.Tests.Dataload.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Web.UI.EFiling.Tests", "SuitSystem.Web.UI.EFiling.Tests.csproj"),
				Path.Combine(PathUtility.AppBase, "src", "SuitSystem.Web.UI.Tests", "SuitSystem.Web.UI.Tests.csproj"),
			})
			{
				Rewrite(file);
			}
		}

		private static void Rewrite(string file)
		{
			var content = File.ReadAllLines(file);
			var toWrite = ReplaceFilesWithWildcards(content, "Compile", ".cs");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".js");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".css");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".tpl.html");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".sql");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".png");
			toWrite = ReplaceFilesWithWildcards(toWrite, "Content", ".jpg");

			File.WriteAllLines(file, toWrite);
		}

		private static IList<string> ReplaceFilesWithWildcards(IEnumerable<string> content, string tagName, string fileType)
		{
			var toWrite = new List<string>();
			var wildcardsSeen = new HashSet<string>();
			foreach (var line in content)
			{
				if (!line.TrimStart().StartsWith("<" + tagName))
				{
					toWrite.Add(line);
					continue;
				}

				if (!line.TrimEnd().EndsWith(fileType + "\" />"))
				{
					toWrite.Add(line); // not self contained, has some kind of attribute tag like <HintPath>
					continue;
				}

				var parts = line.Split('"');
				if (parts.Length != 3)
				{
					toWrite.Add(line);
					continue;
				}

				var path = parts[1];
				if (!path.Contains("\\"))
				{
					toWrite.Add(line); // top level file
					continue;
				}

				var dir = Path.GetDirectoryName(path);
				var wildcard = dir + "\\*" + fileType;
				if (!wildcardsSeen.Add(wildcard))
				{
					// drop it
					continue;
				}

                var output = parts[0] + "\"" + dir + "\\*" + fileType + "\"" + parts[2];
				toWrite.Add(output);
			}

			return toWrite;
		}
	}
}