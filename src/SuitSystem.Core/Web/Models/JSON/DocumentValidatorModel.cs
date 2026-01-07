using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentValidatorModel : IHaveAlert
    {
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public List<int> SelectedItemIds { get; set; } = new List<int>();

        public Alert Alert { get; set; } = Alert.Success("");
    }
}