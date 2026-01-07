using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyTaxRecordMap : DomainEntityMap<BankruptcyTaxRecord>
	{
		public BankruptcyTaxRecordMap()
		{
			Map(x => x.BaseTax);
			Map(x => x.CancelIndicator)
				.CustomType(typeof(NamedConstantUserType<CancelIndicatorType>));
			Map(x => x.DelinquencyDate);
			Map(x => x.InterestSinkingTax);
			Map(x => x.MaintenanceOperationsTax);
			Map(x => x.PaidIndicator)
				.CustomType(typeof(NamedConstantUserType<PaidIndicatorType>));
			References(x => x.Subjurisdiction);
			Map(x => x.TaxYear);
			References(x => x.BankruptcyPropertyAccount);
			Map(x => x.IsEstimate);
		}
	}
}