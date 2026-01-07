using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models
{

    public class ClaimantTractTractAngularModel
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string CaseBaseTax { get; set; }
        public string CaseTotalDue { get; set; }
        public string CaseYearsDue { get; set; }
        public bool Selected { get; set; }
        public string ClaimBaseTax { get; set; }
        public string ClaimTotalDue { get; set; }
        public string ClaimYearsDue { get; set; }
    }

    [ExportTsInterface]
    public class ClaimantTractReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Label { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseBaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseTotalDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseYearsDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string ClaimBaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string ClaimTotalDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string ClaimYearsDue { get; set; } = "";
    }
}