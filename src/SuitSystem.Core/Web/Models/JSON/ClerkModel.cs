using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class ClerkModel : IHaveId
    {
        public bool CanDownloadLabel { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ClerkType { get; set; } = new KeyAndDescriptionReactModel(Domain.NamedConstants.ClerkType.DistrictClerk);
        [TsNotNull, NotNull]

        public KeyAndDescriptionReactModel County { get; set; } = new KeyAndDescriptionReactModel("", "");

        [TsNotNull, NotNull]
        public string DateLastUpdated { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel LastUpdatedBy { get; set; } = new KeyAndDescriptionReactModel("", "");

        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();

        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CourtesyTitleType { get; set; } = new KeyAndDescriptionReactModel(Domain.NamedConstants.CourtesyTitleType.Mr);
        [TsNotNull, NotNull]
        public ReactPhoneModel Fax { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
    }
}