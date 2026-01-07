using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyPropertyAccountReactModel
    {
        [TsNotNull, NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string GeoNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        public bool IsActive { get; set; }
        public bool ShowMOIS { get; set; }
        [TsNotNull, NotNull]
        public string PropertyDescription { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<BankruptcyTaxRecordReactModel> TaxRecords { get; set; } = new List<BankruptcyTaxRecordReactModel>();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel PropertyType { get; set; } = new KeyAndDescriptionReactModel(PropertyAccountType.GetDefault());
        public bool IsTractActive { get; set; }
        [TsNotNull, NotNull]
        public string TractId { get; set; } = "";
        [TsNotNull, NotNull]
        public string EnterprisePropertyAccountId { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public ReactUsAddressModel SitusAddress { get; set; } = new ReactUsAddressModel();
    }
}