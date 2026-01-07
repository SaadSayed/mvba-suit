using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Models
{
    [ExportTsInterface]
    public class UrlInfo
    {
        public UrlInfo()
        {
            PageId = "";
            ItemId = "";
        }

        public UrlInfo([CanBeNull] string pageId, [CanBeNull] string itemId)
        {
            PageId = pageId ?? "";
            ItemId = itemId ?? "";
        }

        [TsNotNull, NotNull]    
        public string PageId { get; }
        [TsNotNull, NotNull]
        public string ItemId { get; }
    }
}