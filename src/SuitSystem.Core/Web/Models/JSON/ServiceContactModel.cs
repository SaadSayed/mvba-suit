using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class ServiceContactModel : SelectableListItem, IHaveAlert
    {
        public AddressModel Address { get; set; }
        public string BarNumber { get; set; }
        public string EFileTexasServiceContactGuid { get; set; }
        public string EFileTexasServiceContactEmail { get; set; }
        public string EFileTexasServiceContactLastUpdated { get; set; }
        public string Encoded { get; set; }
        [CanBeNull]
        public string FirmName { get; set; }
        [CanBeNull]
        public string GivenName { get; set; }
        public string Name { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public string Publisher { get; set; }
        [CanBeNull]
        public string Surname { get; set; }
        [CanBeNull]
        public string Email { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}