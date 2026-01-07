using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CheckBoxStringListFormData
    {
        public List<string> ItemIds { get; set; } = new List<string>();
        public string Id { get; set; }
        public string Reason { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}