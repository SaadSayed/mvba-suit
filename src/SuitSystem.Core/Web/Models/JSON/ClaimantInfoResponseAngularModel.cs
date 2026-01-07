using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ClaimantInfoResponseAngularModel : IHaveAlert
    {
        public List<KeyValue> JurisdictionsForCounty { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}