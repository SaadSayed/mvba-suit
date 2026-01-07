using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyAttorneyPopulateAngularModel : IHaveMessage, IHaveAlert
    {
        public AddressModel Address { get; set; } = new AddressModel();
        public int CaseId { get; set; }
        public int CommonAttorneyId { get; set; }
        public string Email { get; set; }
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();

        public string FirmName { get; set; }
        public int Id { get; set; }
        public bool IsProSe { get; set; }
        public string Name { get; set; }
        public List<int> ParticipantIds { get; set; } = new List<int>();
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}