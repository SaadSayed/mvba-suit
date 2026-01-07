using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CommonServicePartyReactModel
    {
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactGlobalAddressModelWithCounty ServiceAddress { get; set; } = new ReactGlobalAddressModelWithCounty();
        [TsNotNull, NotNull]
        public string ServiceParty { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServicePartyType { get; set; } = new KeyAndDescriptionReactModel();
        public bool CanDownloadLabel { get; set; }
    }
}