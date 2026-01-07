using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class MassMailOptionsReportTemplateData : IXpertdocTemplateData
	{
		public DateTime CurrentDateTime { get; set; }
		public string OperatorName { get; set; }
		[CanBeNull]
        public string ReportComments { get; set; }
		public string RunType { get; set; }
		public bool AggregateTaxDueByOwner { get; set; }
		public string HalfPayType { get; set; }
		public string QuarterPayType { get; set; }
		public string BatchLabel { get; set; }
        public bool HasBatchLabel => !string.IsNullOrEmpty(BatchLabel);
        public bool HaveLetterDate => !string.IsNullOrEmpty(LetterDate);
        public bool HaveCutOffDate => !string.IsNullOrEmpty(CutOffDate);
        public bool HaveDeadlineDate => !string.IsNullOrEmpty(DeadlineDate);
        public bool HaveTaxCodeYear => !string.IsNullOrEmpty(TaxCodeYear);
        public bool HaveTaxCodeDate => !string.IsNullOrEmpty(TaxCodeDate);
        public bool HaveComments => !string.IsNullOrEmpty(WorkOrderComments);
        public bool HavePropertyTypes => !string.IsNullOrEmpty(PropertyTypes);
		public string PropertyTypes { get; set; }
        public bool HaveHolds => !string.IsNullOrEmpty(Holds);
		public string Holds { get; set; }
        public bool HaveTaxRange => !string.IsNullOrEmpty(TaxRange);
		public string TaxRange { get; set; }
		public string SpecificYearOption { get; set; }
		public DataLoadEvent DataLoadEvent { get; set; }
        public bool HaveReportComments => !string.IsNullOrEmpty(ReportComments);
        public bool HaveSelectedSubjurisdictions => SelectedSubjurisdictions.Any();

        public string Client { get; set; }
		public string TemplateName { get; set; }
		public List<SubjurisdictionModel> SelectedSubjurisdictions { get; set; }
		public List<MassMailLetterSummary> SubjurisdictionIdToLetterDetails { get; set; }
		public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string AmountType { get; set; }
		public string Returns { get; set; }
		public Option_IncludeExclude InvalidNames { get; set; }
		public Option_IncludeExcludeOnly Bankruptcies { get; set; }
		public Option_IncludeExcludeOnly Suits { get; set; }
		public Option_IncludeExcludeOnly Judgments { get; set; }
		public Option_IncludeExcludeOnly HalfPays { get; set; }
		public Option_IncludeExcludeOnly QuarterPays { get; set; }
		public Option_IncludeExcludeOnly InsolventTaxRecords { get; set; }
		public Option_IncludeExclude CanceledTaxRecords { get; set; }
		public Option_IncludeExclude PaidTaxRecords { get; set; }
		public Option_IncludeExclude NonDelinquent { get; set; }
		public IList<MassMailPropertyAccount> PropertyAccounts { get; set; }
        public bool HavePropertyAccounts => HasBatchLabel && PropertyAccounts.Any();
        public bool HaveWorkOrderNumber => !string.IsNullOrEmpty(WorkOrderNumber);
        public string WorkOrderNumber { get; set; }
        public string WorkOrderComments { get; set; }
        public string CalculationMonth { get; set; }
        public string CalculationYear { get; set; }
        public string NumberOfMonths { get; set; }
        public string LetterDate { get; set; }
        public string CutOffDate { get; set; }
        public string DeadlineDate { get; set; }
        public string TaxCodeYear { get; set; }
        public string TaxCodeDate { get; set; }
        public string IncludeCorrectionNotice { get; set; }
        public string TotalLetterCount { get; set; }
        public string TotalEnvelopeCount { get; set; }
    }
}