using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CommonDefendantReactModel
    {
        [TsNotNull, NotNull]
        public string Alias { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel BusinessIncorporationState { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel BusinessStatus { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Capacity { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel DefendantType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Information { get; set; } = "";
        [TsNotNull, NotNull]
        public string LienReference { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactGlobalAddressModel MailingAddress { get; set; } = new ReactGlobalAddressModel();
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SecretaryOfStateType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public ReactGlobalAddressModelWithCounty ServiceAddress { get; set; } = new ReactGlobalAddressModelWithCounty();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CommonServiceParty { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string ServiceParty { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServicePartyType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServiceType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string SpecialInstructions { get; set; } = "";
        public bool HasMailingAddress { get; set; }
        public bool CanDownloadLabel { get; set; }
    }
}