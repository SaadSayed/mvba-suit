using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{
    [ExportTsInterface]
    public class DocumentTypeReactModel
    {
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string CategoryKey { get; set; } = "";
        public int DisplayOrder { get; set; }
    }
}