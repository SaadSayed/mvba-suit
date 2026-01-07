using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class WorkOrderFileListItemModel
    {
        [TsNotNull, NotNull]
        public string FileId { get; set; } = "";
        [TsNotNull, NotNull]
        public string FileName { get; set; } = "";
        public bool IsPublic { get; set; }
        [TsNotNull, NotNull]
        public string FileDescription { get; set; }
        public KeyAndDescriptionReactModel CreatedBy { get; set; }
        [TsNull, CanBeNull] 
        public KeyAndDescriptionReactModel UpdatedBy { get; set; }
        public string CreateDate { get; set; }
        [TsNull, CanBeNull]
        public string UpdateDate { get; set; }
        public string WorkOrderNumber { get; set; }
    }
}