namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentSelectionModel
    {
        [System.Diagnostics.DebuggerStepThrough]
        public DocumentSelectionModel(string key, string description)
        {
            Key = key;
            Description = description;
        }

        public string Key { get; set; }
        public string Description { get; set; }
        public bool Selected { get; set; }
        public bool Disabled { get; set; }
        public string DocumentCategory { get; set; }
    }
}