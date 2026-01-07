using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using CsvHelper.Configuration;

using EtlGate;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Tests.Core;

namespace SuitSystem.Tests
{
	[TestFixture]
	public class ReleaseNotesUtility : IntegrationTestBase
	{
		private static readonly string ReleaseNotesHtmlFile =  Path.Combine(Path.Combine(SuitSystem.Core.Utilities.PathUtility.SuitSystemWeb, "ReleaseNotes"), "index.html");

		[Test][Retry(2)]
		public void Convert_csv_release_notes_to_html()
		{
			var dir = Path.GetDirectoryName(ReleaseNotesHtmlFile);

			// ReSharper disable once AssignNullToNotNullAttribute
			var validAreasInDisplayOrder = File.ReadAllLines(Path.Combine(dir, "areas.csv"))
				.Select(x=>x.Replace("\"",""))
				.ToArray();

			// ReSharper disable once AssignNullToNotNullAttribute
			var fileInfos = Directory
				.GetFiles(dir, "release_notes.v*.csv", SearchOption.TopDirectoryOnly)
				.Select(GetFileVersionInfo)
				.OrderByDescending(x=>x.Version)
				.ToList();

			var html = new StringBuilder();
			html.AppendLine(HtmlHeader);
			html.AppendLine(HtmlIndexStart);
			foreach (var fileInfo in fileInfos)
			{
				html.AppendFormat("                <li><a href=\"#{0}\">{1} ({2:M/d/yyyy})</a></li>\r\n",  fileInfo.Version, fileInfo.Version.ToString(3), fileInfo.ReleaseDate);
			}

			html.AppendLine(HtmlIndexEnd);

			foreach (var fileInfo in fileInfos)
			{
				AddReleaseDetails(html, fileInfo, validAreasInDisplayOrder);
			}

			html.AppendLine(HtmlFooter);

			File.WriteAllText(ReleaseNotesHtmlFile, html.ToString());
		}

		private const string HtmlFooter = @"
    </body>
</html><html><head><META HTTP-EQUIV=""Content-Type"" CONTENT=""text/html; charset=utf-8""><meta name=""Robots"" content=""NOINDEX "" /></head><body></body>
                <script type=""text/javascript"">
                 var gearPage = document.getElementById('GearPage');
                 if(null != gearPage)
                 {
                     gearPage.parentNode.removeChild(gearPage);
                     document.title = ""Error"";
                 }
                 </script>
                 </html><html><head><META HTTP-EQUIV=""Content-Type"" CONTENT=""text/html; charset=utf-8""><meta name=""Robots"" content=""NOINDEX "" /></head><body></body>
                <script type=""text/javascript"">
                 var gearPage = document.getElementById('GearPage');
                 if(null != gearPage)
                 {
                     gearPage.parentNode.removeChild(gearPage);
                     document.title = ""Error"";
                 }
                 </script>
                 </html>";

