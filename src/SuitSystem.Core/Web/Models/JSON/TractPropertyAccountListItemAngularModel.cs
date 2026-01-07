using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractPropertyAccountListItemAngularModel
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public string TractAccountNumber { get; set; }
        public string GeoNumber { get; set; }
        public string JurisdictionName { get; set; }
        public string TotalTax { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public int TractId { get; set; }
        public int TractNumber { get; set; }
    }

    [ExportTsInterface]
    public class TractPropertyAccountListItemReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string TractAccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string GeoNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string TractId { get; set; } = "";
        [TsNotNull, NotNull]
        public string TractDisplayOrderNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string PropertyDescription { get; set; } = "";
    }
}