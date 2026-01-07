using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [ExportTsInterface]
    public class UserSettings
    {
        [TsNotNull, NotNull]
        public string LoginName { get; set; } = "";
        [TsNotNull, NotNull]
        public string UserId { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel DefaultWorkingSet { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel DefaultBatch { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string UserDisplayName { get; set; } = "";
    }
}