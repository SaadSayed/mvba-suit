using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Tests.Core.TaxCalculation
{
	public class SuitFeeApplicationTests
	{
		[TestFixture]
		public class When_asked_if_a_tax_record_matches
		{
			private SuitFeeApplication _classUnderTest;

			[OneTimeSetUp]
			public void Before_first_test()
			{
				_classUnderTest = new SuitFeeApplication();
			}

			[Test][Retry(2)]
			public void Given_UnderSuit_is_false__should_return_false()
			{
				var dto = new TaxRecordDto
				{
					UnderSuit = false
				};
				var result = _classUnderTest.IsMatch(dto, null);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_UnderSuit_is_true_and_JudgmentDate_is_not_null_and_equal_to_the_DelinquencyDate__should_return_true()
			{
				var dto = new TaxRecordDto
				{
					UnderSuit = true,
					JudgmentDate = new DateTime(2017, 2, 1),
					DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2016)
				};
				var result = _classUnderTest.IsMatch(dto, null);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_UnderSuit_is_true_and_JudgmentDate_is_not_null_and_greater_than_the_DelinquencyDate__should_return_true()
			{
				var dto = new TaxRecordDto
				{
					UnderSuit = true,
					JudgmentDate = new DateTime(2017, 2, 10),
					DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2016)
				};
				var result = _classUnderTest.IsMatch(dto, null);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_UnderSuit_is_true_and_JudgmentDate_is_not_null_and_less_than_the_DelinquencyDate__should_return_false()
			{
				var dto = new TaxRecordDto
				{
					UnderSuit = true,
					JudgmentDate = new DateTime(2017, 1, 10),
					DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2016)
				};
				var result = _classUnderTest.IsMatch(dto, null);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_UnderSuit_is_true_and_JudgmentDate_is_null__should_return_true()
			{
				var dto = new TaxRecordDto
				{
					UnderSuit = true,
					JudgmentDate = null
				};
				var result = _classUnderTest.IsMatch(dto, null);
				result.ShouldBeTrue();
			}
		}
	}
}