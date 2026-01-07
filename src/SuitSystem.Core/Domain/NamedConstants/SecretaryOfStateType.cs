using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public enum SecretaryOfStateLocationType
	{
		OutOfState = 0,
		Texas = 1
	}

	public enum RegisteredAgentType
	{
		DoesNotApply = 0,
		NotRequired = 1,
		NotFound = 2,
		NotAppointed = 3,
		InactiveOrRevoked = 4
	}

	public class SecretaryOfStateType : NamedConstant<SecretaryOfStateType>, IHaveDescription
	{
		public static readonly SecretaryOfStateType ForeignCorpFiduciary = new SecretaryOfStateType("foreign_corp_fiduciary", "19 - FOREIGN CORPORATE FIDUCIARY", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.ForeignCorporateFiduciary, RegisteredAgentType.DoesNotApply, 19);
		public static readonly SecretaryOfStateType OosCorpInactive = new SecretaryOfStateType("oos_corp_inactive", "16 - OOS – CORP – INACTIVE (REVOKED)", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.Corporation, RegisteredAgentType.InactiveOrRevoked, 16);
		[DefaultKey]
		public static readonly SecretaryOfStateType OosCorpNotAppointed = new SecretaryOfStateType("oos_corp_not_appt", "4 - OOS – CORP – NO RA APPT", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.Corporation, RegisteredAgentType.NotAppointed, 4);
		public static readonly SecretaryOfStateType OosCorpNotFound = new SecretaryOfStateType("oos_corp_not_found", "10 - OOS – CORP – RA NOT FOUND", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.Corporation, RegisteredAgentType.NotFound, 10);
		public static readonly SecretaryOfStateType OosCorpNotRequired = new SecretaryOfStateType("oos_corp_not_req", "13 - OOS – CORP – NO RA REQD", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.Corporation, RegisteredAgentType.NotRequired, 13);
		public static readonly SecretaryOfStateType OosIndividual = new SecretaryOfStateType("oos_individual", "20 - OOS – INDIVIDUAL", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.Individual, RegisteredAgentType.DoesNotApply, 20);
		public static readonly SecretaryOfStateType OosLlcInactive = new SecretaryOfStateType("oos_llc_inactive", "17 - OOS – LLC – INACTIVE (REVOKED)", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.InactiveOrRevoked, 17);
		public static readonly SecretaryOfStateType OosLlcNotAppointed = new SecretaryOfStateType("oos_llc_not_appt", "5 - OOS – LLC – NO RA APPT", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.NotAppointed, 5);
		public static readonly SecretaryOfStateType OosLlcNotFound = new SecretaryOfStateType("oos_llc_not_found", "11 - OOS – LLC – RA NOT FOUND", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.NotFound, 11);
		public static readonly SecretaryOfStateType OosLlcNotRequired = new SecretaryOfStateType("oos_llc_not_req", "14 - OOS – LLC – NO RA REQD", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.NotRequired, 14);
		public static readonly SecretaryOfStateType OosLpInactive = new SecretaryOfStateType("oos_lp_inactive", "18 - OOS – LP – INACTIVE (REVOKED)", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedPartnership, RegisteredAgentType.InactiveOrRevoked, 18);
		public static readonly SecretaryOfStateType OosLpNotAppointed = new SecretaryOfStateType("oos_lp_not_appt", "6 - OOS – LP – NO RA APPT", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedPartnership, RegisteredAgentType.NotAppointed, 6);
		public static readonly SecretaryOfStateType OosLpNotFound = new SecretaryOfStateType("oos_lp_not_found", "12 - OOS – LP – RA NOT FOUND", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedPartnership, RegisteredAgentType.NotFound, 12);
		public static readonly SecretaryOfStateType OosLpNotRequired = new SecretaryOfStateType("oos_lp_not_req", "15 - OOS – LP – NO RA REQD", SecretaryOfStateLocationType.OutOfState, SuitDefendantType.LimitedPartnership, RegisteredAgentType.NotRequired, 15);

		public static readonly SecretaryOfStateType TexasCorpNotAppointed = new SecretaryOfStateType("tx_corp_not_appt", "1 - TEXAS – CORP – NO RA APPT", SecretaryOfStateLocationType.Texas, SuitDefendantType.Corporation, RegisteredAgentType.NotAppointed, 1);
		public static readonly SecretaryOfStateType TexasCorpNotFound = new SecretaryOfStateType("tx_corp_not_found", "7 - TEXAS – CORP – RA NOT FOUND", SecretaryOfStateLocationType.Texas, SuitDefendantType.Corporation, RegisteredAgentType.NotFound, 7);
		public static readonly SecretaryOfStateType TexasLlcNotAppointed = new SecretaryOfStateType("tx_llc_not_appt", "2 - TEXAS – LLC – NO RA APPT", SecretaryOfStateLocationType.Texas, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.NotAppointed, 2);
		public static readonly SecretaryOfStateType TexasLlcNotFound = new SecretaryOfStateType("tx_llc_not_found", "8 - TEXAS – LLC – RA NOT FOUND", SecretaryOfStateLocationType.Texas, SuitDefendantType.LimitedLiabilityCompany, RegisteredAgentType.NotFound, 8);
		public static readonly SecretaryOfStateType TexasLpNotAppointed = new SecretaryOfStateType("tx_lp_not_appt", "3 - TEXAS – LP – NO RA APPT", SecretaryOfStateLocationType.Texas, SuitDefendantType.LimitedPartnership, RegisteredAgentType.NotAppointed, 3);
		public static readonly SecretaryOfStateType TexasLpNotFound = new SecretaryOfStateType("tx_lp_not_found", "9 - TEXAS – LP – RA NOT FOUND", SecretaryOfStateLocationType.Texas, SuitDefendantType.LimitedPartnership, RegisteredAgentType.NotFound, 9);

		private SecretaryOfStateType(string key,
		                             string description,
		                             SecretaryOfStateLocationType secretaryOfStateLocationType,
// ReSharper disable once SuggestBaseTypeForParameter
		                             SuitDefendantType defendantType,
		                             RegisteredAgentType registeredAgentType,
		                             int displayOrder)
		{
			Description = description;
			Add(key, this);
			DefendantType = defendantType;
			DisplayOrderNumber = displayOrder;
            LocationType = secretaryOfStateLocationType;
            RegisteredAgentType = registeredAgentType;

			IsOutOfState = secretaryOfStateLocationType == SecretaryOfStateLocationType.OutOfState;
			IsCorporation = defendantType == SuitDefendantType.Corporation;
			IsLLC = defendantType == SuitDefendantType.LimitedLiabilityCompany;
			IsLP = defendantType == SuitDefendantType.LimitedPartnership;
			IsIndividual = defendantType == SuitDefendantType.Individual;
			RegisteredAgentNotFound = registeredAgentType == RegisteredAgentType.NotFound;
			RegisteredAgentNotAppointed = registeredAgentType == RegisteredAgentType.NotAppointed;
			RegisteredAgentNotRequired = registeredAgentType == RegisteredAgentType.NotRequired;
			RegisteredAgentInactiveOrRevoked = registeredAgentType == RegisteredAgentType.InactiveOrRevoked;
			IsForeignCorporateFiduciary = defendantType == SuitDefendantType.ForeignCorporateFiduciary;
		}

        public RegisteredAgentType RegisteredAgentType { get; }

        public SecretaryOfStateLocationType LocationType { get; }

        public SuitDefendantType DefendantType { get; }
		public int DisplayOrderNumber { get; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsCorporation { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsForeignCorporateFiduciary { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsIndividual { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsLLC { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool IsLP { get; }
		public bool IsOutOfState { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool RegisteredAgentInactiveOrRevoked { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool RegisteredAgentNotAppointed { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool RegisteredAgentNotFound { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool RegisteredAgentNotRequired { get; }
		public string Description { get; }
	}
}