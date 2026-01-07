using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class TractTaxRecordMap : DomainEntityMap<TractTaxRecord>
	{
		public TractTaxRecordMap()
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
			Map(x => x.IsMobileHome);
			References(x => x.TractPropertyAccount);
		}
	}

	[UsedImplicitly]
	public class JudgmentTaxRecordMap : DomainEntityMap<JudgmentTaxRecord>
	{
		public JudgmentTaxRecordMap()
		{
			Map(x => x.BaseTax);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.FeeDue);
			Map(x => x.FeeSource)
				.CustomType(typeof(NamedConstantUserType<FeeType>));
			Map(x => x.InterestDue);
			Map(x => x.InterestSinkingTax);
			Map(x => x.MaintenanceOperationsTax);
			Map(x => x.PenaltyDue);
			References(x => x.Subjurisdiction);
			Map(x => x.TaxYear);
			Map(x => x.TotalDue);
			References(x => x.TractPropertyAccount);
			Map(x => x.DueDate);
		}
	}
}