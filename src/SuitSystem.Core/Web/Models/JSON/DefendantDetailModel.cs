namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DefendantDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ServiceAddress { get; set; }
        public string LastCitation { get; set; }
        public string LastAnswer { get; set; }
        public int DisplayOrderNumber { get; set; }
        public string HasNoTractsMessage { get; set; }
        public bool Disabled { get; set; }
        public string ServiceParty { get; set; }
        public string ServiceEmail { get; set; }
        public string Phone { get; set; }
        public string AssociatedTracts { get; set; }
        public string CitationComments { get; set; }
    }
}