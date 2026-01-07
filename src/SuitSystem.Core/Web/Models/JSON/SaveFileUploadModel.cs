namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaveFileUploadModel : IHaveAlert
    {
        public int Id { get; set; }
        public string EntityType { get; set; }
        public FileAngularModel File { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}