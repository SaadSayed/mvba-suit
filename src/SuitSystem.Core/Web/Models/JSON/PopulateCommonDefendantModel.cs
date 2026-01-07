namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PopulateCommonDefendantModel
    {
        public int CommonDefendantId { get; set; }
        public int DefendantId { get; set; }
        public int CaseId { get; set; }
        public int DisplayOrderNumber { get; set; }
    }
}