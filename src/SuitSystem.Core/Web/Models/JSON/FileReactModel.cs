using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class FileReactModel
    {
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel FileType { get; set; } = new KeyAndDescriptionReactModel(new KeyAndDescription("",""));
        [TsNotNull, NotNull]
        public string FileName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        public bool IsStamped { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LastUpdatedBy { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string LastUpdatedAt { get; set; } = "";
        [TsNotNull, NotNull]
        public string FileDescription { get; set; } = "";
    }
}