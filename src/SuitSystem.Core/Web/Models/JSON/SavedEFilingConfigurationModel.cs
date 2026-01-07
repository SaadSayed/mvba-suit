namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SavedEFilingConfigurationModel : IHaveAlert
    {
        public EFilingConfigurationModel EFilingConfiguration { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}