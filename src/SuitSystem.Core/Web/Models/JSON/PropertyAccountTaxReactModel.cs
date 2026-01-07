using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class PropertyAccountTaxReactModel
    {
        [NotNull]
        public string AccountNumber { get; set; } = "";
        [NotNull]
        public string DataLoadDate { get; set; } = "";
        [NotNull]
        public string LastUpdateDate { get; set; } = "";
        [NotNull]
        public string EnterpriseAccountNumber { get; set; } = "";
        [NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [NotNull]
        public string EnterprisePropertyAccountId { get; set; } = "";
        [NotNull]
        public string Id { get; set; } = "";
        [NotNull]
        public IList<TaxRecordTaxReactModel> TaxRecords { get; set; } = new List<TaxRecordTaxReactModel>();
        [NotNull]
        public AlertMessage Message { get; set; } = new AlertMessage();
    }
    [ExportTsInterface]
    public class PropertyAccountTaxDisplayReactModel
    {
        [TsNotNull,NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string DataLoadDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string EnterpriseAccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<TaxRecordTaxDisplayReactModel> TaxRecords { get; set; } = new List<TaxRecordTaxDisplayReactModel>();
        [TsNotNull, NotNull]
        public AlertMessage Message { get; set; } = new AlertMessage();
    }
}