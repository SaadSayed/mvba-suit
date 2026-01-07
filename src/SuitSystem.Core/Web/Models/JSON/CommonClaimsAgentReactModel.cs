using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CommonClaimsAgentReactModel
    {
        public CommonClaimsAgentReactModel()
        {
            // used by tests
        }

        public CommonClaimsAgentReactModel([NotNull] string id, [NotNull] string agentName, [CanBeNull] ReactUsAddressModel mailingAddress, [CanBeNull] ReactUsAddressModel shippingAddress, [CanBeNull] ReactPhoneModel phone, [CanBeNull] string website, bool inactive, bool canGenerateMailingLabel)
        {
            Id = id;
            AgentName = agentName;
            MailingAddress = mailingAddress ?? new ReactUsAddressModel();
            ShippingAddress = shippingAddress ?? new ReactUsAddressModel();
            Phone = phone ?? new ReactPhoneModel();
            Website = website ?? "";
            Inactive = inactive;
            CanDownloadLabel = canGenerateMailingLabel;
        }

        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string AgentName { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactUsAddressModel MailingAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public ReactUsAddressModel ShippingAddress { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public string Website { get; set; } = "";
        public bool Inactive { get; set; }
        public bool CanDownloadLabel { get; set; }
    }
}