		private static void AddReleaseDetails(StringBuilder html, FileInfo fileInfo, string[] validAreasInDisplayOrder)
		{
			// ReSharper disable once StringLiteralTypo
			html.AppendFormat(HtmlReleaseDetailStart, fileInfo.Version, fileInfo.Version.ToString(3), fileInfo.ReleaseDate.ToString("MMMM d, yyyy"));
			var entries = ReadCsvReleaseNotes(fileInfo.FilePath).ToList();
			var sections = entries
				.Select(x => x.Section)
				.Distinct()
				.ToList();
			foreach (var section in sections)
			{
				html.AppendLine();
				html.AppendFormat(@"            <div class=""header"">{0}</div>", section);
				html.AppendLine();
				html.AppendLine("            <ul>");
				var sectionItems = entries
					.Where(x => x.Section == section)
					.ToList();
				foreach (var sectionItem in sectionItems)
				{
					if (!validAreasInDisplayOrder.Contains(sectionItem.Area))
					{
						Assert.Fail("\""+sectionItem.Area+"\" is not a valid Area in release note file: "+fileInfo.FilePath+" - try one of: "+validAreasInDisplayOrder.Join(", "));
					}

                    if (Regex.IsMatch(sectionItem.Description, "&[A-Z]"))
                    {
                        Assert.Fail("A line in "+fileInfo.FilePath+" contains & - it should be changed to &amp;");
                    }
					var description = sectionItem.Description;
					if (!string.IsNullOrEmpty(sectionItem.Area))
					{
						description = sectionItem.Area + ": " + description;
					}

					
					if (string.IsNullOrEmpty(sectionItem.ImagePath))
					{
						if (string.IsNullOrEmpty(sectionItem.Bugz) && description == "None")
						{
							html.AppendFormat(HtmlReleaseNoteEntryNoBugz, description);
						}
						else
						{
							html.AppendFormat(HtmlReleaseNoteEntryNoImage, description, sectionItem.Bugz);
						}
					}
					else
					{
						var imageEntries = sectionItem.ImagePath.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
						var imageSectionHtml = new StringBuilder();
						foreach (var imageEntry in imageEntries)
						{
							var parts = imageEntry.Split(':');
							if (parts.Length == 1)
							{
								imageSectionHtml.AppendFormat(HtmlImageEntryWithoutHeader, imageEntry);
							}
							else
							{
								imageSectionHtml.AppendFormat(HtmlImageEntryWithHeader, parts[0], parts[1]);
							}
						}

						var toAdd = imageSectionHtml.ToString().Replace("                        <br />                        <br />", "                        <br />");
						html.AppendFormat(HtmlReleaseNoteEntryWithImage, description, sectionItem.Bugz, toAdd);
					}
				}
				html.AppendLine("            </ul>");
			}

			html.AppendLine("        </div>");
		}

		private const string HtmlReleaseNoteEntryNoImage = @"                <li>
                    <div>
                        {0}
                        <!-- {1} -->
                    </div>
                </li>
";

		private const string HtmlReleaseNoteEntryNoBugz = @"                <li>
                    <div>
                        {0}
                    </div>
                </li>
";

		private const string HtmlReleaseNoteEntryWithImage = @"                <li>
                    <div>
                        {0}
                        <!-- {1} -->
{2}           
                    </div>
                </li>
";

		private const string HtmlImageEntryWithHeader = @"                        <br />
                        <br /> {0}:
                        <br />
                        <br /><img src=""Images/{1}"" />
                        <br />
                        <br />";
		private const string HtmlImageEntryWithoutHeader = @"                        <br />
                        <br /><img src=""Images/{0}"" />
                        <br />
                        <br />";

		private static IEnumerable<ReleaseNote> ReadCsvReleaseNotes(string filePath)
		{
			var csv = new CsvHelper.CsvReader(new StreamReader(File.OpenRead(filePath)), new CsvConfiguration(CultureInfo.CurrentCulture){HasHeaderRecord = true, InjectionOptions = InjectionOptions.None });
			while (csv.Read())
			{
                var section = csv.GetField(0);
                if (section == "Section")
				{
					continue; // header row
                }

                if (section is null || section.StartsWith("#"))
                {
                    continue; // comment
                }

				// {"Section","Priority","Area","Release Note","Image File","FogBugzId"
				yield return new ReleaseNote
				{
					Section = section,
					Area = csv.GetField(2),
					Description = csv.GetField(3),
					ImagePath = csv.GetField(4),
					Bugz = csv.GetField(5)
				};
			}
		}

		private const string HtmlReleaseDetailStart = @"
        <div class=""container"">
            <a id=""{0}""></a>
            <div class=""releaseheader"">iMPACT version {1} - released {2}</div>
";

