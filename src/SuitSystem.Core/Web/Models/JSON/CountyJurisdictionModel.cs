using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CountyJurisdictionModel : IHaveAlert
    {
        public int Id { get; set; }
        public IList<JurisdictionListItemAngularModel> Jurisdictions { get; set; } = new List<JurisdictionListItemAngularModel>();
        public string JurisdictionName { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}