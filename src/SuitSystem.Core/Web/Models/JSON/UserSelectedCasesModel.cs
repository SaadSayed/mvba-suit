using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class UserSelectedCasesModel : IHaveAlert
    {
        public IList<string> Cases { get; set; } = new List<string>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}