using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class OfficeAngularModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public AngularPhoneModel AlternatePhoneNumber { get; set; }
        public AngularPhoneModel FaxNumber { get; set; }
        public AngularUsAddressModel MailingAddress { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public SemanticDropDownListModel OfficeType { get; set; }
        public AngularPhoneModel PhoneNumber { get; set; }
        public AngularUsAddressModel ShippingAddress { get; set; }
        public string Key { get; set; }
        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");

        public Message Message { get; set; }
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    [ExportTsInterface]
    public class OfficeReactModel
    {
        [TsNotNull, NotNull]
        public ReactPhoneModel AlternatePhoneNumber { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactPhoneModel FaxNumber { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel MailingAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string Comment { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel OfficeType { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public ReactPhoneModel PhoneNumber { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel ShippingAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
    }
}