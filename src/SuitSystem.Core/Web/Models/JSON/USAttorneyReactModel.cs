using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class USAttorneyReactModel
    {
        [TsNotNull, NotNull]
        public ReactUsAddressModelWithCounty Address { get; set; } = new ReactUsAddressModelWithCounty();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CourtDistrict { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string CourtDivision { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        public bool CanDownloadLabel { get; set; }
    }
}