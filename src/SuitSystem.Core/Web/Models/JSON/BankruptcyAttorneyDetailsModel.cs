namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyAttorneyDetailsModel
    {
        public string Name { get; set; }
        public string FirmName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public AddressDetailsModel Address { get; set; } = new AddressDetailsModel();
        public int Id { get; set; }
        public bool IsProSe { get; set; }
        public bool ParticipantTypeIsUncertain { get; set; }
    }
}