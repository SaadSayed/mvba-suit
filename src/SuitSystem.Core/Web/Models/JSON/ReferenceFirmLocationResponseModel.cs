using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Web.Models.JSON
{

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ReferenceFirmLocationResponseModel : IReferenceFirmLocationModel
    {
        public AddressResponseModel Address { get; set; } = new AddressResponseModel();
        public string ReferenceFirmControlNumber { get; set; }
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public string ControlNumber { get; set; }
        public bool Inactive { get; set; }
        public string LocationName { get; set; }
    }
}