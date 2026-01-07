namespace SuitSystem.Core.Web.Models.JSON
{
    public class ReferenceFirmLocationListItemModel
    {
        public string LocationName { get; set; }
        public string DisplayAddress { get; set; }
        public ReactUsAddressModel Address { get; set; }
        public string DisplayPhone { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public AngularPhoneModel Fax { get; set; }
        public string DisplayFax { get; set; }
        public string ReferenceFirmControlNumber { get; set; }
        public string ControlNumber { get; set; }
        public bool Inactive { get; set; }
    }
}