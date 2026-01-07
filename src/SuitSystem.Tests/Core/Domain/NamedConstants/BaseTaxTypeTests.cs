using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class BaseTaxTypeTests
	{
		[TestFixture]
		public class When_asked_to_calculate_amount_from_base_tax
		{
			private const decimal DefaultBaseTax = 10m;
			private const decimal DefaultInterestSinkingTax = 4.7m;
			private const decimal DefaultMaintenanceOperationsTax = 5.3m;
			private const decimal DefaultRate = 1.2345m;
			private decimal _baseTax;
			private decimal _expectedAmount;
			private decimal _interestSinkingTax;
			private decimal _maintenanceOperationsTax;
			private decimal _rate;
			private decimal _result;

			[Test][Retry(2)]
			public void Given_a_rate_and_base_tax()
			{
				_expectedAmount = 12.35m;

				Test.Verify(
					with_a_non_zero_rate,
					with_a_non_zero_base_tax,
					with_non_zero_maintenance_operations_tax,
					with_non_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_multiply_rate_and_base_tax_and_round_away_from_zero
					);
			}

			private void should_multiply_rate_and_base_tax_and_round_away_from_zero()
			{
				_result.ShouldBeEqualTo(_expectedAmount);
			}

			private void when_asked_to_calculate_amount_from_base_tax()
			{
				_result = BaseTaxType.CalculateFromBaseTax(_rate, _baseTax, _maintenanceOperationsTax, _interestSinkingTax, MidpointRounding.AwayFromZero);
			}

			private void with_a_non_zero_base_tax()
			{
				_baseTax = DefaultBaseTax;
			}

			private void with_a_non_zero_rate()
			{
				_rate = DefaultRate;
			}

			private void with_non_zero_interest_sinking_tax()
			{
				_interestSinkingTax = DefaultInterestSinkingTax;
			}

			private void with_non_zero_maintenance_operations_tax()
			{
				_maintenanceOperationsTax = DefaultMaintenanceOperationsTax;
			}
		}

		[TestFixture]
		public class When_asked_to_calculate_amount_from_mois_tax
		{
			private const decimal DefaultBaseTax = 0.907m;
			private const decimal DefaultInterestSinkingTax = 0.105m;
			private const decimal DefaultMaintenanceOperationsTax = 0.205m;
			private const decimal DefaultRate = 1m;
			private decimal _baseTax;
			private decimal _expectedAmount;
			private decimal _interestSinkingTax;
			private decimal _maintenanceOperationsTax;
			private decimal _rate;
			private decimal _result;

			[Test][Retry(2)]
			public void Given_a_rate_and_non_zero_maintenance_operations_tax_and_non_zero_interest_sinking_tax()
			{
				_expectedAmount = 0.32m;

				Test.Verify(
					with_a_non_zero_rate,
					with_zero_base_tax,
					with_non_zero_maintenance_operations_tax,
					with_non_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_add_rate_times_maintenance_operations_tax_to_rate_times_interest_sinking_tax
					);
			}
			[Test][Retry(2)]
			public void Given_a_rate_and_non_zero_maintenance_operations_tax_and_zero_interest_sinking_tax()
			{
				_expectedAmount = 0.21m;

				Test.Verify(
					with_a_non_zero_rate,
					with_zero_base_tax,
					with_non_zero_maintenance_operations_tax,
					with_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_add_rate_times_maintenance_operations_tax_to_rate_times_interest_sinking_tax
					);
			}

			[Test][Retry(2)]
			public void Given_a_rate_and_zero_maintenance_operations_tax_and_non_zero_interest_sinking_tax()
			{
				_expectedAmount = 0.11m;

				Test.Verify(
					with_a_non_zero_rate,
					with_zero_base_tax,
					with_zero_maintenance_operations_tax,
					with_non_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_add_rate_times_maintenance_operations_tax_to_rate_times_interest_sinking_tax
					);
			}

			[Test][Retry(2)]
			public void Given_a_rate_and_non_zero_base_tax_and_zero_maintenance_operations_tax_and_zero_interest_sinking_tax()
			{
				_expectedAmount = 0.91m;

				Test.Verify(
					with_a_non_zero_rate,
					with_non_zero_base_tax,
					with_zero_maintenance_operations_tax,
					with_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_multiply_rate_and_base_tax_and_round_away_from_zero
					);
			}

			[Test][Retry(2)]
			public void Given_a_rate_and_zero_base_tax_and_zero_maintenance_operations_tax_and_zero_interest_sinking_tax()
			{
				_expectedAmount = 0.0m;

				Test.Verify(
					with_a_non_zero_rate,
					with_zero_base_tax,
					with_zero_maintenance_operations_tax,
					with_zero_interest_sinking_tax,
					when_asked_to_calculate_amount_from_base_tax,
					should_multiply_rate_and_base_tax_and_round_away_from_zero
					);
			}

			private void should_multiply_rate_and_base_tax_and_round_away_from_zero()
			{
				_result.ShouldBeEqualTo(_expectedAmount);
			}
			private void should_add_rate_times_maintenance_operations_tax_to_rate_times_interest_sinking_tax()
			{
				_result.ShouldBeEqualTo(_expectedAmount);
			}

			private void when_asked_to_calculate_amount_from_base_tax()
			{
				_result = BaseTaxType.CalculateFromMoisTax(_rate, _baseTax, _maintenanceOperationsTax, _interestSinkingTax, MidpointRounding.AwayFromZero);
			}

			private void with_non_zero_base_tax()
			{
				_baseTax = DefaultBaseTax;
			}

			private void with_zero_base_tax()
			{
				_baseTax = 0;
			}

			private void with_a_non_zero_rate()
			{
				_rate = DefaultRate;
			}

			private void with_non_zero_interest_sinking_tax()
			{
				_interestSinkingTax = DefaultInterestSinkingTax;
			}

			private void with_zero_interest_sinking_tax()
			{
				_interestSinkingTax = 0;
			}

			private void with_non_zero_maintenance_operations_tax()
			{
				_maintenanceOperationsTax = DefaultMaintenanceOperationsTax;
			}
			private void with_zero_maintenance_operations_tax()
			{
				_maintenanceOperationsTax = 0;
			}
		}
	}
}