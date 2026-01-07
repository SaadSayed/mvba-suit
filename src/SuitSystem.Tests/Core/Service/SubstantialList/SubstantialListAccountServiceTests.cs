using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.SubstantialList
{
	[UsedImplicitly]
	public class SubstantialListAccountServiceTests
	{
		[TestFixture]
		public class When_asked_if_AmountIsInRange
		{
			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_is_null_and_AmountDueRangeTo_is_null__should_return_true()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = null,
					AmountDueRangeTo = null
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_is_null_and_the_amount_is_equal_to_AmountDueRangeTo__should_return_true()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = null,
					AmountDueRangeTo = 4
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_is_null_and_the_amount_is_greater_than_AmountDueRangeTo__should_return_false()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = null,
					AmountDueRangeTo = 3
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_is_null_and_the_amount_is_less_than_AmountDueRangeTo__should_return_true()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = null,
					AmountDueRangeTo = 5
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeTo_is_null_and_the_amount_is_equal_to_AmountDueRangeFrom__should_return_true()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = 4,
					AmountDueRangeTo = null
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeTo_is_null_and_the_amount_is_greater_than_AmountDueRangeFrom__should_return_true()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = 3,
					AmountDueRangeTo = null
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeTo_is_null_and_the_amount_is_less_than_AmountDueRangeFrom__should_return_false()
			{
				var range = new SubstantialListQueryModel
				{
					AmountDueRangeFrom = 5,
					AmountDueRangeTo = null
				};
				const int amount = 4;
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.AmountIsInRange(amount, range);
				result.ShouldBeFalse();
			}
		}
	}
}