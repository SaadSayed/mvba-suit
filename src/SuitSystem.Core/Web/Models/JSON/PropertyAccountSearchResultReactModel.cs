using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class PropertyAccountSearchResultReactModel
    {
        [TsNotNull, NotNull]
        public string EnterprisePropertyAccountId { get; set; } = "";
        [TsNotNull, NotNull]
        public string GeoNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string OwnerKey { get; set; } = "";
        [TsNotNull, NotNull]
        public string PropertyDescription { get; set; } = "";
        [TsNotNull, NotNull]
        public string Address { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Subjurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> Holds { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> ExistingCases { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public string CauseNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string BankruptcyCaseNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string LastWorksheet { get; set; } = "";
        [TsNotNull, NotNull]
        public string LastUserComment { get; set; } = "";
        [TsNotNull, NotNull]
        public string ReturnDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string YearsDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string JudgmentDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string DateFiled { get; set; } = "";
        [TsNotNull, NotNull]
        public string LastAction { get; set; } = "";
        [TsNotNull, NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string OwnerName { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string DataLoadDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string DataLoadFileName { get; set; } = "";
    }
}