using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("Jurisdiction Default")]
    [RavenDbCollectionName("JurisdictionMassMailDefault")]
	public class RavenJurisdictionMassMailDefault : IHaveStringId
	{
		public string JurisdictionKey { get; set; }
		public string MassMailContactName { get; set; }
		public string MassMailContactType { get; set; }
        [Obsolete("use " + nameof(MassMailPhoneInfo)), CanBeNull]
        public Phone MassMailPhone { get; set; }
		public string MassMailPhoneInfo { get; set; }
        [Obsolete("use " + nameof(MassMailFaxInfo)), CanBeNull]
        public Phone MassMailFax { get; set; }
		public string MassMailFaxInfo { get; set; }
		public string MassMailEmail { get; set; }
		public decimal? MinimumTaxAmount { get; set; }
		public LetterAddressType DefaultLetterheadAddressType { get; set; }
		public LetterAddressType DefaultReturnAddressType { get; set; }
		public LetterPhoneNumberType DefaultLetterPhoneNumberType { get; set; }

        // Payment Information 
        public string LetterName { get; set; } // this is not Letter Template name
		public string PayName { get; set; }
		public string PaymentInfo { get; set; }
		public string CreditCardStatement { get; set; }
		public string PayInPersonStatement { get; set; }
		public string SpecialStatement1 { get; set; }
		public string SpecialStatement2 { get; set; }

        // Payment Information - Spanish
        public string LetterNameSpanish { get; set; } // this is not Letter Template name
        public string PaymentInfoSpanish { get; set; }
        public string CreditCardStatementSpanish { get; set; }
        public string PayInPersonStatementSpanish { get; set; }
        public string SpecialStatement1Spanish { get; set; }
        public string SpecialStatement2Spanish { get; set; }

        public string MassMailInstructions { get; set; }
		public List<string> HoldKeys { get; set; }
		public int NumberOfLettersPerEnvelope { get; set; }
		public string Id => JurisdictionKey.ToFullyQualifiedRavenDbId<RavenJurisdictionMassMailDefault>();
		public int NumberOfMonths { get; set; }
	}


	[RavenDbCollectionName("JurisdictionFile")]
	public class RavenJurisdictionFile : IHaveStringId
	{
		public string JurisdictionKey { get; set; }
		public string FileId { get; set; }
		public string Description { get; set; }
		public string CreatedBy { get; set; }
		public string FileName { get; set; }
		public DateTime CreateDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string UpdatedBy { get; set; }
		public DateTime? UpdateDate { get; set; }
		public bool IsPublic { get; set; }
		public string Id => FileId.ToFullyQualifiedRavenDbId<RavenJurisdictionFile>();
	}
}