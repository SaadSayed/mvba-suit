using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyClaimTaxRecordMap : DomainEntityMap<BankruptcyClaimTaxRecord>
	{
		public const int FeeSourceMaxLength = 255;

		public BankruptcyClaimTaxRecordMap()
		{
			Map(x => x.BaseTax);
			Map(x => x.DueDate);
			Map(x => x.TotalDue);
			Map(x => x.PenaltyDue);
			Map(x => x.InterestDue);
			Map(x => x.InterestSinkingTax);
			Map(x => x.MaintenanceOperationsTax);
			Map(x => x.ClaimType)
				.CustomType(typeof(NamedConstantUserType<BankruptcyClaimType>));
			References(x => x.Subjurisdiction);
			Map(x => x.TaxYear);
			References(x => x.BankruptcyPropertyAccount);
			Map(x => x.IsEstimate);
		}
	}
}