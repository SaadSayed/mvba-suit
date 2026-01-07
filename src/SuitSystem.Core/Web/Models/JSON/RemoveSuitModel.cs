namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class RemoveSuitModel
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public string ReasonToRemoveSuit { get; set; }
    }
}