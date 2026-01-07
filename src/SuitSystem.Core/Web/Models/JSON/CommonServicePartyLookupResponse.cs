using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CommonServicePartyLookupResponse : IHaveAlert
    {
        public AngularUsAddressModel ServiceAddress { get; set; } = new AngularUsAddressModel();
        public string ServiceParty { get; set; }
        public KeyValue ServicePartyType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}