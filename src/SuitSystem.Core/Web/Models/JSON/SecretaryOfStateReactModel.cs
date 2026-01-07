using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class SecretaryOfStateReactModel
    {
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        public int DisplayOrderNumber { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel DefendantType { get; set; } = new KeyAndDescriptionReactModel();
    }
}