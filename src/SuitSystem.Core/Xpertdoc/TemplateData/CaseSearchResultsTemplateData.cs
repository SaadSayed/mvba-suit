using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class CaseSearchFormData
	{
        [CanBeNull]
        public string CaseStatus { get; set; }
		public bool IsCitationSearch { get; set; }
        [CanBeNull]
        public string Counties { get; set; }
        [CanBeNull]
        public string Courts { get; set; }
		public string CreateDateRange { get; set; }
		public string FilingDateRange { get; set; }
		public bool HasJudgmentDate { get; set; }
		public string JudgmentDate { get; set; }
        [CanBeNull]
        public string JudgmentTypes { get; set; }
		public bool HasJurisdictions => !string.IsNullOrEmpty(Jurisdictions);
		public bool HasSuitTypes => !string.IsNullOrEmpty(SuitTypes);
		public bool HasCourts => !string.IsNullOrEmpty(Courts);
		public bool HasOutcomes => !string.IsNullOrEmpty(Outcomes);
		public bool HasSortBy => !string.IsNullOrEmpty(SortBy);
		public bool HasCounties => !string.IsNullOrEmpty(Counties);
		public bool HasFilingDateRange => !string.IsNullOrEmpty(FilingDateRange);
		public bool HasCreateDateRange => !string.IsNullOrEmpty(CreateDateRange);
        [CanBeNull]
        public string Jurisdictions { get; set; }
        [CanBeNull]
		public string SuitTypes { get; set; }
		public bool IsCaseListReport { get; set; }
		public bool ShouldBeDeleted { get; set; }
        [CanBeNull]
        public string Outcomes { get; set; }
		public string SortBy { get; set; }
		public bool IncludeAccountNumbers { get; set; }
		public string CitationDateRange { get; set; }
        [CanBeNull]
        public string ServiceTypes { get; set; }
	}

	[Serializable]
	public class DefendantListing
	{
        public int Id { get; set; }
		public string Name { get; set; }
		public string ServiceAddress { get; set; }
		public bool HasServiceAddress => !string.IsNullOrEmpty(ServiceAddress);
		public List<CitationListing> Citations { get; set; } = new List<CitationListing>();
    }

	[Serializable]
	public class CitationListing
	{
		public int Id { get; set; }
		public string Details { get; set; }
		public string Comment { get; set; }
		public bool HasComment => !string.IsNullOrEmpty(Comment);
	}

	[Serializable]
	public class CaseListing
	{
        public string CauseNumber { get; set; }
		public bool HasCauseNumber => !string.IsNullOrEmpty(CauseNumber);
		public bool HasCauseListControlNumber => !string.IsNullOrEmpty(CauseListControlNumber);
		public bool HasJudgmentTotalDue => !string.IsNullOrEmpty(JudgmentTotalDue);
		public bool HasDateFiled => !string.IsNullOrEmpty(DateFiled);
		public bool HasJudgmentDate => !string.IsNullOrEmpty(JudgmentDate);
		public bool HasBankruptcyNumber => !string.IsNullOrEmpty(BankruptcyNumber);
		public bool HasCaseAlert => !string.IsNullOrEmpty(CaseAlert);
		public string ControlNumber { get; set; }
		public int Id { get; set; }
		public string CreateDate { get; set; }
		public string DateFiled { get; set; }
		public string JudgmentDate { get; set; }
		public string CaseStatus { get; set; }
		public string BaseTax { get; set; }
		public string JudgmentTotalDue { get; set; }
		public string TotalDue { get; set; }
		public string BankruptcyNumber { get; set; }
		public List<DefendantListing> Defendants { get; set; } = new List<DefendantListing>();
        public string CaseAlert { get; set; }
		public string FilingCounty { get; set; }
		public string SuitType { get; set; }
		public bool Inactive { get; set; }
		public string CauseListControlNumber { get; set; }
		public string Styling { get; set; }
		public string AccountNumbers { get; set; }
	}

	[Serializable]
	public class CaseSearchDataResultsModel
	{
        public List<CaseListing> List { get; set; } = new List<CaseListing>();
        public string ReturnResultsMessage { get; set; }
	}

	[Serializable]
	public class CaseSearchResultsTemplateData : IXpertdocTemplateData
	{
        public CaseSearchDataResultsModel CaseSearchDataResults { get; set; } = new CaseSearchDataResultsModel();
        public CaseSearchFormData FormData { get; set; } = new CaseSearchFormData();
        public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public DateTime CurrentDate { get; set; }
		public string RequestedByUser { get; set; }
	}
}