using System;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    public class SuitCitationDefendantSearchResultModel
    {
        public string ControlNumber { get; set; }
        public string CauseNumber { get; set; }
        public string PlaintiffStyling { get; set; }
        public string DefendantStyling { get; set; }
        public string BankruptcyNumber { get; set; }
        public string CaseLink { get; set; }
        public DateTime? DateFiled { get; set; }
        public string Defendant { get; set; }
        public string ServiceParty { get; set; }
        public string ServicePartyAddress { get; set; }
        public string ServiceType { get; set; }
        public DateTime? CitationDate { get; set; }
        public string CitationComment { get; set; }
        public string Outcome { get; set; }
        public DateTime? OutcomeDate { get; set; }
        public string CaseAlert { get; set; }
        public string AccountNumbers { get; set; }
    }
}