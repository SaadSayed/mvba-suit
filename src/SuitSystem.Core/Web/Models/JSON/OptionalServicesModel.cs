using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class OptionalServicesModel : IHaveAlert
    {
        public string CaseId { get; set; }
        public KeyValue LegalDocument { get; set; }
        public string CourtCode { get; set; }
        public List<SimpleEFileTexasCodeModel> OptionalServices { get; set; } = new List<SimpleEFileTexasCodeModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}