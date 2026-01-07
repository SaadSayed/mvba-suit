namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ChangeHistory
    {
        public string ControlNumber { get; set; }
        public string EventDate { get; set; }
        public string Description { get; set; }
        public string ByUserName { get; set; }
    }
}