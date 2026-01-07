using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class LegalDocumentReactModel
    {
        public bool IsSuitCaseType { get; set; }
        public bool IsTaxWarrantCaseType { get; set; }
        public bool IsBankruptcyCaseType { get; set; }
        [TsNotNull, NotNull]
        public string BaseFileName { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel DocumentType { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        public bool Inactive { get; set; }
        public bool IsInitialFiling { get; set; }
        public bool IsSubsequentFiling { get; set; }
    }
}