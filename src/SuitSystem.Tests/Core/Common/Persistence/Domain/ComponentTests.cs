using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Tests.Core.Common.Persistence.Domain
{
	[UsedImplicitly]
	public class ComponentTests
	{
		public class ComponentWithNonUserTypeKeys : Component<ComponentWithNonUserTypeKeys>
		{
			[ComponentKey]
			public int Age { get; set; }

			[ComponentKey]
			public string Name { get; set; }
		}

		public class ComponentWithUserTypeKeys : Component<ComponentWithUserTypeKeys>
		{
			[ComponentKey]
			public int Age { get; set; }

			[ComponentKey]
			public ReferenceEntity SomeEntity { get; set; }
		}

		public class ReferenceEntity : DomainEntity<ReferenceEntity>
		{
			[NaturalKey]
			public string Address { get; set; }
			public string Description { get; set; }
		}

		[TestFixture]
		public class When_asked_to_compare_two_components
		{
			private const int Age = 12;
			private Component _input;
			private object _other;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var entity = new ReferenceEntity
					{
						Id = 1,
						Description = "Desc",
						Address = "New Address"
					};

				_input = new ComponentWithUserTypeKeys
					{
						Age = Age,
						SomeEntity = entity
					};
			}

			[Test][Retry(2)]
			public void Given_a_different_type_of_component()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_different_type_of_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_component()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_null_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_matching_components()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_matching_component)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_non_matching_components()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_matching_component)
					.Should(return_false)
					.Verify();
			}

			private void a_different_type_of_component()
			{
				_other = new ComponentWithNonUserTypeKeys();
			}

			private void a_matching_component()
			{
				var entity = new ReferenceEntity
					{
						Id = 1,
						Description = "Desc",
						Address = "New Address"
					};

				_other = new ComponentWithUserTypeKeys
					{
						Age = Age,
						SomeEntity = entity
					};
			}

			private void a_non_component()
			{
				_other = new ReferenceEntity();
			}

			private void a_non_matching_component()
			{
				var entity = new ReferenceEntity
					{
						Description = "Desc",
						Address = "Old Address"
					};

				_other = new ComponentWithUserTypeKeys
					{
						Age = Age,
						SomeEntity = entity
					};
			}

			private void a_null_component()
			{
				_other = null;
			}

			private void equals_is_called()
			{
				_result = _input.Equals(_other);
			}

			private void return_false()
			{
				_result.ShouldBeFalse();
			}

			private void return_true()
			{
				_result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_compare_two_components_with_non_user_type_keys
		{
			private const int Age = 12;
			private const string Name = "John Doe";
			private Component _input;
			private object _other;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_input = new ComponentWithNonUserTypeKeys
					{
						Age = Age,
						Name = Name
					};
			}

			[Test][Retry(2)]
			public void Given_a_different_type_of_component()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_different_type_of_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_component()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_null_component)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_matching_components()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_matching_component)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_non_matching_components()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_matching_component)
					.Should(return_false)
					.Verify();
			}

			private void a_different_type_of_component()
			{
				_other = new ComponentWithUserTypeKeys();
			}

			private void a_matching_component()
			{
				_other = new ComponentWithNonUserTypeKeys
					{
						Age = Age,
						Name = Name
					};
			}

			private void a_non_component()
			{
				_other = new ReferenceEntity();
			}

			private void a_non_matching_component()
			{
				_other = new ComponentWithNonUserTypeKeys
					{
						Age = 34,
						Name = Name
					};
			}

			private void a_null_component()
			{
				_other = null;
			}

			private void equals_is_called()
			{
				_result = _input.Equals(_other);
			}

			private void return_false()
			{
				_result.ShouldBeFalse();
			}

			private void return_true()
			{
				_result.ShouldBeTrue();
			}
		}
	}
}