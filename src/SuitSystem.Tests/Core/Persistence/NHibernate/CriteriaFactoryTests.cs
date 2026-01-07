using FluentAssert;

using NHibernate.Criterion;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Tests.Core.Persistence.NHibernate
{
	public class CriteriaFactoryTests
	{
		[TestFixture]
		public class When_asked_to_get_abstract_criterion
		{
			private ICriteriaFactory _criteriaFactory;
			private AbstractCriterion _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_criteriaFactory = new CriteriaFactory();
			}

			[Test][Retry(2)]
			public void Given_domain_entity_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_domain_entity_object)
					.Should(return_domain_entity_criterion)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_enum_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_enum_object)
					.Should(return_enum_criterion)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_integer_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_integer_object)
					.Should(return_integer_criterion)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_named_constant_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_named_constant_object)
					.Should(return_named_constant_criterion)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_null_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_null_object)
					.Should(return_null_criterion)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_string_input()
			{
				Test.Given(_criteriaFactory)
					.When(given_string_object)
					.Should(return_string_criterion)
					.Verify();
			}

			private enum Color
			{
				Red = 1
			} ;

			private class SampleClass : DomainEntity<SampleClass>
			{
			}

			private void given_domain_entity_object()
			{
				var sampleClass = new SampleClass
					{
						Id = 2
					};
				_result = _criteriaFactory.GetCriterion("variable", typeof(SampleClass), sampleClass);
			}

			private void given_enum_object()
			{
				_result = _criteriaFactory.GetCriterion("variable", typeof(Color), Color.Red);
			}

			private void given_integer_object()
			{
				_result = _criteriaFactory.GetCriterion("variable", typeof(int), 12);
			}

			private void given_named_constant_object()
			{
				_result = _criteriaFactory.GetCriterion("variable", typeof(FeeType), FeeType.CollectionFee);
			}

			private void given_null_object()
			{
				_result = _criteriaFactory.GetCriterion("variable", typeof(string), null);
			}

			private void given_string_object()
			{
				_result = _criteriaFactory.GetCriterion("variable", typeof(string), "John Doe");
			}

			private void return_domain_entity_criterion()
			{
				_result.ToString().ShouldBeEqualTo("variable = 2");
			}

			private void return_enum_criterion()
			{
				_result.ToString().ShouldBeEqualTo("variable = 1");
			}

			private void return_integer_criterion()
			{
				_result.ToString().ShouldBeEqualTo("variable = 12");
			}

			private void return_named_constant_criterion()
			{
				_result.ToString().ShouldStartWith("variable = FeeType");
			}

			private void return_null_criterion()
			{
				_result.ToString().ShouldBeEqualTo("variable is null");
			}

			private void return_string_criterion()
			{
				_result.ToString().ShouldBeEqualTo("variable ilike John Doe");
			}
		}
	}
}