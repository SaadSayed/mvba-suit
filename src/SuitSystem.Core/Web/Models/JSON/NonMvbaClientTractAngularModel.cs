using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NonMvbaClientTractAngularModel : IHaveAlert, IHaveValidation
    {
        [RequiresNonNullValueForPersistence]
        public DropDownListModel AddParty { get; set; } = new DropDownListModel();
        public string AddTaxYears { get; set; }
        public decimal? AddTotalDue { get; set; }
        public bool AddAmountNotProvided { get; set; }
        public bool AddNoTaxesDue { get; set; }
        public int TractId { get; set; }
        public IList<NonMvbaClientTractListItemModel> NonMvbaTractClients { get; set; } = new List<NonMvbaClientTractListItemModel>();
        public bool HasNonMvbaClients { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}