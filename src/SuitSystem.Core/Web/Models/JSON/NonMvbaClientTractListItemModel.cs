namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NonMvbaClientTractListItemModel
    {
        public int Id { get; set; }
        public string TaxYears { get; set; }
        public decimal? TotalDue { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public bool AmountNotProvided { get; set; }
        public bool NoTaxesDue { get; set; }
    }
}