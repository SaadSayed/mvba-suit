using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Validators;

namespace SuitSystem.Tests.Core.Domain.Validators
{
	[UsedImplicitly]
	internal class TractTaxRecordDelinquencyDateValidatorTests
	{
		[TestFixture]
		public class When_asked_to_validate_a_tract_tax_record : IntegrationTestBase
		{
			private Notification _notification;
			private TractTaxRecord _tractTaxRecord;
			private TractTaxRecordDelinquencyDateValidator _tractTaxRecordValidator;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_tractTaxRecordValidator = IoCUtility.GetInstance<TractTaxRecordDelinquencyDateValidator>();

				_tractTaxRecord = NewTestObject.TractTaxRecord();
			}

			[Test][Retry(2)]
			public void Given_a_tract_tax_record_with_delinquency_date_year_greater_than_1939()
			{
				Test.Given(_tractTaxRecordValidator)
					.When(Asked_to_validate)
					.With(TractTaxRecord_with_delinquency_date_year_greater_than_1939)
					.Should(Not_return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_tax_record_with_delinquency_date_year_less_than_1939()
			{
				Test.Given(_tractTaxRecordValidator)
					.When(Asked_to_validate)
					.With(TractTaxRecord_with_delinquency_date_year_less_than_1939)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_tax_record_with_null_delinquency_date()
			{
				Test.Given(_tractTaxRecordValidator)
					.When(Asked_to_validate)
					.Should(Not_return_an_error_notification)
					.Verify();
			}

			private void Asked_to_validate()
			{
				_notification = _tractTaxRecordValidator.Validate(_tractTaxRecord);
			}

			private void Not_return_an_error_notification()
			{
				_notification.IsValid.ShouldBeTrue();
			}

			private void Return_an_error_notification()
			{
				_notification.IsValid.ShouldBeFalse();
			}

			private void TractTaxRecord_with_delinquency_date_year_greater_than_1939()
			{
				_tractTaxRecord.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(1939);
			}

			private void TractTaxRecord_with_delinquency_date_year_less_than_1939()
			{
				_tractTaxRecord.DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(1937);
			}
		}
	}
}