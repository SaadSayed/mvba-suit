namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadNotification
    {
        public string Message { get; set; }
        public string Subject { get; set; }

        public MultiSelectModel Users { get; set; } = new MultiSelectModel();
    }
}