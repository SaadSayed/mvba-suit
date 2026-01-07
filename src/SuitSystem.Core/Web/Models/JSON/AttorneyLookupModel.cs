using System;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AttorneyLookupModel : IHaveMessage, IHaveAlert
    {
        public AddressModel Address { get; set; } = new AddressModel();

        public string BarNumber { get; set; }
        public string EFileTexasGuid { get; set; }
        public string EFileTexasServiceContactEmail { get; set; }
        public string EFileTexasServiceContactGuid { get; set; }
        public DateTime? EFileTexasServiceContactLastUpdated { get; set; }
        public string Email { get; set; }
        public AngularPhoneModel Fax { get; set; }
        public string FirmName { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public string SearchFirmName { get; set; }
        public string SearchGivenName { get; set; }
        public string SearchSurname { get; set; }
        public string SearchEmail { get; set; }
        public bool SearchedForServiceContact { get; set; }
        public string Section { get; set; }
        public string SignatureEmail { get; set; }
        public string SignatureName { get; set; }
        public DateTime CaseDateCreated { get; set; }
        public int CaseId { get; set; }
        public int DefendantId { get; set; }
        public int AnswerId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}