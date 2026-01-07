using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReferenceFileReactModel
    {
        [TsNotNull, NotNull]
        public string FileName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LastUpdatedBy { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string LastUpdatedAt { get; set; } = "";
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
    }
}