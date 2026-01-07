using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	public class TaxRecordDTOTests
	{
		[TestFixture]
		public class When_asked_for_the_TotalDue
		{
			[Test][Retry(2)]
			public void Given_CancelIndicator_is__Insolvent__Should_return_zero()
			{
				var taxRecordDto = new TaxRecordDto
				{
					CancelIndicator = CancelIndicatorType.Insolvent,
					BaseTax = 1,
					PenaltyDue = 2,
					InterestDue = 4,
					FeeDue = 8
				};
				taxRecordDto.TotalDue.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_CancelIndicator_is_not__Insolvent__Should_return_sum_of_baseTax_penaltyDue_interestDue_and_feeDue()
			{
				const int baseTax = 1;
				const int penaltyDue = 2;
				const int interestDue = 4;
				const int feeDue = 8;
				var taxRecordDto = new TaxRecordDto
				{
					CancelIndicator = CancelIndicatorType.No,
					BaseTax = baseTax,
					PenaltyDue = penaltyDue,
					InterestDue = interestDue,
					FeeDue = feeDue
				};
				taxRecordDto.TotalDue.ShouldBeEqualTo(baseTax + penaltyDue + interestDue + feeDue);
			}
		}

		[TestFixture]
		public class When_asked_if_is_canceled
		{
			[Test][Retry(2)]
			public void Given_any_combination_of_Paid_and_Cancel_indicators_where_Paid_is_not_Yes_and_Cancel_is_not_Yes_or_Insolvent__Should_return_false()
			{
				var dto = new TaxRecordDto
				{
					PaidIndicator = PaidIndicatorType.No,
					CancelIndicator = CancelIndicatorType.Insolvent
				};
				foreach (var paid in PaidIndicatorType.GetAll())
				{
					if (paid == PaidIndicatorType.Yes)
					{
						continue;
					}
					dto.PaidIndicator = paid;
					foreach (var cancel in CancelIndicatorType.GetAll())
					{
						if (cancel == CancelIndicatorType.Yes || cancel == CancelIndicatorType.Insolvent)
						{
							continue;
						}
						dto.CancelIndicator = cancel;
						dto.IsPaidOrCanceled.ShouldBeFalse();
					}
				}
			}

			[Test][Retry(2)]
			public void Given_CancelIndicator__Insolvent__Should_return_true()
			{
				var dto = new TaxRecordDto
				{
					PaidIndicator = PaidIndicatorType.No,
					CancelIndicator = CancelIndicatorType.Insolvent
				};
				dto.IsPaidOrCanceled.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_CancelIndicator__Yes__Should_return_true()
			{
				var dto = new TaxRecordDto
				{
					PaidIndicator = PaidIndicatorType.No,
					CancelIndicator = CancelIndicatorType.Yes
				};
				dto.IsPaidOrCanceled.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PaidIndicator__Yes__Should_return_true()
			{
				var dto = new TaxRecordDto
				{
					PaidIndicator = PaidIndicatorType.Yes
				};
				dto.IsPaidOrCanceled.ShouldBeTrue();
			}
		}
	}
}