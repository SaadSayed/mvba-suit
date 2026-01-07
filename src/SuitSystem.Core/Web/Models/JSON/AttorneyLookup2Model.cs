using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class AttorneyLookup2Model : SelectableListItem
    {
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public string BarNumber { get; set; }
        public string FirmName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public AngularPhoneModel Fax { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public DateTime? CaseDateCreated { get; set; }
    }
}