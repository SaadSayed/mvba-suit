using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class DefendantModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;

        public string Alias { get; set; }
		public bool AssociatedTractLiabilityIsInterestIn { get; set; }
		public string AssociatedTractNumbers { get; set; }
		public IList<TractModelForTemplates> AssociatedTracts { get; set; }
		public AttorneyModelForTemplates Attorney { get; set; }
		public string BusinessIncorporationState { get; set; }
		public string DefendantType { get; set; }
		public string Description { get; set; }
		public string DescriptionWithCapacity { get; set; }
		public string District { get; set; }
		public string Division { get; set; }
		public string ExecutingOfficerName { get; set; }
		public string ExecutionCountyName { get; set; }
		public bool HasAnswer { get; set; }
		public bool HasAttorney { get; set; }
		public bool HasLienReference { get; set; }
		public bool HasMailingAddress { get; set; }
		public bool HasPersonalLiability { get; set; }
		public bool HasPhoneNumber { get; set; }
		public bool HasServiceAddress { get; set; }
		public bool HasServiceParty { get; set; }
		public bool HasServicePartyDescription { get; set; }
		public bool IsBeingServedByCertifiedMail { get; set; }
		public bool IsBeingServedByPersonalService { get; set; }
		public bool IsBeingServedByPosting { get; set; }
		public bool IsBeingServedByPrivateProcessServer { get; set; }
		public bool IsBeingServedByPublication { get; set; }
		public bool IsBeingServedByRule106 { get; set; }
		public bool IsBeingServedBySecretaryOfState { get; set; }
		public bool IsFederalGovernment { get; set; }
		public bool IsForeignCorporateFiduciary { get; set; }
		public bool IsInactiveForeignCorporation { get; set; }
		public bool IsInactiveForeignLLC { get; set; }
		public bool IsInactiveTexasCorporation { get; set; }
		public bool IsInactiveTexasLLC { get; set; }
		public bool IsIndividual { get; set; }
		public bool IsPropertyLienholder { get; set; }
		public bool IsPropertyOwner { get; set; }
		public bool IsPurchaser { get; set; }
		public bool IsStateOfTexas { get; set; }
		public string LienReference { get; set; }
		public ContactDetails MailingAddress { get; set; }
		public string MailingAddressAsString { get; set; }
		public string Name { get; set; }
		public string NameWithAlias { get; set; }
		public bool NeedSelectExecutingOfficer { get; set; }
		public bool NeedsAffidavit { get; set; }
		public string PhoneNumber { get; set; }
		public string SecretaryOfState { get; set; }
		public ContactDetails ServiceAddress { get; set; }
		public ContactDetails ServiceAddressNoCounty { get; set; }
		public string ServiceAddressState { get; set; }
		public string ServiceDescription { get; set; }
		public string ServiceParty { get; set; }
		public string ServicePartyDescription { get; set; }
		public string ServicePartyType { get; set; }
		public string ShortServiceDescription { get; set; }
		public IReadOnlyList<TractModelForTemplates> Tracts { get; set; } = new List<TractModelForTemplates>();
        public string DescriptionWithCapacityAndServiceType { get; set; }
    }
}