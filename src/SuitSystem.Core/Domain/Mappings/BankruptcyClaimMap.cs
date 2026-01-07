using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyClaimMap : DomainEntityMap<BankruptcyClaim>
	{
		public const int YearsDueMaxLength = 500;
		public const int EstimatedYearsMaxLength = 255;

		public BankruptcyClaimMap()
		{
			References(x => x.BankruptcyCaseEvent);
			References(x => x.BankruptcyPropertyAccount);
			References(x => x.Claimant);
			Map(x => x.BaseTax);
			Map(x => x.TotalDue);
			Map(x => x.YearsDue).Length(YearsDueMaxLength);
			Map(x => x.EstimatedYears).Length(EstimatedYearsMaxLength);
		}
	}
}