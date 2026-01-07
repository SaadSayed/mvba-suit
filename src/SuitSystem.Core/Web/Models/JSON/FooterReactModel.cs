using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class FooterReactModel
    {
        [TsNotNull, NotNull]
        public string BuildInfo { get; set; } = "";
        [TsNotNull, NotNull]
        public string CompanyName { get; set; } = "";
        [TsNotNull, NotNull]
        public string CopyrightYear { get; set; } = "";
    }
}