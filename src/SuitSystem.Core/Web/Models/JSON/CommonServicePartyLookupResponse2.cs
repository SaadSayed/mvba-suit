namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CommonServicePartyLookupResponse2 : IHaveAlert
    {
        public AddressModel ServiceAddress { get; set; } = new AddressModel();
        public string ServiceParty { get; set; }
        public string ServicePartyType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}