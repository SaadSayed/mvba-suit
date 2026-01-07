using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyClaimAngularModel
    {
        public string BankruptcyCaseEventDetails { get; set; }
        public string BankruptcyPropertyAccountNumber { get; set; }
        public string BaseTax { get; set; }
        public string ClaimCreateDate { get; set; }
        public string Claimant { get; set; }
        public string TotalDue { get; set; }
        public string YearsDue { get; set; }
        public string EstimatedYears { get; set; }
    }

    [ExportTsInterface]
    public class BankruptcyClaimReactModel
    {
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string YearsDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string EstimatedYears { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel BankruptcyPropertyAccount { get; set; } = new KeyAndDescriptionReactModel("","");
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public BankruptcyClaimsEventHistoryReactModel Event { get; set; } = new BankruptcyClaimsEventHistoryReactModel();
    }
}