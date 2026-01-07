using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LabelValueAngularModel
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public bool IsParagraph { get; set; }
        public string BaseTax { get; set; }
        public string TotalDue { get; set; }
        public string YearsDue { get; set; }
        public bool IsAmountDue { get; set; }
    }

    [ExportTsInterface]
    public class LabelValueReactModel
    {
        [TsNotNull, NotNull]
        public string Label { get; set; } = "";
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string EventDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalAmountClaimed { get; set; } = "";
        public bool HasEstimatedTaxes { get; set; }
    }
}