using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadListModel : IHaveAlert
    {
        public IList<DataloadListItemModel> Items { get; set; }
        public List<KeyValue> Jurisdictions { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}