		private static FileInfo GetFileVersionInfo(string filePath)
		{
			var versionStart = filePath.IndexOf(".v", StringComparison.CurrentCulture);
			var releaseStart = filePath.IndexOf("_r", StringComparison.CurrentCulture);
			var versionEnd = filePath.IndexOf(".csv", StringComparison.CurrentCulture);
			var version = filePath.Substring(versionStart + 2, Math.Min(versionEnd, releaseStart == -1 ? int.MaxValue : releaseStart) - versionStart - 2);
			var releaseDate = releaseStart == -1 ? "20"+version : filePath.Substring(releaseStart + 2, versionEnd - releaseStart - 2);
			return new FileInfo
			{
				FilePath = filePath,
				ReleaseDate = releaseDate.Replace(".", "/").GetDate(),
				Version = new Version(version)
			};
		}

		private class FileInfo
		{
			public string FilePath { get; set; }
			public Version Version { get; set; }
			public DateTime ReleaseDate { get; set; }
		}

		private const string HtmlHeader = @"<!DOCTYPE html PUBLIC ""-//W3C//DTD XHTML 1.0 Transitional//EN"" ""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"">
<html xmlns=""http://www.w3.org/1999/xhtml"">
    <head>
        <title>Release Notes</title>
        <link href=""index.css"" rel=""stylesheet"" type=""text/css"" />
        <style type=""text/css"" media=""print"">
            div.container {
                page-break-before: always;
                page-break-inside: avoid;
            }
        </style>
    </head>
    <body>";

		private const string HtmlIndexStart = @"         <div id=""index"">
            <div class=""headerdetail"">
                Releases in reverse chronological order:
            </div>
            <ul>";

		private const string HtmlIndexEnd = @"            </ul>
        </div>

        <!-- Release Note Sort Order: 

             Accounts, Suits, eFiling, Bankruptcy, Litigation, Mass Mail, Dataload, Reports, Reference, Admin, General, Infrastructure

             Prefer to order release notes for interim releases in reverse chronological order within categories. However
             you may want to move release notes up for emphasis. For regular release notes, the order within the categories
             is not important unless you want to emphasize the issue.

             Sometimes, Aeridy likes to change the sort order for particular releases. So, we have to sort the release notes manually.
         -->
";

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Convert_html_release_notes_to_csv()
		{
			if (!EnvironmentExtensions.IsProgrammerBox())
			{
				return;
			}

			var columnsInOrder = new[] {"Section","Priority","Area","Release Note","Image File","FogBugzId"};

			var lines = File.ReadAllLines(ReleaseNotesHtmlFile);
			foreach (var release in GetReleases(lines).Where(x=>!(x.BuildNumber is null)))
			{
				// ReSharper disable once AssignNullToNotNullAttribute
				var path = Path.Combine(Path.GetDirectoryName(ReleaseNotesHtmlFile), "release_notes.v"+release.BuildNumber);
				var releaseDateStr = release.ReleaseDate.ToString("yy.M.d");
				if (releaseDateStr != release.BuildNumber)
				{
					path += "_r" + release.ReleaseDate.ToString("yyyy.MM.dd");
				}

				path += ".csv";
				var records = release.Entries
					.Select(x => new Record(new[] { x.Section, "", x.Area, x.Description, x.ImagePath ?? "", x.Bugz ?? "" }, columnsInOrder))
					.ToList();
				WriteCsv(path, true, records);
			}
		}

		private static void WriteCsv(string fileName, bool includeHeaders, IEnumerable<Record> records)
		{
			var csvWriter = new CsvWriter();
			using (var writer = new StreamWriter(File.Create(fileName)))
			{
				csvWriter.WriteTo(writer, records, includeHeaders);
			}
		}

