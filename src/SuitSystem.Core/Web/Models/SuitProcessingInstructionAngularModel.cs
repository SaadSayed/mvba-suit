using System.Collections.Generic;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Models
{

    public class SuitProcessingInstructionAngularModel : IHaveAlert
    {
        public DropDownListModel Jurisdiction { get; set; }
        public string CountyName { get; set; }
        public string CountySeat { get; set; }
        public string DisplayCountyNumber { get; set; }
        public OfficeAngularModel SuitContactOffice { get; set; }
        public AttorneyAngularModel SigningAttorney { get; set; }
        public AttorneyAngularModel SecondaryAttorney { get; set; }
        public string LegalAssistant { get; set; }
        public List<string> FilingCounties { get; set; }
        public string JurisdictionInstructions { get; set; }
        public string CountyInstructions { get; set; }
        public OfficeAngularModel MvbaOfficeForSuitLetters { get; set; }
        public string MvbaContactForSuitLetters { get; set; }
        public AngularPhoneModel ContactAngularPhoneForSuitLetters { get; set; }
        public int NumberOfDaysToPostDateLetters { get; set; }
        public bool TacLetterCopies { get; set; }
        public bool ListPendensOnAllCases { get; set; }
        public bool TacPetitionCopy { get; set; }
        public bool CoverLetterToTac { get; set; }
        public string ServiceOfficer { get; set; }
        public int NumberOfCitations { get; set; }
        public bool MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty { get; set; }
        public bool MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas { get; set; }
        public bool MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas { get; set; }
        public bool CtaTaxSchedule { get; set; }
        public string TaxMasterName { get; set; }
        public string TaxMasterTitle { get; set; }
        public string SalesOfficer { get; set; }
        public bool SendIntervenorPetition { get; set; }
        public DropDownListModel County { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}