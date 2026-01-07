using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentTypeGenerationResultAngularModel : IHaveAlert
    {
        public KeyValue Entity { get; set; }
        public DropDownListItemModel DocumentType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}