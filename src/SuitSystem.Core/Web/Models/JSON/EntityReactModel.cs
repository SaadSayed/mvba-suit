using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class EntityReactModel
    {
        [TsNotNull, NotNull]
        public string ContractLongName { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ContractStatus { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string EntityCode { get; set; } = "";
        public bool Inactive { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNull, CanBeNull]
        public string ProcessingSequence { get; set; }
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
    }
}