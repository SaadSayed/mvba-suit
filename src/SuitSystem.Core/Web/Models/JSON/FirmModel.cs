using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FirmModel : BaseJsonEditModel, IReferenceFirmResponseModel
    {
        public ReferenceFirmLocationEditModel AddLocation { get; set; } = new ReferenceFirmLocationEditModel();
        public List<ReferenceFirmLocationListItemModel> Locations { get; set; } = new List<ReferenceFirmLocationListItemModel>();
        public string ControlNumber { get; set; }
        public bool Inactive { get; set; }
        public string Name { get; set; }
    }
}