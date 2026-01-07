using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyTractReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        [TsNotNull, NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string AssessedName { get; set; } = "";
        [TsNotNull, NotNull]
        public string PropertyDescription { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactUsAddressModel SitusAddress { get; set; } = new ReactUsAddressModel();
        public bool IsActive { get; set; }
        [TsNotNull, NotNull]
        public string DisplayOrderNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel PropertyType { get; set; } = new KeyAndDescriptionReactModel(PropertyAccountType.GetDefault());
        [TsNotNull, NotNull]
        public IList<string> PropertyAccounts { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public IList<string> BankruptcyClaims { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "0";
        [TsNotNull, NotNull]
        public string TotalTax { get; set; } = "0";
        [TsNotNull, NotNull]
        public string DateOfLastClaim { get; set; } = "NONE";
        [TsNotNull, NotNull]
        public string YearsDue { get; set; } = "";
        public IList<KeyAndDescriptionReactModel> Jurisdictions { get; set; }
        public bool HasClaims { get; set; }
    }
}