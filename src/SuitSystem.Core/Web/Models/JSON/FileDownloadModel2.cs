using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class FileDownloadModel2 : IAmValidatable
    {
        [TsNotNull, NotNull]
        public string EntityId { get; set; } = "";
        [TsNotNull, NotNull]
        public string EntityType { get; set; } = "";
        [TsNotNull, NotNull, ValidationRequireNonEmpty]
        public string Path { get; set; } = "";
        [TsNotNull, NotNull, ValidationRequireNonEmpty]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull, ValidationRequireNonEmpty]
        public string FileType { get; set; } = "";
    }
}