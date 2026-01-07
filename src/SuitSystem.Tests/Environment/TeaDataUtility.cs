using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using MvbaCore.FileSystem;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Tests.Environment
{
	[TestFixture]
	[Ignore("manual")]
	public class TeaDataUtility
	{
		private readonly Dictionary<string, SchoolDistrict> _districtsByNumber = new Dictionary<string, SchoolDistrict>();
		private Dictionary<string, int> _countiesByName;

		[Test][Retry(2)]
		public void Go()
		{
			LoadCounties();
			var teaEntryCount = 1;
			var distinctTypes = new HashSet<string>();
			for (var i = 2007; i < 2012; i++)
			{
				var data = LoadDataForYear(i);
				var path = Path.Combine(PathUtility.DatabaseUpdateScripts, "013" + (2 + i - 2007) + "_Populate_TEA_" + i + "_data_BUGZ_25663.sql");
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				using (var stream = new StreamWriter(File.OpenWrite(path)))
				{
					foreach (var entry in data)
					{
						if (entry.FiscalYearEndingDate.Year == 2011 && entry.SchoolDistrict.Id == 7)
						{
							continue; // bad data, all zeroes
						}
						stream.WriteLine("insert into TeaData select " + teaEntryCount++ + ", " + entry.SchoolDistrict.Id + ", '" + entry.FiscalYearEndingDate.ToShortDateString() + "', " + entry.Year + ", '" + entry.EntryType + "', " + entry.Amount);
						if (entry.FiscalYearEndingDate.Year == 2007 || entry.FiscalYearEndingDate.Year == 2008 || entry.FiscalYearEndingDate.Year == 2009)
						{
							if (entry.EntryType == "Levy")
							{
								stream.WriteLine("insert into TeaData select " + teaEntryCount++ + ", " + entry.SchoolDistrict.Id + ", '" + entry.FiscalYearEndingDate.ToShortDateString() + "', " + (1+entry.Year) + ", 'Total " + entry.EntryType + "', " + entry.Amount);
							}
						}
						distinctTypes.Add(entry.EntryType);
					}
					stream.Flush();
				}
			}
			using (var stream = new StreamWriter(File.OpenWrite(@"c:\temp\tea\school_districts.sql")))
			{
				foreach (var entry in _districtsByNumber.Values)
				{
					stream.WriteLine("insert into SchoolDistrict select " + entry.Id + ", '" + entry.Number + "', '" + entry.Name.EscapeSqlSpecials() + "', " + entry.County_Id);
				}
			}
			foreach (var distinctType in distinctTypes.OrderBy(x => x))
			{
				Console.WriteLine(distinctType);
			}
		}

		private static int AddCentury(string twoDigitYear, int reportYear)
		{
			if (twoDigitYear.Length == 0)
			{
				return reportYear;
			}
			var yy = Convert.ToInt32(twoDigitYear);
			if (yy > 100)
			{
				return yy;
			}
			if (yy < 50)
			{
				return 2000 + yy;
			}
			return 1900 + yy;
		}

		private static int ConvertToAmount(string input)
		{
			if (input.Length == 0)
			{
				return 0;
			}
			return Convert.ToInt32(input);
		}

        private void LoadCounties()
		{
			var counties = new CommaDelimitedDataConverter().Convert(File.ReadAllLines(@"C:\temp\tea\counties.csv"), true).ToList();
			var dictionary = new Dictionary<string, int>();
			foreach (var county in counties)
			{
				var name = county["Name"];
				var id = county["Id"];
				dictionary.Add(name + " County", Convert.ToInt32(id));
				dictionary.Add(name, Convert.ToInt32(id));
			}
			_countiesByName = dictionary;
		}

		private List<TeaEntry> LoadDataForYear(int year)
		{
			var data = new CommaDelimitedDataConverter().Convert(File.ReadAllLines(@"C:\temp\tea\" + year + ".csv"), true).ToList();
			var entries = new List<TeaEntry>();
			var lineNumber = 1;
			foreach (var record in data)
			{
				var schoolDistrictNumber = record["Number"];
				if (!_districtsByNumber.TryGetValue(schoolDistrictNumber, out var schoolDistrict))
				{
					schoolDistrict = new SchoolDistrict
						                 {
							                 Name = record["School District Name"],
							                 Number = schoolDistrictNumber,
							                 Id = (_districtsByNumber.Values.Any() ? _districtsByNumber.Values.Max(x => x.Id) : 0) + 1
						                 };
					_districtsByNumber.Add(schoolDistrictNumber, schoolDistrict);
				}
				if (schoolDistrict.County_Id == 0 && record.TryGetValue("County", out var county))
				{
                    if (!_countiesByName.TryGetValue(county, out var countyId))
					{
						county = county.Replace(" County", "").Trim().Replace(" ", "");
						countyId = _countiesByName[county];
					}
					schoolDistrict.County_Id = countyId;
				}
				var yearEndingText = record["FY Ending"];
				if (string.IsNullOrEmpty(yearEndingText))
				{
					continue;
				}
				var fiscalYearEndingDate = yearEndingText.GetDate();

				foreach (var key in record.Keys)
				{
					if (key.Contains("Check") || key.Contains("Sum") || !new[] { "BB", "MC", "ADJ", "DSC", "EB", "Levy" }.Any(key.Contains))
					{
						continue;
					}
					var teaEntry = new TeaEntry();
					try
					{
						teaEntry.SchoolDistrict = schoolDistrict;
						teaEntry.FiscalYearEndingDate = fiscalYearEndingDate;
						teaEntry.EntryType = new string(key.Replace("PY", "").Replace("- TEA", "").Replace("  ", " ").Trim().Where(x => !char.IsDigit(x)).ToArray()).Trim();
						teaEntry.Year = AddCentury(new string(key.Where(char.IsDigit).ToArray()), fiscalYearEndingDate.Year);
						teaEntry.Amount = ConvertToAmount(record[key].Replace(",", ""));
						entries.Add(teaEntry);
					}
					catch (Exception exception)
					{
						Console.WriteLine("file " + year + " line " + lineNumber + " " + key + " = '" + record[key] + "' -- " + exception.Message);
					}
				}
				lineNumber++;
			}

			return entries;
		}
	}

	internal class TeaEntry
	{
		public int Amount { get; set; }
		public string EntryType { get; set; }
		public DateTime FiscalYearEndingDate { get; set; }
		public SchoolDistrict SchoolDistrict { get; set; }
		public int Year { get; set; }
	}

	internal class SchoolDistrict
	{
		public int County_Id { get; set; }
		public int Id { get; set; }
		public string Name { get; set; }
		public string Number { get; set; }
	}
}