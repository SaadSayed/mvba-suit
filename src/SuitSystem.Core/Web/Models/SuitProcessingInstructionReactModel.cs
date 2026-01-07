using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models
{
    [ExportTsInterface]
    public class SuitProcessingInstructionReactModel
    {
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string CountySeat { get; set; } = "";
        [TsNotNull, NotNull]
        public string DisplayCountyNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public OfficeReactModel SuitContactOffice { get; set; } = new OfficeReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SigningAttorney { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SecondaryAttorney { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LegalAssistant { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> FilingCounties { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public string JurisdictionInstructions { get; set; } = "";
        [TsNotNull, NotNull]
        public string CountyInstructions { get; set; } = "";
        [TsNotNull, NotNull]
        public OfficeReactModel MvbaOfficeForSuitLetters { get; set; } = new OfficeReactModel();
        [TsNotNull, NotNull]
        public string MvbaContactForSuitLetters { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel ContactPhoneForSuitLetters { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string NumberOfDaysToPostDateLetters { get; set; } = "";
        public bool TacLetterCopies { get; set; }
        public bool LisPendensOnAllCases { get; set; }
        public bool TacPetitionCopy { get; set; }
        public bool CoverLetterToTac { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServiceOfficer { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string NumberOfCitations { get; set; } = "";
        public bool MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty { get; set; }
        public bool MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas { get; set; }
        public bool MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas { get; set; }
        public bool CtaTaxSchedule { get; set; }
        [TsNotNull, NotNull]
        public string TaxMasterName { get; set; } = "";
        [TsNotNull, NotNull]
        public string TaxMasterTitle { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SalesOfficer { get; set; } = new KeyAndDescriptionReactModel();
        public bool SendIntervenorPetition { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel County { get; set; } = new KeyAndDescriptionReactModel();
    }
}