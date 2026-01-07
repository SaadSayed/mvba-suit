using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class DateServiceTests
	{
		[TestFixture]
		public class When_asked_to_Validate : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_an_invalid_year_month_day_combination__should_return_an_error()
			{
				var result = ValidateDate.Validate(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 2, 31, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_month_greater_than_the_maximum_date_day__should_return_an_error()
			{
				var result = ValidateDate.Validate(null, null, 32, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_month_greater_than_the_maximum_date_month__should_return_an_error()
			{
				var result = ValidateDate.Validate(null, 13, null, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_month_less_than_the_minimum_date_day__should_return_an_error()
			{
				var result = ValidateDate.Validate(null, null, 0, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_month_less_than_the_minimum_date_month__should_return_an_error()
			{
				var result = ValidateDate.Validate(null, 0, null, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_year_greater_than_the_maximum_date_year__should_return_an_error()
			{
				var result = ValidateDate.Validate(SuitSystem.Core.Constants.Years.MaxDateYear + 1, null, null, "X");
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_year_less_than_the_minimum_date_year__should_return_an_error()
			{
				var result = ValidateDate.Validate(SuitSystem.Core.Constants.Years.MinDateYear - 1, null, null, "X");
				result.IsValid.ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_get_days : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_get_all_numbers_in_range_1_to_31()
			{
				var result = GetDays.Get().ToList();
				result.Count.ShouldBeEqualTo(31);
				for (var i = 1; i <= 31; i++)
				{
					result.Contains(i).ShouldBeTrue();
				}
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_month : IntegrationTestBase
		{
			private GetMonth _getMonth;
			private Month _expectedMonth;
			private Month _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_getMonth = IoCUtility.GetInstance<GetMonth>();
			}

			[Test][Retry(2)]
			public void Given_a_month_number()
			{
				Test.Given(_getMonth)
				    .When(Asked_get_month)
				    .With(Month_number)
				    .Should(Return_the_expected_Month)
				    .Verify();
			}

			private void Asked_get_month()
			{
				_result = _getMonth.Get(_expectedMonth.MonthNumber);
			}

			private void Month_number()
			{
				_expectedMonth = new Month(8, "August");
			}

			private void Return_the_expected_Month()
			{
				_result.MonthNumber.ShouldBeEqualTo(_expectedMonth.MonthNumber);
				_result.MonthName.ShouldBeEqualTo(_expectedMonth.MonthName);
			}
		}
	}
}