using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class OrderedCaseModel
    {
        public string CaseDetails { get; set; }
        public string CitationsFor { get; set; }
        public string CitationsByPostingFor { get; set; }
        public string CitationsByPublicationFor { get; set; }
        public string Rule106Defendants { get; set; }
        public string LisPendensFor { get; set; }
        public int Id { get; set; }
        public string Defendants { get; set; }
        public string Tracts { get; set; }
        public string AdLitemAttorney { get; set; }
        public string CtaTracts { get; set; }
        public string DefendantAttorneys { get; set; }
        public string NonMvbaClientAttorneys { get; set; }
        public string MilitaryServiceAffidavitDefendants { get; set; }
        public int PetitionAmendNumber { get; set; }
        public int InterventionAmendNumber { get; set; }
        public bool HasPetitionAmendNumber { get; set; }
        public bool HasInterventionAmendNumber { get; set; }
    }
}