using System;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class IgnoredDefendantField : NamedConstant<IgnoredDefendantField>
	{
		public static readonly IgnoredDefendantField Alias = new IgnoredDefendantField("alias", x => x.Alias = null, x => x.Alias = null);
		public static readonly IgnoredDefendantField BusinessIncorporationState = new IgnoredDefendantField("businessincorporationstate", x => x.BusinessState = null, x => x.BusinessState = null);
		public static readonly IgnoredDefendantField BusinessStatus = new IgnoredDefendantField("businessstatus", x => x.BusinessStatus = null, x => x.BusinessStatus = null);
		public static readonly IgnoredDefendantField MailingAddress = new IgnoredDefendantField("mailingaddress", x => x.MailingAddress = new AddressWithCountry(), x => x.MailingAddress = new RavenAddressWithCountry());
		public static readonly IgnoredDefendantField Phone = new IgnoredDefendantField("phone", x => x.Phone = new Phone(), x => x.Phone = new RavenPhone());
		public static readonly IgnoredDefendantField ServiceAddress = new IgnoredDefendantField("serviceaddress", x => x.ServiceAddress = new AddressWithCountryAndCounty(), x => x.ServiceAddress = new RavenAddressWithCountryAndCounty());
		public static readonly IgnoredDefendantField ServiceParty = new IgnoredDefendantField("serviceparty", x => x.ServiceParty = null, x => x.ServiceParty = null);
		public static readonly IgnoredDefendantField ServicePartyType = new IgnoredDefendantField("servicepartytype", x => x.ServicePartyType = NamedConstants.ServicePartyType.None, x => x.ServicePartyType = NamedConstants.ServicePartyType.None);
		public static readonly IgnoredDefendantField ServiceType = new IgnoredDefendantField("servicetype", x => x.ServiceType = NamedConstants.ServiceType.PersonalService, x => x.ServiceType = NamedConstants.ServiceType.PersonalService);

		private IgnoredDefendantField(string key, Action<Defendant> setToDefault, Action<RavenSuitCaseDefendant> setToDefaultForIndex)
		{
			SetToDefaultForIndex = setToDefaultForIndex;
			SetToDefault = setToDefault;
			Add(key, this);
		}

		public Action<Defendant> SetToDefault { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Action<RavenSuitCaseDefendant> SetToDefaultForIndex { get; }
	}
}