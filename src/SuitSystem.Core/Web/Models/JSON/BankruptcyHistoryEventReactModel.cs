using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyHistoryEventReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string EventDescription { get; set; } = "";
        [TsNotNull, NotNull]
        public UrlInfo EventUrl { get; set; } = new UrlInfo();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel User { get; set; } = new KeyAndDescriptionReactModel((User)null);
        [TsNotNull, NotNull]
        public string CreateDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string EventDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string Comment { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel EventCategory { get; set; } = new KeyAndDescriptionReactModel(EventCategoryType.All);
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
    }
}