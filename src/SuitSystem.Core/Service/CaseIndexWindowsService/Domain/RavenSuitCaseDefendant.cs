using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Suit Case Defendant")]
	[RavenDbCollectionName("SuitCaseDefendant")]
	public class RavenSuitCaseDefendant : IDisplayOrder, IHaveStringId
	{
        [CanBeNull]
        public string Alias { get; set; }
        [CanBeNull]
		public State BusinessState { get; set; }
        [CanBeNull]
		public BusinessStatus BusinessStatus { get; set; }
		public Capacity Capacity { get; set; }
		public RavenSuitDefendantCitation[] CitationHistory { get; set; } = Array.Empty<RavenSuitDefendantCitation>();
        public string DefendantDescriptionWithCapacity { get; set; }
		public int DefendantId { get; set; }
		public int SuitCaseId { get; set; }
		public SuitDefendantType DefendantType { get; set; }
		public string GivenName { get; set; }
		public bool Inactive { get; set; }
		public string Information { get; set; }
		public string LienReference { get; set; }
		[CanBeNull]
		public RavenAddressWithCountry MailingAddress { get; set; }
		public string MiddleName { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string Name { get; set; } = "";
		public string NameSuffix { get; set; }
		public RavenPhone Phone { get; set; }
		public SecretaryOfStateType SecretaryOfStateType { get; set; }
		[CanBeNull]
		public RavenAddressWithCountryAndCounty ServiceAddress { get; set; }
        [CanBeNull]
		public string ServiceParty { get; set; }
		public ServicePartyType ServicePartyType { get; set; }
		public ServiceType ServiceType { get; set; }
		public string SpecialInstructions { get; set; }
		public string Surname { get; set; }

		public string Id => GetRavenId(DefendantId).ToFullyQualifiedRavenDbId<RavenSuitCaseDefendant>();

		public static string GetRavenId(int defendantId)
		{
			return defendantId.ToString();
		}

		public int DisplayOrderNumber { get; set; }
		public string ServiceEmail { get; set; }
		public string DefendantNamesAndAliases
		{
			get
			{
				var distinctDefendantsNamesAndAliases =
					new[] { Alias, Information, Name }
					.Where(x => !string.IsNullOrEmpty(x))
					.SelectMany(x => new[] { x, x.RemoveSymbols() })
					.Distinct();
				return string.Join(" ", distinctDefendantsNamesAndAliases);
			}
		}

		public ICollection<RavenSuitCaseTract> GetActiveTracts()
		{
			return IoCUtility.GetInstance<IMediator>()
				.Send(new GetSuitCaseActiveTractsOrderedByDisplayOrderNumber.Request(SuitCaseId))
				.Result
				.Where(x=>x.DefendantIds.Contains(DefendantId))
				.ToList();
		}
	}
}