using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class NewspaperModel : IHaveId
    {
        public bool CanDownloadLabel { get; set; }
        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Comment { get; set; } = "";
        [TsNotNull, NotNull]
        public string ContactName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Email { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Fax { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string PublicationDay { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel County { get; set; } = new KeyAndDescriptionReactModel("", "");
    }
}