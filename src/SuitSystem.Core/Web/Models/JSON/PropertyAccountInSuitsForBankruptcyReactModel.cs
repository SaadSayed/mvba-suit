using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class PropertyAccountInSuitsForBankruptcyReactModel
    {
        [TsNotNull, NotNull]
        public string CaseId { get; set; } = "";
        public bool AlreadyInBankruptcy { get; set; }
        [TsNotNull, NotNull]
        public string CaseNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string Defendants { get; set; } = "";
        [TsNotNull, NotNull]
        public string PropertyAccountDetails { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseStatus { get; set; } = "";
    }
}