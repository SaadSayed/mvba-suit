using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Models.Converters
{
	public class ConvertToSuitCaseDefendantModelTests
	{
		[UsedImplicitly]
		public class When_the_service_type_is_changed
		{
			[TestFixture]
			public class To__SecretaryOfState
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.FederalGovernment, Capacity.PersonalLiability, ServiceType.SecretaryOfState);
				}

				[Test][Retry(2)]
				public void Should_set__IsSecretaryOfState__to_true()
				{
					_rules.IsSecretaryOfState.ShouldBeTrue();
				}
			}

			[TestFixture]
			public class To__any_service_type_that_does_not_get_special_handling
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.FederalGovernment, Capacity.PersonalLiability, ServiceType.PersonalService);
				}

				[Test][Retry(2)]
				public void Should_set__IsSecretaryOfState__to_false()
				{
					_rules.IsSecretaryOfState.ShouldBeFalse();
				}
			}
		}

		[UsedImplicitly]
		public class When_the_defendant_type_is_changed
		{
			[TestFixture]
			public class To__FederalGovernment
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.FederalGovernment, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__IsFederalGovernment__to_true()
				{
					_rules.IsFederalGovernment.ShouldBeTrue();
					_rules.HasCorporateInformation.ShouldBeFalse();
					_rules.IsIndividual.ShouldBeFalse();
				}
			}

			[TestFixture]
			public class To__IsIndividual
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Individual, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__IsIndividual__to_true()
				{
					_rules.IsIndividual.ShouldBeTrue();
					_rules.HasCorporateInformation.ShouldBeFalse();
					_rules.IsFederalGovernment.ShouldBeFalse();
				}
			}

			[TestFixture]
			public class To__Corporation
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Corporation, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__HasCorporateInformation__to_true()
				{
					_rules.HasCorporateInformation.ShouldBeTrue();
				}
			}

			[TestFixture]
			public class To__GenericBusiness
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.GenericBusiness, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__HasCorporateInformation__to_false()
				{
					_rules.HasCorporateInformation.ShouldBeFalse();
				}
			}

			[TestFixture]
			public class To__StateOfTexas
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.StateOfTexas, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__HasCorporateInformation__to_false()
				{
					_rules.HasCorporateInformation.ShouldBeFalse();
				}
			}

			[TestFixture]
			public class To__Bank
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Bank, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__HasCorporateInformation__to_true()
				{
					_rules.HasCorporateInformation.ShouldBeTrue();
				}
			}
		}

		[UsedImplicitly]
		public class When_the_capacity_is_changed
		{
			[TestFixture]
			public class To__JudgmentLienholder
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Individual, Capacity.JudgmentLienholder, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__IsLienholder__to_true()
				{
					_rules.IsLienholder.ShouldBeTrue();
				}
			}

			[TestFixture]
			public class To__Lienholder
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Individual, Capacity.Lienholder, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__IsLienholder__to_true()
				{
					_rules.IsLienholder.ShouldBeTrue();
				}
			}

			[TestFixture]
			public class To__any_capacity_that_does_not_get_special_handling
			{
				private DefendantRules _rules;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					_rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(SuitDefendantType.Individual, Capacity.PersonalLiability, ServiceType.NoService);
				}

				[Test][Retry(2)]
				public void Should_set__IsLienholder__to_true()
				{
					_rules.IsLienholder.ShouldBeFalse();
				}
			}
		}
	}
}