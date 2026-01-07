using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportSystemGranularityType : NamedConstant<StatisticReportSystemGranularityType>
	{
		public static readonly StatisticReportSystemGranularityType BankruptcyDocumentDetails = new StatisticReportSystemGranularityType("bankruptcydocumentdetails", "Bankruptcy Document Details", StatisticAggregationType.BankruptcySumStatistics, WriteBankruptcyDocumentDetailedStatistics);
		public static readonly StatisticReportSystemGranularityType BankruptcyStatusDetails = new StatisticReportSystemGranularityType("bankruptcystatusdetails", "Bankruptcy Status Details", StatisticAggregationType.BankruptcySumStatistics, WriteBankruptcyStatusDetailedStatistics);
		public static readonly StatisticReportSystemGranularityType BankruptcySummary = new StatisticReportSystemGranularityType("bankruptcysummary", "Bankruptcy Summary", StatisticAggregationType.BankruptcySumStatistics, WriteBankruptcySummaryStatistics);
		[DefaultKey]
		public static readonly StatisticReportSystemGranularityType SuitDetails = new StatisticReportSystemGranularityType("suitdetails", "Suit Details", StatisticAggregationType.None, WriteSuitDetailedStatistics);
		public static readonly StatisticReportSystemGranularityType SuitSummary = new StatisticReportSystemGranularityType("suitsummary", "Suit Summary", StatisticAggregationType.SuitSumStatistics, WriteSuitSummaryStatistics);

		public static readonly StatisticReportSystemGranularityType MassMailDetails = new StatisticReportSystemGranularityType("massmaildetails", "Mass Mail Details", StatisticAggregationType.None, null);
		public static readonly StatisticReportSystemGranularityType MassMailSummary = new StatisticReportSystemGranularityType("massmailsummary", "Mass Mail Summary", StatisticAggregationType.None, null);

		private readonly Action<TextWriter, IEnumerable<StatisticDto>, IDictionary<string, string>, IDictionary<string, string>, IDictionary<string, string>, IReadOnlyList<StatisticReportType>, bool> _statisticWriter;

		private StatisticReportSystemGranularityType(string key, string description, StatisticAggregationType statisticAggregationType, Action<TextWriter, IEnumerable<StatisticDto>, IDictionary<string, string>, IDictionary<string, string>, IDictionary<string, string>, IReadOnlyList<StatisticReportType>, bool> statisticWriter)
		{
			Description = description;
			StatisticAggregationType = statisticAggregationType;
			_statisticWriter = statisticWriter;
			Add(key, this);
		}

		public string Description { get; }
		public StatisticAggregationType StatisticAggregationType { get; }

		private static void WriteBankruptcyDocumentDetailedStatistics(TextWriter textWriter,
			IEnumerable<StatisticDto> results,
			IDictionary<string, string> jurisdictionNameLookup,
			IDictionary<string, string> jurisdictionCountyNameLookup,
			IDictionary<string, string> subjurisdictionNameLookup,
			IReadOnlyList<StatisticReportType> statisticReportTypes,
			bool includeHeader = true)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",{4},{5},\"{6}\",${7},${8}";
			var wroteSection = false;

            foreach (var statistic in results)
			{
				if (statistic.IsHeading)
				{
					WriteHeader();
					continue;
				}
				var description = statistic.BankruptcyCaseEventStatusChangeDescription ?? statistic.CaseEventType.GetCaseEventDescription(statistic.DocumentType, statistic.LetterType, statistic.SuitType, statistic.JudgmentType);
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					description,
					(statistic.EventDate?.Date ?? statistic.CreateDate).ToShortDateString(),
					statistic.CreateDate.ToShortDateString(),
					statistic.CaseControlNumber,
					statistic.BaseTax,
					statistic.TotalDue
					);
			}
			if (wroteSection)
			{
				// wrote something
				textWriter.WriteLine(format.Where(x => x == ',').ToArray());
			}

            return;

            void WriteHeader()
            {
                if (!includeHeader)
                {
                    return;
                }

                if (wroteSection)
                {
                    textWriter.WriteLine(format.Where(y => y == ',').ToArray());
                }

                wroteSection = true;
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,Document,\"Event Date\",\"Create Date\",\"Case Number\",\"Base Tax\",\"Total Claimed\"");
            }
        }

		private static void WriteBankruptcyStatusDetailedStatistics(TextWriter textWriter,
			IEnumerable<StatisticDto> results,
			IDictionary<string, string> jurisdictionNameLookup,
			IDictionary<string, string> jurisdictionCountyNameLookup,
			IDictionary<string, string> subjurisdictionNameLookup,
			IReadOnlyList<StatisticReportType> statisticReportTypes,
			bool includeHeader = true)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",{5},{6},\"{7}\",\"{8}\",${9},${10}";
			var wroteSection = false;

            foreach (var statistic in results)
			{
				if (statistic.IsHeading)
				{
					WriteHeader();
					continue;
				}
				var description = statistic.BankruptcyCaseEventStatusChangeDescription ?? statistic.CaseEventType.GetCaseEventDescription(statistic.DocumentType, statistic.LetterType, statistic.SuitType, statistic.JudgmentType);
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					description,
					statistic.BankruptcyCurrentStatusDescription,
					(statistic.EventDate?.Date ?? statistic.CreateDate).ToShortDateString(),
					statistic.CreateDate.ToShortDateString(),
					statistic.CaseControlNumber,
					statistic.AccountNumber,
					statistic.BaseTax,
					statistic.TotalDue
					);
			}
			if (wroteSection)
			{
				// wrote something
				textWriter.WriteLine(format.Where(x => x == ',').ToArray());
			}

            return;

            void WriteHeader()
            {
                if (!includeHeader)
                {
                    return;
                }

                if (wroteSection)
                {
                    textWriter.WriteLine(format.Where(y => y == ',').ToArray());
                }

                wroteSection = true;
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,Statistic Status,\"Current Status\",\"Event Date\",\"Create Date\",\"Case Number\",\"Account Number\",\"Base Tax\",\"Total Claimed\"");
            }
        }

		private static void WriteBankruptcySummaryStatistics(TextWriter textWriter,
			IEnumerable<StatisticDto> results,
			IDictionary<string, string> jurisdictionNameLookup,
			IDictionary<string, string> jurisdictionCountyNameLookup,
			IDictionary<string, string> subjurisdictionNameLookup,
			IReadOnlyList<StatisticReportType> statisticReportTypes,
			bool includeHeader = true)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",{3},{4},{5},${6},${7}";
			var wroteSection = false;

            foreach (var statistic in results)
			{
				if (statistic.IsHeading)
				{
					WriteHeader(statistic.Section);
					continue;
				}
				var description = statistic.BankruptcyCaseEventStatusChangeDescription ?? statistic.CaseEventType.GetCaseEventDescription(statistic.DocumentType, statistic.LetterType, statistic.SuitType, statistic.JudgmentType);
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					description,
					statistic.NumberOfItems,
					statistic.NumberOfAccounts,
					statistic.BaseTax,
					statistic.TotalDue
					);
			}
			if (wroteSection)
			{
				// wrote something
				textWriter.WriteLine(format.Where(x => x == ',').ToArray());
			}

            return;

            void WriteHeader(StatisticReportSection section)
            {
                if (!includeHeader)
                {
                    return;
                }

                if (wroteSection)
                {
                    textWriter.WriteLine(format.Where(y => y == ',').ToArray());
                }

                wroteSection = true;
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,{0},Bankruptcies,Properties,\"Base Tax\",\"Total Claimed\"",
                    section.Description);
            }
        }

		public static void WriteResaleStatistics(TextWriter textWriter,
			IEnumerable<SaleStatisticDto> results,
			Dictionary<string, string> jurisdictionNameLookup,
			Dictionary<string, string> jurisdictionCountyNameLookup,
			Dictionary<string, string> subjurisdictionNameLookup)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",{4},{5},{6},{7},{8},${9},${10},${11}";
			var emptyLine = new string(format.Where(x => x == ',').ToArray());
			var includeHeader = true;

            foreach (var statistic in results)
			{
				WriteHeader();

				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					statistic.DateOfSale.ToShortDateString(),
					statistic.NumberOfPropertiesPosted,
					statistic.NumberOfPropertiesWithdrawn,
					statistic.NumberOfPropertiesSold,
					"N/A",
					statistic.NumberOfPropertiesStillPending,
					statistic.BaseTax,
					statistic.TotalDue,
					statistic.PurchasePrice
					);
			}
			if (!includeHeader)
			{
				// wrote something
				textWriter.WriteLine(emptyLine);
			}

            return;

            void WriteHeader()
            {
                if (!includeHeader)
                {
                    return;
                }

                includeHeader = false;
                textWriter.WriteLine("Resales" + emptyLine);
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,\"Event Date\",Posted,Withdrawn,Sold,\"Bid in Trust\",Pending,\"Base Tax\",\"Total Due\",\"Purchase Price\"");
            }
        }

		public static void WriteSaleStatistics(TextWriter textWriter, IEnumerable<SaleStatisticDto> results, Dictionary<string, string> jurisdictionNameLookup, Dictionary<string, string> jurisdictionCountyNameLookup, Dictionary<string, string> subjurisdictionNameLookup)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",{4},{5},{6},{7},{8},${9},${10},${11}";
			var emptyLine = new string(format.Where(x => x == ',').ToArray());
			var includeHeader = true;

            foreach (var statistic in results)
			{
				WriteHeader();
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					statistic.DateOfSale.ToShortDateString(),
					statistic.NumberOfPropertiesPosted,
					statistic.NumberOfPropertiesWithdrawn,
					statistic.NumberOfPropertiesSold,
					statistic.NumberOfPropertiesBidInTrust,
					statistic.NumberOfPropertiesStillPending,
					statistic.BaseTax,
					statistic.TotalDue,
					statistic.PurchasePrice
					);
			}
			if (!includeHeader)
			{
				// wrote something
				textWriter.WriteLine(emptyLine);
			}

            return;

            void WriteHeader()
            {
                if (!includeHeader)
                {
                    return;
                }

                includeHeader = false;
                textWriter.WriteLine("Sales" + emptyLine);
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,\"Event Date\",Posted,Withdrawn,Sold,\"Bid in Trust\",Pending,\"Base Tax\",\"Total Due\",\"Purchase Price\"");
            }
        }

		public void WriteStatistics(TextWriter textWriter, IEnumerable<StatisticDto> results, IDictionary<string, string> jurisdictionNameLookup, Dictionary<string, string> jurisdictionCountyNameLookup, IDictionary<string, string> subjurisdictionNameLookup, IReadOnlyList<StatisticReportType> statisticReportTypes, bool includeHeader = true)
		{
			_statisticWriter(textWriter, results, jurisdictionNameLookup, jurisdictionCountyNameLookup, subjurisdictionNameLookup, statisticReportTypes, includeHeader);
			textWriter.Flush();
		}

		private static void WriteSuitDetailedStatistics(TextWriter textWriter,
			IEnumerable<StatisticDto> results,
			IDictionary<string, string> jurisdictionNameLookup,
			IDictionary<string, string> jurisdictionCountyNameLookup,
			IDictionary<string, string> subjurisdictionNameLookup,
			IReadOnlyList<StatisticReportType> statisticReportTypes,
			bool includeHeader = true)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",{4},{5},{6},{7},\"{8}\",{9},{10},{11},${12},${13}";
			var wroteSection = false;

            foreach (var statistic in results)
			{
				if (statistic.IsHeading)
				{
					WriteHeader(statistic.Section);
					continue;
				}
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					statistic.SuitFilingCounty?.Name,
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					statistic.CaseEventType.GetCaseEventDescription(statistic.DocumentType, statistic.LetterType, statistic.SuitType, statistic.JudgmentType),
					(statistic.EventDate?.Date ?? statistic.CreateDate).ToShortDateString(),
					statistic.CreateDate.ToShortDateString(),
					statistic.CaseControlNumber,
					statistic.CauseNumber,
					statistic.NumberOfItems,
					statistic.NumberOfDefendants,
					statistic.NumberOfAccounts,
					statistic.BaseTax,
					statistic.TotalDue
					);
			}
			if (wroteSection)
			{
				// wrote something
				textWriter.WriteLine(format.Where(x => x == ',').ToArray());
			}

            return;

            void WriteHeader(StatisticReportSection section)
            {
                if (!includeHeader)
                {
                    return;
                }

                if (wroteSection)
                {
                    textWriter.WriteLine(format.Where(y => y == ',').ToArray());
                }

                wroteSection = true;
                textWriter.WriteLine("Primary County,Filing County,Jurisdiction,Subjurisdiction,Statistic - {0},Event Date,Create Date,Case Control Number,Cause Number,{1},{2},Properties,Base Tax,Total Due", section.SuitStatisticColumnLabel, section.SuitItemColumnLabel, section.SuitDefendantColumnLabel);
            }
        }

		private static void WriteSuitSummaryStatistics(TextWriter textWriter,
			IEnumerable<StatisticDto> results,
			IDictionary<string, string> jurisdictionNameLookup,
			IDictionary<string, string> jurisdictionCountyNameLookup,
			IDictionary<string, string> subjurisdictionNameLookup,
			IReadOnlyList<StatisticReportType> statisticReportTypes,
			bool includeHeader = true)
		{
			const string format = "\"{0}\",\"{1}\",\"{2}\",{3},{4},{5},{6},${7},${8}";
			var wroteSection = false;

            foreach (var statistic in results)
			{
				if (statistic.IsHeading)
				{
					WriteHeader(statistic.Section);
					continue;
				}
				textWriter.WriteLine(format,
					jurisdictionCountyNameLookup[statistic.JurisdictionCode],
					jurisdictionNameLookup[statistic.JurisdictionCode],
					statistic.SubjurisdictionCode is null ? "" : subjurisdictionNameLookup[statistic.JurisdictionCode + "|" + statistic.SubjurisdictionCode],
					statistic.CaseEventType.GetCaseEventDescription(statistic.DocumentType, statistic.LetterType, statistic.SuitType, statistic.JudgmentType, true),
					statistic.NumberOfItems,
					statistic.NumberOfDefendants,
					statistic.NumberOfAccounts,
					statistic.BaseTax,
					statistic.TotalDue
					);
			}
			if (wroteSection)
			{
				// wrote something
				textWriter.WriteLine(format.Where(x => x == ',').ToArray());
			}

            return;

            void WriteHeader(StatisticReportSection section)
            {
                if (!includeHeader)
                {
                    return;
                }

                if (wroteSection)
                {
                    textWriter.WriteLine(format.Where(y => y == ',').ToArray());
                }

                wroteSection = true;
                textWriter.WriteLine("Primary County,Jurisdiction,Subjurisdiction,Statistic - {0},{1},{2},Properties,Base Tax,Total Due",
                    section.SuitStatisticColumnLabel,
                    section.SuitItemColumnLabel,
                    section.SuitDefendantColumnLabel);
            }
        }
	}
}