using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class SuitCaseListing
    {
        public string CauseNumber { get; set; }
        public string ControlNumber { get; set; }
        public string DefendantStyling { get; set; }
        public int Id { get; set; }
        public string PlaintiffStyling { get; set; }
        public string CreateDate { get; set; }
        public string DateFiled { get; set; }
        public string JudgmentDate { get; set; }
        public string CaseStatus { get; set; }
        public string BankruptcyNumber { get; set; }
        public List<SuitCaseDefendantListing> Defendants { get; set; } = new List<SuitCaseDefendantListing>();
        public string CaseAlert { get; set; }

        public string FilingCounty { get; set; }
        public string SuitType { get; set; }
        public string InSale { get; set; }
        public string InSetting { get; set; }
        public bool Inactive { get; set; }
        public string CauseListControlNumber { get; set; }
        public List<LabelValueAngularModel> AmountsDue { get; set; } = new List<LabelValueAngularModel>();
        public string AccountNumbers { get; set; }
        public int DisplayOrderNumber { get; set; }
    }
}