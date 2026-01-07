using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class WorkOrderEventModel
    {
        [TsNotNull, NotNull]
        public string PropertyCount { get; set; } = "";
        [TsNotNull, NotNull]
        public string LetterCount { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel RunType { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string TransactionDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string DataLoadEventName { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalBaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalCalculatedTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string EnvelopeCount { get; set; } = "";
    }
}