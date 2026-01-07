using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CodeWithMappingOptionsModel
    {
        public string Code { get; set; }
        public DropDownListModel Options { get; set; } = new DropDownListModel();
        [TsNull, CanBeNull]
        public SemanticDropDownListModel CancelIndicatorOptions { get; set; }
        public string Text { get; set; }
        [TsNull, CanBeNull]
        public SemanticDropDownListModel PaidIndicatorOptions { get; set; }
        [TsNull, CanBeNull]
        public SemanticDropDownListModel HoldOptions { get; set; }
        public string AccountNumber { get; set; }
        public bool Ignore { get; set; }
    }
}