namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadMapperCodeSaveModel : IHaveAlert
    {
        public JurisdictionDataloadMapperCodeEditItemModel Item { get; set; } = new JurisdictionDataloadMapperCodeEditItemModel();
        public string ClientSoftwareType { get; set; }
        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}