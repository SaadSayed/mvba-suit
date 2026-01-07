using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MobileHomeLienAngularModel
    {
        public int TractId { get; set; }
        public string Number { get; set; }
        public SemanticDropDownListModel LienType { get; set; } = new SemanticDropDownListModel();
        public string TaxYears { get; set; }
        public string TotalBaseTax { get; set; }
        public List<MobileHomeTaxRecordModel> TaxRecords { get; set; } = new List<MobileHomeTaxRecordModel>();
    }

    public class MobileHomeLienRequestModel // variation of the above
    {
        public int TractId { get; set; }
        public string Number { get; set; }
        public DropDownListRequestModelHavingSelectedValueWithKey LienType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        public string TaxYears { get; set; }
        public string TotalBaseTax { get; set; }
        public IList<MobileHomeTaxRecordModel> TaxRecords { get; set; } = new List<MobileHomeTaxRecordModel>();
    }
}