		private static IEnumerable<ReleaseDetails> GetReleases(IEnumerable<string> lines)
		{
			var release = new ReleaseDetails();
			var toProcess = lines.SkipWhile(x => !x.Contains(@"class=""container"""));
			var section = "";
			var description = "";
			var bugz = "";
			var imagePath = "";
			var inEntry = false;
			var inHeaderDetailEntry = false;
			foreach (var line in toProcess)
			{
				if (line.Contains("/body>"))
				{
					yield return release;
					yield break;
				}
				if (line.Contains(@"class=""container"""))
				{
					yield return release;
					release = new ReleaseDetails();

					inEntry = false;
					description = "";
					bugz = "";
					imagePath = "";
					section = "";
					inHeaderDetailEntry = false;
					continue;
				}

				if (line.Contains("<a id="))
				{
					var parts = line.Split('"');
					// ReSharper disable once PossibleNullReferenceException
					release.BuildNumber = parts[1];
					continue;
				}
				// ReSharper disable once StringLiteralTypo
				if (line.Contains(@"class=""releaseheader"""))
				{
					var parts = line.Split('-', '<');
					var releaseDate = parts[2].Replace("released ","").Trim();
					// ReSharper disable once PossibleNullReferenceException
					release.ReleaseDate = releaseDate.GetDate();
					continue;
				}
				if (line.Contains(@"class=""header"""))
				{
					var parts = line.Split('>', '<');
					section = parts[2];
					continue;
				}

				// ReSharper disable once StringLiteralTypo
				if (!inHeaderDetailEntry && line.Contains(@"class=""headerdetail"""))
				{
					inHeaderDetailEntry = true;
					continue;
				}

				if (inHeaderDetailEntry)
				{
					var temp = line.Trim();
					if (temp.Length == 0)
					{
						continue;
					}
					if (temp.Equals("<div>") || temp.Equals("</div>"))
					{
						continue;
					}
					release.Entries.Add(new ReleaseNote{Area = "", Description = temp, Section = "Details"});
					inHeaderDetailEntry = false;
				}
				if (!inEntry && line.Contains("<li>"))
				{
					inEntry = true;
					continue;
				}
				if (inEntry && line.Trim() == "</li>")
				{
					if (!string.IsNullOrEmpty(description))
					{
						// ReSharper disable once PossibleNullReferenceException
						var parts = description.Split(':');
						var area = "";
						if (parts.Length > 1)
						{
							var spaceIndex = parts[0].IndexOf(' ');
							var lastSpaceIndex = parts[0].LastIndexOf(' ');
							if (spaceIndex == -1 || spaceIndex == lastSpaceIndex)
							{
								area = parts[0];
								description = description.Substring(1 + parts[0].Length).TrimStart();
							}
						}
						release.Entries.Add(new ReleaseNote { Area = area, Description = description, Bugz = bugz, ImagePath = imagePath, Section = section });
					}
					description = "";
					bugz = "";
					imagePath = "";
					inEntry = false;
					continue;
				}

				if (inEntry)
				{
					if (line.Contains("div>"))
					{
						continue;
					}

					if (line.Contains("img src"))
					{
						var parts = line.Split('"');
						if (imagePath.Length > 0 && !imagePath.EndsWith(":"))
						{
							imagePath += "\r\n";
						}
						imagePath += parts[1].Replace("Images/", "");
						continue;
					}

					if (line.Trim().StartsWith("<br />"))
					{
						if (line.Trim() == "<br />")
						{
							continue;
						}

						if (imagePath.Length > 0)
						{
							imagePath += "\r\n";
						}
						imagePath += line.Replace("<br />", "").Trim();
						continue;
					}

					if (line.Contains("<!--"))
					{
						var temp = line.Replace("<!--", "").Replace("-->", "").Trim();
						if (temp.All(x=> x == ' ' || x == ',' || char.IsDigit(x)))
						{
							bugz = temp;
							continue;
						}
					}

					if (!string.IsNullOrEmpty(line.Trim()))
					{
						var temp = line.Trim();
						if (temp.Length > 0)
						{
							if (description.Length > 0)
							{
								description += "\r\n";
								description += line.TrimEnd();
							}
							else
							{
								description = line.Trim();
							}
						}
					}
				}
			}
		}

		private class ReleaseNote
		{
			public string Description { get; set; }
			public string Bugz { get; set; }
			public string ImagePath { get; set; }
			public string Section { get; set; }
			public string Area { get; set; }
		}

		private class ReleaseDetails
		{
            [CanBeNull]
			public string BuildNumber { get; set; }
			public DateTime ReleaseDate { get; set; }
			public IList<ReleaseNote> Entries { get; } = new List<ReleaseNote>();
        }
	}
}