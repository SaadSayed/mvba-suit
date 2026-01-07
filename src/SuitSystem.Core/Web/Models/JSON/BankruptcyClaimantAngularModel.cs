using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyClaimantAngularModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public string JurisdictionName { get; set; }
        public List<KeyValue> Jurisdictions { get; set; } = new List<KeyValue>();
        public MultiSelectModel County { get; set; } = new MultiSelectModel();
        public bool IsFullClaimant { get; set; }
        public SemanticDropDownListModel ClientNoticeStatus { get; set; } = new SemanticDropDownListModel();
        public int Id { get; set; }
        public int BankruptcyCaseId { get; set; }
        public List<BankruptcyClaimsEventHistoryAngularModel> BankruptcyEvents { get; set; }
        public List<BankruptcyClaimAngularModel> BankruptcyClaims { get; set; }
        public string Comment { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}