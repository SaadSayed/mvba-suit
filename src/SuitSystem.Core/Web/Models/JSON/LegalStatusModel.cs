using System;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LegalStatusModel
    {
        public string BankruptcyCaseNumber { get; set; }
        public PropertyAccountHoldListModel PropertyAccountHoldList { get; set; } = new PropertyAccountHoldListModel();
        public DateTime? JudgmentDate { get; set; }
        public DateTime? DateFiled { get; set; }
        public KeyValue LegalInfoSource { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public SemanticDropDownListModel SitusAddressType { get; set; }
        public string SuitCauseNumber { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
    }
}