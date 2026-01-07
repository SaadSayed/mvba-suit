using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Validators;

namespace SuitSystem.Tests.Core.Domain.Validators
{
	[UsedImplicitly]
	public class DefendantValidatorTests
	{
		[TestFixture]
		public class When_asked_to_validate_a_Defendant
		{
			[Test][Retry(2)]
			public void Given_an_Individual_with_no__aka__in_the_name_field__should_return_success()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy"
				                };
				var validator = new DefendantNameMustNotContain_AKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__aka__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy aka Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_AKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__AKA__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy AKA Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_AKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__a_SLASH_k_SLASH_a__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy a/k/a Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_AKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__A_SLASH_K_SLASH_A__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy A/K/A Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_AKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_no__fka__in_the_name_field__should_return_success()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy"
				                };
				var validator = new DefendantNameMustNotContain_FKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__fka__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy fka Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_FKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__FKA__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy FKA Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_FKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__f_SLASH_k_SLASH_a__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy f/k/a Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_FKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__F_SLASH_K_SLASH_A__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy F/K/A Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_FKA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}
			[Test][Retry(2)]
			public void Given_an_Individual_with_no__dba__in_the_name_field__should_return_success()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy"
				                };
				var validator = new DefendantNameMustNotContain_DBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__dba__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy dba Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_DBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__DBA__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy DBA Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_DBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__d_SLASH_b_SLASH_a__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy d/b/a Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_DBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__D_SLASH_B_SLASH_A__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy D/B/A Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_DBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_no__fdba__in_the_name_field__should_return_success()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy"
				                };
				var validator = new DefendantNameMustNotContain_FDBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__fdba__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy fdba Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_FDBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__FDBA__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				                {
					                DefendantType = SuitDefendantType.Individual,
					                Name = "Christi Reedy FDBA Christi Gaines"
				                };
				var validator = new DefendantNameMustNotContain_FDBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__f_SLASH_d_SLASH_b_SLASH_a__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy f/d/b/a Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_FDBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with__F_SLASH_D_SLASH_B_SLASH_A__in_the_name_field__should_return_an_error_message()
			{
				var defendant = new Defendant
				{
					DefendantType = SuitDefendantType.Individual,
					Name = "Christi Reedy F/D/B/A Christi Gaines"
				};
				var validator = new DefendantNameMustNotContain_FDBA_Name();
				var result = validator.Validate(defendant);
				result.IsValid.ShouldBeFalse();
			}

		}
	}
}