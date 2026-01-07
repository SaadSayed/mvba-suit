using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ClaimantTractAngularModel : IHaveAlert
    {
        public List<int> Claimants { get; set; } = new List<int>();
        public List<string> ClaimTypes { get; set; } = new List<string>();
        public List<ClaimantTractTractAngularModel> Tracts { get; set; } = new List<ClaimantTractTractAngularModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}