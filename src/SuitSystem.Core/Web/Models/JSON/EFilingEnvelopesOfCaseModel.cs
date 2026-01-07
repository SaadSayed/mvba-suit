using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFilingEnvelopesOfCaseModel : IHaveAlert
    {
        public int CaseId { get; set; }
        public string CaseControlNumber { get; set; }
        public string CaseDetails { get; set; }
        public List<EFilingEnvelopeModel> EFilingEnvelopes { get; set; } = new List<EFilingEnvelopeModel>();
        public bool CanEFile { get; set; }
        public bool HasClientPlaintiffOrIntervenor { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}