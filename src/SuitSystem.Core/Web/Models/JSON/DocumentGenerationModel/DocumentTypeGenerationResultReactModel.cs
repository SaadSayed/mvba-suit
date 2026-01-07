using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{
    [ExportTsInterface, TsIgnoreBase]
    public class DocumentTypeGenerationResultReactModel : IHaveAlert
    {
        public KeyAndDescriptionReactModel Entity { get; set; }
        public KeyAndDescriptionReactModel DocumentType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}