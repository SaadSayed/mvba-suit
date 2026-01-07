using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MergeTractsListAngularModel : IHaveAlert
    {
        public MergeTractsListAngularModel(List<TractListItemAngularModel> items)
        {
            Items = items;
        }

        public MergeTractsListAngularModel()
        {
        }

        public List<TractListItemAngularModel> Items { get; set; }
        public bool IsDeactivated { get; set; }
        public bool IsBankruptcy { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}