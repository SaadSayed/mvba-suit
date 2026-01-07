using System;
using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticRequest
	{
        public bool AllSubjurisdictions => Subjurisdictions.Count == 0 || Subjurisdictions.Count == Jurisdiction.Subjurisdictions.Count;
		public IList<DocumentType> BankruptcyDocumentTypes { get; set; } = new List<DocumentType>();
        public IList<string> BankruptcyStatusDescriptions { get; set; } = new List<string>();
        public DateTime? CreateDateFrom { get; set; }
		public DateTime? CreateDateTo { get; set; }
		public DateTime? EventDateFrom { get; set; }
		public DateTime? EventDateTo { get; set; }
		public HashSet<County> SuitFilingCounties { get; set; } = new HashSet<County>();
        public bool IncludeDetails { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool IncludeHistory { get; set; }
//		[NotNull]
		public Jurisdiction Jurisdiction { get; set; }
		public StatisticReportGranularityType StatisticReportGranularityType { get; set; }
		public StatisticReportSystemType StatisticReportSystemType { get; set; }
		public StatisticReportTypeGranularity StatisticReportTypeGranularity { get; set; }
		public IReadOnlyList<StatisticReportType> StatisticReportTypes { get; set; } = new List<StatisticReportType>();
        public IList<Subjurisdiction> Subjurisdictions { get; } = new List<Subjurisdiction>();
        public List<DocumentType> SuitDocumentTypes { get; set; } = new List<DocumentType>();
        public IList<DocumentType> SuitLetterTypes { get; set; } = new List<DocumentType>();
        public IList<SuitCaseEventType> SuitStatusTypes { get; set; } = new List<SuitCaseEventType>();
        public List<RavenLetterTemplate> LetterTemplates { get; set; }
		public IList<SuitType> SuitTypes { get; set; } = new List<SuitType>();
    }
}