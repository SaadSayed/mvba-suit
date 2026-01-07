using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [RavenDbCollectionName("JurisdictionLetterDefault")]
    [DomainEntityUIDescription("Jurisdiction Letter Default")]
    public class RavenJurisdictionLetterDefault : IHaveStringId
    {
        public string JurisdictionKey { get; set; }
        public string LetterTemplateId { get; set; }

        // selections must match the values in the radio list options
        [CanBeNull]
        public string SelectedReturnAddressType { get; set; } // Type Key 
        [CanBeNull]
        public string SelectedLetterheadAddressType { get; set; }
        [CanBeNull]
        public string SelectedLetterPhoneNumberType { get; set; }
 
        // Selected text fields
        public bool UsePaymentInformation { get; set; }
        public bool UseElectronicPayment { get; set; }
        public bool UsePayInPerson { get; set; }
        public bool UseSpecialParagraph1 { get; set; }
        public bool UseSpecialParagraph2 { get; set; }
        public bool UsePaymentInformationSpanish { get; set; }
        public bool UseElectronicPaymentSpanish { get; set; }
        public bool UsePayInPersonSpanish { get; set; }
        public bool UseSpecialParagraph1Spanish { get; set; }
        public bool UseSpecialParagraph2Spanish { get; set; }

        // Processing Defaults
        public int NumberOfMonths { get; set; }
        public decimal MinimumTaxAmount { get; set; }

        public string Id => CreateId(JurisdictionKey, LetterTemplateId);

        public static string CreateId(string jurisdictionDefaultId, string letterTemplateId)
        {
            var defaultId = jurisdictionDefaultId.GetControlNumberFromRavenId();
            var templateId = letterTemplateId.GetControlNumberFromRavenId();
            return (defaultId + "_" + templateId).ToFullyQualifiedRavenDbId<RavenJurisdictionLetterDefault>();
        }
        public static (string JurisdictionKey, string templateId) SplitId(string jurisdictionLetterDefaultId)
        {
            var parts = jurisdictionLetterDefaultId.Split('_');
            var defaultId = parts[0];
            var templateId = parts.Length == 2 ? parts[1] : jurisdictionLetterDefaultId.Substring(defaultId.Length + 1);
            return (defaultId, templateId);
        }
    }
}