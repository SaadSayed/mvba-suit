using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ArchiveDataloadsModel : IHaveAlert
    {
        public IList<FileModel> Items { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}