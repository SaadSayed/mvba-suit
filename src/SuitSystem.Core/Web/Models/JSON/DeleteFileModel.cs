using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DeleteFileModel
    {
        public List<string> Files { get; set; } = new List<string>();
        public string EntityType { get; set; }
        public int Id { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DeleteEntityFileModel
    {
        public List<EntityFileModel> Files { get; set; } = new List<EntityFileModel>();
        public int Id { get; set; }
        public string Key { get; set; }
    }
}