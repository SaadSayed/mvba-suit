using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public static class DefendantTypeExtensions
	{
		public static bool IsGovernmentDefendant(this SuitDefendantType defendantType)
		{
			return defendantType == SuitDefendantType.FederalGovernment || defendantType == SuitDefendantType.StateOfTexas;
		}
	}

	public class SuitDefendantType : NamedConstant<SuitDefendantType>
	{
		public static readonly SuitDefendantType Bank = new SuitDefendantType(
			"bank",
			"Bank",
			"",
			"banking corporation",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType Corporation = new SuitDefendantType(
			"corporation",
			"Corporation",
			"",
			"corporation",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType FederalGovernment = new SuitDefendantType(
			"federal",
			"Federal Government",
			"The United States of America, through its agency and instrumentality, the",
			"",
			DefendantCategory.Government,
			new[] { IgnoredDefendantField.BusinessStatus, IgnoredDefendantField.BusinessIncorporationState, IgnoredDefendantField.MailingAddress, IgnoredDefendantField.Phone, IgnoredDefendantField.ServiceParty, IgnoredDefendantField.ServicePartyType, IgnoredDefendantField.ServiceType, IgnoredDefendantField.Alias });
		public static readonly SuitDefendantType ForeignCorporateFiduciary = new SuitDefendantType(
			"foreigncorporatefiduciary",
			"Foreign Corporate Fiduciary",
			"",
			"Foreign Corporate Fiduciary",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType GenericBusiness = new SuitDefendantType(
			"genericbusiness",
			"Generic Business",
			"",
			"",
			DefendantCategory.Corporation,
			new[] { IgnoredDefendantField.BusinessStatus, IgnoredDefendantField.BusinessIncorporationState });
		[DefaultKey]
		public static readonly SuitDefendantType Individual = new SuitDefendantType(
			"individual",
			"Individual",
			"",
			"",
			DefendantCategory.Individual,
			new[] { IgnoredDefendantField.BusinessStatus, IgnoredDefendantField.BusinessIncorporationState, IgnoredDefendantField.ServiceParty, IgnoredDefendantField.ServicePartyType });

		public static readonly SuitDefendantType LimitedLiabilityCompany = new SuitDefendantType(
			"limitedliabilitycompany",
			"Limited Liability Company",
			"",
			"limited liability company",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());

		public static readonly SuitDefendantType LimitedLiabilityLimitedPartnership = new SuitDefendantType(
			"limitedliabilitylimitedpartnership",
			"Limited Liability Limited Partnership",
			"",
			"limited liability limited partnership",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType LimitedLiabilityPartnership = new SuitDefendantType(
			"limitedliabilitypartnership",
			"Limited Liability Partnership",
			"",
			"limited liability partnership",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType LimitedPartnership = new SuitDefendantType(
			"limitedpartnership",
			"Limited Partnership",
			"",
			"limited partnership",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());

		public static readonly SuitDefendantType Partnership = new SuitDefendantType(
			"partnership",
			"General Partnership",
			"",
			"general partnership",
			DefendantCategory.Corporation,
            Array.Empty<IgnoredDefendantField>());
		public static readonly SuitDefendantType StateOfTexas = new SuitDefendantType(
			"stateoftexas",
			"State of Texas",
			"",
			"",
			DefendantCategory.Government,
			new[] { IgnoredDefendantField.BusinessStatus, IgnoredDefendantField.BusinessIncorporationState });

		private SuitDefendantType(string key,
			string description,
			string templateTextPrefix,
			string templateText,
			DefendantCategory defendantCategory,
			IgnoredDefendantField[] ignoredDefendantFields)
		{
			Description = description;
			TemplateTextPrefix = templateTextPrefix;
			TemplateText = templateText;
			DefendantCategory = defendantCategory;
			IgnoredDefendantFields = ignoredDefendantFields;
			IsBusiness = defendantCategory == DefendantCategory.Corporation && this != GenericBusiness;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public DefendantCategory DefendantCategory { get; }

		public string Description { get; }
		public IgnoredDefendantField[] IgnoredDefendantFields { get; }
		public bool IsBusiness { get; }
		public string TemplateText { get; }
		public string TemplateTextPrefix { get; }
	}
}