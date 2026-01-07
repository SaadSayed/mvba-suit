using JetBrains.Annotations;

using SuitSystem.Core.Common;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyAttorneyContactAngularModel : IHaveMessage, IHaveAlert
    {
        public string FirmName { get; set; }
        public string Name { get; set; }
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public string Email { get; set; }
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }

    [ExportTsInterface, TsIgnoreBase]
    public class BankruptcyAttorneyContactReactModel
    {
        [TsNotNull, NotNull]
        public string FirmName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactPhoneModel Fax { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string Email { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
    }
}