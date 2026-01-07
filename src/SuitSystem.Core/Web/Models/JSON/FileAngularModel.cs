using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FileAngularModel
    {
        public string FileType { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public bool Stamped { get; set; }
        public string LastUpdatedBy { get; set; }
        public string LastUpdatedAt { get; set; }
        public string FileDescription { get; set; }
        public KeyValue FileTypeSelectedValue { get; set; }
        public bool Edit { get; set; }
    }
}