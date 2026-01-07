using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyParticipantReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string Ssn { get; set; } = "";
        [TsNotNull, NotNull]
        public string CorporateTaxId { get; set; } = "";
        [TsNotNull, NotNull]
        public string Email { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<string> AKAs { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public IList<string> FKAs { get; set; } = new List<string>();
        public bool IsProSe { get; set; }
        [TsNotNull, NotNull]
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ParticipantType { get; set; } = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServiceType { get; set; } = new KeyAndDescriptionReactModel(BankruptcyServiceType.GetDefault());
        [TsNotNull, NotNull]
        public IList<string> LinkedAttorneys { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public ReactPhoneModel Fax { get; set; } = new ReactPhoneModel();
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel();
    }
}