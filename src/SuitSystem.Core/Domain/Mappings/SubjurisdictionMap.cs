using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SubjurisdictionMap : KeyEntityMap<Subjurisdiction>
	{
		public const int ContractLongNameMaxLength = 255;
		public const int ContractShortNameMaxLength = 255;
		public const int ContractSortNameMaxLength = 255;
		public const int PenaltyAndInterestRateNameMaxLength = 255;
		public const int SubjurisdictionCodeMaxLength = 255;
		public const int SuitNameMaxLength = 255;

		public SubjurisdictionMap()
		{
			Map(x => x.BankruptcyCollectionFeeRate);
			Map(x => x.AttorneyFeeRate);
			Map(x => x.ContractLongName).Length(ContractLongNameMaxLength);
			Map(x => x.ContractShortName).Length(ContractShortNameMaxLength);
			Map(x => x.ContractSortName).Length(ContractSortNameMaxLength);
			Map(x => x.ContractStatus)
				.CustomType(typeof(NamedConstantUserType<ContractStatus>));
			Map(x => x.Active);
			Map(x => x.IsClient);
			Map(x => x.IsReport);
			Map(x => x.IsSelectForProcessing);
			Map(x => x.SuitName).Length(SuitNameMaxLength);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.PenaltyAndInterestRateName).Length(PenaltyAndInterestRateNameMaxLength);
			Map(x => x.SubjurisdictionCode).Length(SubjurisdictionCodeMaxLength);
			Map(x => x.SelfCollect);
			Map(x => x.Fee3311Enabled);
			Map(x => x.Fee3311Rate);
			Map(x => x.SubjurisdictionType)
				.CustomType(typeof(NamedConstantUserType<SubjurisdictionType>));
			References(x => x.Jurisdiction);
			References(x => x.Entity);
			HasMany(x => x.SubjurisdictionCollectionFees)
				.OrderBy(nameof(SubjurisdictionCollectionFee.EffectiveYear))
				.Inverse()
				.Cascade.All();
		}
	}
}