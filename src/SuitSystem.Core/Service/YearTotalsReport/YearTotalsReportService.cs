using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

using BreakDownTotal = SuitSystem.Core.Service.BTotalsReport.BreakDownTotal;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;
using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Service.YearTotalsReport
{
    public class YearTotalsFormData : IHaveCreatedBy
    {
        public DateTime CalculationMonth { get; set; }
        public string ClientName { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? DataLoadFileDate { get; set; }
        public string InsolventType { get; set; }
        public List<string> SelectedSubjurisdictions { get; set; }
        public User CreatedBy { get; set; }
	    public string SelectedPropertyAccountTypes { get; set; }
    }

    public class YearTotalClient
    {
        public IList<BreakDownTotal> BreakDownTotals { get; set; }

        public string JurisdictionName { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string SubjurisdictionName { get; set; }

        public YearTotalDetail Total { get; set; } = new YearTotalDetail();
        public IList<YearTotalDetail> YearTotals { get; set; } = new List<YearTotalDetail>();
        public string SubjurisdictionKey { get; set; }
    }

    public class YearTotalDetail
    {
        public decimal TotalBaseTax { get; set; }
        public decimal CanceledBaseTax { get; set; }

        public int CanceledTaxRecordCount { get; set; }
        public bool IsTotal { get; set; }

        public int TotalTaxRecordCount { get; set; }

        public int OutstandingTaxRecordCount { get; set; }

        public int OutstandingPropertyCount { get; set; }
        public decimal OutstandingBaseTax { get; set; }

        public decimal PaidBaseTax { get; set; }

        public int PaidTaxRecordCount { get; set; }

        public decimal PaidOrCanceledBaseTaxPercentage { get; set; }

        public decimal PaidOrCanceledTaxRecordCountPercentage { get; set; }
        public int PropertyCount { get; set; }
        public string SubjurisdictionName { get; set; }

        public string TaxYear { get; set; }

        public decimal OutstandingBaseTaxPercentage { get; set; }
        public decimal OutstandingMineralBaseTax { get; set; }
        public int OutstandingMineralPropertyCount { get; set; }
        public decimal OutstandingPersonalBaseTax { get; set; }
        public int OutstandingPersonalPropertyCount { get; set; }
        public decimal OutstandingRealBaseTax { get; set; }
        public int OutstandingRealPropertyCount { get; set; }
    }

    public class ReportType : NamedConstant<ReportType>
    {
        public static readonly ReportType BTotals = new ReportType("BTOTALS", false, true, "BTotals");
        public static readonly ReportType YearTotals = new ReportType("YTOTALS", false, true, "YearTotals");

        private ReportType(string databaseKey, bool enableMassMailOptions, bool shouldReturnReportToUser, string templateClassName)
        {
            DatabaseKey = databaseKey;
            EnableMassMailOptions = enableMassMailOptions;
            ShouldReturnReportToUser = shouldReturnReportToUser;
            TemplateClassName = templateClassName;
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string DatabaseKey { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool EnableMassMailOptions { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool ShouldReturnReportToUser { get; }
        public string TemplateClassName { get; }
    }

    public class YearTotalsReportRequest
    {
        public Option_IncludeExcludeOnly InsolvencyFilterType { get; set; }
        public Jurisdiction Jurisdiction { get; set; }
        public IReadOnlyList<Subjurisdiction> SelectedSubjurisdictions { get; set; }
	    public IReadOnlyList<PropertyAccountType> SelectedPropertyAccountTypes { get; set; }
	    public bool OutputSubjurisdictions { get; set; }
        [CanBeNull]
	    public string DataloadKey { get; set; }
    }

    public interface ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId
    {
        List<TaxRecord> TaxRecords { get; set; }
        string EnterprisePropertyAccountId { get; }
        string PropertyType { get; }
    }

    public class TaxRecordsPropertyTypeAndEnterprisePropertyAccountId : ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId
    {
        public List<TaxRecord> TaxRecords { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string PropertyType { get; set; }
    }
}