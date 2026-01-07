using System.Collections.Generic;

using SuitSystem.Core.Web.ActionFilters.LastActions;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CheckBoxListFormData : IHaveSaleTractAfterActionFieldsWithReason
    {
        public string Key { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");

        public IList<string> ItemIds { get; set; } = new List<string>();
        public string Id { get; set; }
        public string Reason { get; set; }
    }
}