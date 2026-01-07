using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SplitTractListAngularModel : IHaveAlert
    {
        public SplitTractListAngularModel(List<TractPropertyAccountListItemAngularModel> items)
        {
            Items = items;
        }

        public SplitTractListAngularModel()
        {
            Items = new List<TractPropertyAccountListItemAngularModel>();
        }

        public List<TractPropertyAccountListItemAngularModel> Items { get; set; }
        public bool IsDeactivated { get; set; }
        public int TractNumber { get; set; }
        public string AccountNumber { get; set; }
        public bool IsBankruptcy { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}