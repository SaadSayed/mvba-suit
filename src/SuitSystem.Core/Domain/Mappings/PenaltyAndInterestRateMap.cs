using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class PenaltyAndInterestRateMap : DomainEntityMap<PenaltyAndInterestRate>
	{
		public const int NameMaxLength = 255;
		public PenaltyAndInterestRateMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.EffectiveTaxYear);
			Map(x => x.PenaltyMonthlyRate);
			Map(x => x.PenaltyMaxRate);
			Map(x => x.PenaltyRateOffset);
			Map(x => x.InterestCalcType)
				.CustomType(typeof(NamedConstantUserType<InterestCalcType>));
			Map(x => x.OldInterestMonthlyRate);
			Map(x => x.NewInterestMonthlyRate);
			Map(x => x.CalculateFees);
		}
	}
}