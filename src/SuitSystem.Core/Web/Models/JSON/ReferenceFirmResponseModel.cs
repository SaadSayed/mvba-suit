using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ReferenceFirmResponseModel : IReferenceFirmResponseModel
    {
        public string ControlNumber { get; set; }
        public bool Inactive { get; set; }

        public List<ReferenceFirmLocationResponseModel> Locations { get; set; } = new List<ReferenceFirmLocationResponseModel>();
        public string Name { get; set; }
    }
}