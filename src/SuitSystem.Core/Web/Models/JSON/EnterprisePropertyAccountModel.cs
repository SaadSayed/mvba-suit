using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EnterprisePropertyAccountModel : IHaveAlert
    {
        public AccountDataModel AccountData { get; set; } = new AccountDataModel();
        public string EnterpriseUrl { get; set; }
        public LegalStatusModel LegalStatus { get; set; } = new LegalStatusModel();
        public PropertyAccountHistoryListModel History { get; set; } = new PropertyAccountHistoryListModel();
        public PropertyAccountTaxDataAngularModel TaxData { get; set; } = new PropertyAccountTaxDataAngularModel();
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public JurisdictionAngularModel Jurisdiction { get; set; }
        public AddHoldModel AddHold { get; set; } = new AddHoldModel();
        public MarkReturnedModel AddReturn { get; set; } = new MarkReturnedModel();
        public string EnterprisePropertyAccountId { get; set; }
        public bool CanEditAccountTaxes { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public DateTime? DateAdded { get; set; }
    }
}