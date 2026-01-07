using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SubstantialListRequestModel : IHaveAlert
    {
        public SubstantialListRequestModel()
        {
            Jurisdiction = new DropDownListModel();
            Subjurisdiction = new MultiSelectModel();
            TaxCalculationMonth = new DropDownListModel();
            CaseActivity = new List<KeyValue>();
            TaxRecords = new List<KeyValue>();
            Holds = new List<KeyValue>();
            Insolvents = new KeyValue { Key = IncludeExcludeOnly.Include.Key, Value = IncludeExcludeOnly.Include.Description };
            PropertyTypes = new List<KeyValue>();
            Validation = new ValidationModel();
            AmountType = new SemanticDropDownListModel();
            FilterByHold = new DropDownListModel();
            FilterBySubjurisdiction = new DropDownListModel();
            FilterByPropertyType = new DropDownListModel();
            MustOweIn = new DropDownListModel();
            Alert = Alert.Success("");
            HalfPay = "include";
            QuarterPay = "include";
            AddHold = new AddHoldModel();
            AddReturn = new MarkReturnedModel();
            SuitTypes = IoCUtility.GetInstance<IMediator>().Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue(isSelected:x => x.Key == SuitType.Suit.Key).ToList();
        }

        public SemanticDropDownListModel AmountType { get; set; }
        public int? CannotOweAnyTaxesBefore { get; set; }
        public int? CannotOweAnyTaxesAfter { get; set; }
        public int? MostRecentTaxesMustBeAfter { get; set; }
        public int? RealPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? RealPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? PersonalPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? PersonalPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? OilPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? OilPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? OtherPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? OtherPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? UnknownPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? UnknownPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? MobileHomePropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? MobileHomePropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? TaxYearFrom { get; set; }
        public int? TaxYearTo { get; set; }
        public string DataLoadDate { get; set; }
        public bool ExcludeAccountsNotSubjectToAttorneyFees { get; set; }
        public bool ExcludeNonDelinquentAccounts { get; set; }
        public DropDownListModel FilterByHold { get; set; }
        public DropDownListModel FilterByPropertyType { get; set; }
        public DropDownListModel FilterBySubjurisdiction { get; set; }
        public List<KeyValue> Holds { get; set; }
        public bool IncludeZeroDueAccounts { get; set; }
        public bool IsPropertyOwnerSearch { get; set; }
        public DropDownListModel Jurisdiction { get; set; }
        public DropDownListModel MustOweIn { get; set; }
        public bool NewSearch { get; set; }
        public bool NotDelinquent { get; set; }
        public string OwnerAddress { get; set; }
        public string OwnerKey { get; set; }
        public string OwnerName { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PropertyAccountCount { get; set; }
        public int PropertyOwnerCount { get; set; }
        public List<KeyValue> PropertyTypes { get; set; }
        public decimal? RangeFrom { get; set; }
        public decimal? RangeTo { get; set; }
        public string ReportBy { get; set; }
        public string ReportByAccount { get; set; }
        public string ReportByOwner { get; set; }
        public bool SelectSubjurisdictions { get; set; }
        public string SortBy { get; set; }
        public string SortByAccountNumber { get; set; }
        public string SortByName { get; set; }
        public string SortByTotalDueDesc { get; set; }
        public MultiSelectModel Subjurisdiction { get; set; }
        public string SubjurisdictionList { get; set; }
        public ValidationModel Validation { get; set; }
        public string HalfPay { get; set; }
        public string QuarterPay { get; set; }
        public bool OnlyWeston { get; set; }
        public AddHoldModel AddHold { get; set; }
        public MarkReturnedModel AddReturn { get; set; }
        public List<KeyValue> SuitTypes { get; set; }
        public List<string> EnterprisePropertyAccountIds { get; set; }
        public KeyValue Insolvents { get; set; }
        public List<KeyValue> CaseActivity { get; set; }
        public List<KeyValue> TaxRecords { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}