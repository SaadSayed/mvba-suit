namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFilingAttorneyModel : IHaveAlert
    {
        public string Name { get; set; }
        public string EFileTexasServiceContactEmail { get; set; }
        public string EFileTexasServiceContactGuid { get; set; }
        public string Section { get; set; }
        public string ServiceInfo { get; set; }
        public int Id { get; set; }
        public int PartyId { get; set; }
        public int CaseId { get; set; }
        public int EnvelopeId { get; set; }
        public int DefendantId { get; set; }
        public int AnswerId { get; set; }
        public bool IsDisabled { get; set; }
        public bool Selected { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}