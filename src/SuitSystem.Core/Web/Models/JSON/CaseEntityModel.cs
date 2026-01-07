using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseEntityModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<LabelValueAngularModel> Descriptions { get; set; } = new List<LabelValueAngularModel>();
    }
}