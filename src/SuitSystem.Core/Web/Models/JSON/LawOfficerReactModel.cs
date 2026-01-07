using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class LawOfficerReactModel
    {
        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Comment { get; set; } = "";
        [TsNotNull, NotNull]
        public string ContactName { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel County { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string DeputyName { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Fax { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LawOfficerType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string PrecinctNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string DateLastUpdated { get; set; } = "";
        public bool IsServiceOfficer { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LastUpdatedBy { get; set; } = new KeyAndDescriptionReactModel();
        public bool CanDownloadLabel { get; set; }
    }
}