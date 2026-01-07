namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EventRequestModel
    {
        public int EntityId { get; set; }
        public string EventKey { get; set; }
        public string DocumentTypeKey { get; set; }
        public int Id { get; set; }
        public string Comment { get; set; }
    }
}