using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JudgmentCase2
    {
        public string AdLitemAttorney { get; set; }
        public string CtaTracts { get; set; }
        public string DefendantAttorneys { get; set; }
        public string Defendants { get; set; }
        public string NonMvbaClientAttorneys { get; set; }
        public string Tracts { get; set; }
        public string MilitaryServiceAffidavitDefendants { get; set; }
        public string CaseDetails { get; set; }
        public int Id { get; set; }
    }
}