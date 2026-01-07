using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NonMvbaClientTractModel : IHaveMessage, IHaveAlert
    {
        public int Id { get; set; }
        public string PartyName { get; set; }
        public string TaxYear { get; set; }
        public decimal? TotalDue { get; set; }
        public int PartyId { get; set; }
        public int TractId { get; set; }
        public List<SuitCasePartyModel> Parties { get; set; } = new List<SuitCasePartyModel>();
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}