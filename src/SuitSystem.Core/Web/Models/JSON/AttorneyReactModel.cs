using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class AttorneyReactModel
    {
        [TsNotNull, NotNull]
        public string BarNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string SignatureEmail { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Gender { get; set; } = new KeyAndDescriptionReactModel("","");
        [TsNotNull, NotNull]
        public string Email { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string EFileTexasServiceContactGuid { get; set; } = "";
        [TsNotNull, NotNull]
        public string EFileTexasGuid { get; set; } = "";
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string EFileTexasServiceContactEmail { get; set; } = "";
        public bool IsDefaultBankruptcyAttorney { get; set; }
        [TsNotNull, NotNull]
        public ReactUsAddressModel MailingAddress { get; set; } = new ReactUsAddressModel();
    }
}