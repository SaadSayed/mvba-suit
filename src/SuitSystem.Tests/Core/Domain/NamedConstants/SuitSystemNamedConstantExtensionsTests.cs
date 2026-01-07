using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	public class TestNamedConstantWithDescription : NamedConstant<TestNamedConstantWithDescription>, IHaveDescription
	{
		public static readonly TestNamedConstantWithDescription Bar = new TestNamedConstantWithDescription("bar", "testBar");

		public static readonly TestNamedConstantWithDescription Foo = new TestNamedConstantWithDescription("foo", "testFoo");

		public TestNamedConstantWithDescription(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; set; }
	}

	public class TestNamedConstantWithoutDescription : NamedConstant<TestNamedConstantWithoutDescription>
	{
		public static readonly TestNamedConstantWithoutDescription Bar = new TestNamedConstantWithoutDescription("bar");

		public static readonly TestNamedConstantWithoutDescription Foo = new TestNamedConstantWithoutDescription("foo");

		public TestNamedConstantWithoutDescription(string key)
		{
			Add(key, this);
		}
	}

	[UsedImplicitly]
	public class SuitSystemNamedConstantExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_get_the_description
		{
			private string _description;
			private TestNamedConstantWithDescription _testNamedConstantWithDescription;
			private TestNamedConstantWithoutDescription _testNamedConstantWithoutDescription;

			[Test][Retry(2)]
			public void Given_a_non_null_NamedConstant_that_does_not_implement_IHasDescription()
			{
				Test.Given(_testNamedConstantWithoutDescription)
					.When(get_description_is_called_on_NamedConstant_that_does_not_implement_IHasDescription)
					.With(a_non_null_named_constant_that_does_not_implement_IHasDescription)
					.Should(return_empty_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_NamedConstant_that_implements_IHasDescription()
			{
				Test.Given(_testNamedConstantWithDescription)
					.When(get_description_is_called_on_NamedConstant_that_implements_IHasDescription)
					.With(a_non_null_named_constant_that_implements_IHasDescription)
					.Should(return_corresponding_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_NamedConstant_that_does_not_implement_IHasDescription()
			{
				Test.Given(_testNamedConstantWithoutDescription)
					.When(get_description_is_called_on_NamedConstant_that_does_not_implement_IHasDescription)
					.With(a_null_named_constant_that_does_not_implement_IHasDescription)
					.Should(return_empty_description)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_NamedConstant_that_implements_IHasDescription()
			{
				Test.Given(_testNamedConstantWithDescription)
					.When(get_description_is_called_on_NamedConstant_that_implements_IHasDescription)
					.With(a_null_named_constant_that_implements_IHasDescription)
					.Should(return_empty_description)
					.Verify();
			}

			private void a_non_null_named_constant_that_does_not_implement_IHasDescription()
			{
				_testNamedConstantWithoutDescription = TestNamedConstantWithoutDescription.Bar;
			}

			private void a_non_null_named_constant_that_implements_IHasDescription()
			{
				_testNamedConstantWithDescription = TestNamedConstantWithDescription.Bar;
			}

			private void a_null_named_constant_that_does_not_implement_IHasDescription()
			{
				_testNamedConstantWithDescription = null;
			}

			private void a_null_named_constant_that_implements_IHasDescription()
			{
				_testNamedConstantWithDescription = null;
			}

			private void get_description_is_called_on_NamedConstant_that_does_not_implement_IHasDescription()
			{
				_description = _testNamedConstantWithoutDescription.GetDescription();
			}

			private void get_description_is_called_on_NamedConstant_that_implements_IHasDescription()
			{
				_description = _testNamedConstantWithDescription.GetDescription();
			}

			private void return_corresponding_description()
			{
				_description.ShouldBeEqualTo(_testNamedConstantWithDescription.Description);
			}

			private void return_empty_description()
			{
				_description.ShouldBeEqualTo("");
			}
		}
	}
}