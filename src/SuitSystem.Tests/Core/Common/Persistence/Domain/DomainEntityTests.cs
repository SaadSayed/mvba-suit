using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Tests.Core.Common.Persistence.Domain
{
	public class DomainEntityWithNoNaturalKeys : DomainEntity<DomainEntityWithNoNaturalKeys>
	{
		public int Age { get; set; }

		public string Description { get; set; }

		public string Name { get; set; }
	}

	public class DomainEntityWithNonUserNaturalKeys : DomainEntity<DomainEntityWithNonUserNaturalKeys>
	{
		[NaturalKey]
		public int Age { get; set; }

		public string Description { get; set; }

		[NaturalKey]
		public string Name { get; set; }
	}

	public class DomainEntityWithReferenceNaturalKeys : DomainEntity<DomainEntityWithReferenceNaturalKeys>
	{
		public string Description { get; set; }

		[NaturalKey]
		public string Name { get; set; }

		[NaturalKey]
		public ComponentTests.ReferenceEntity SomeEntity { get; set; }
	}

	public class DomainEntityWithValueTypeNaturalKeys : DomainEntity<DomainEntityWithValueTypeNaturalKeys>
	{
		[NaturalKey]
		public int Age { get; set; }

		[NaturalKey]
		public int Year { get; set; }
	}

	public class DomainEntityWithCollectionNaturalKeys : DomainEntity<DomainEntityWithCollectionNaturalKeys>
	{
		[NaturalKey]
		public IList<int> Ages { get; set; }

		[NaturalKey]
		public IList<int> Years { get; set; }
	}

	public class DomainEntityWithComponentNaturalKeys : DomainEntity<DomainEntityWithComponentNaturalKeys>
	{
		[NaturalKey]
		public int Age { get; set; }

		public string Description { get; set; }

		[NaturalKey]
		public string Name { get; set; }

		[NaturalKey]
		public ComponentTests.ComponentWithNonUserTypeKeys SomeComponent { get; set; }
	}

	public class DomainEntityTests
	{
		[TestFixture]
		public class When_asked_if_a_domain_entity_has_only_default_natural_keys
		{
			private DomainEntity _input;
			private bool _result;

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_collection_natural_keys_where_one_has_a_non_null_empty_value()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_collection_natural_keys)
					.With(a_non_null_collection_natural_key_value)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_collection_natural_keys_where_one_is_not_empty()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_collection_natural_keys)
					.With(a_non_empty_collection_natural_key_value)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_collection_natural_keys_with_default_values()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_collection_natural_keys)
					.With(default_natural_key_values)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_no_natural_keys()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_no_natural_keys)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_reference_natural_keys_where_one_has_a_non_default_value()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_reference_natural_keys)
					.With(a_non_default_reference_natural_key_value)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_reference_natural_keys_with_default_values()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_reference_natural_keys)
					.With(default_natural_key_values)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_value_type_natural_keys_where_one_has_a_non_default_value()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_value_type_natural_keys)
					.With(a_non_default_value_type_natural_key_value)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_domain_entity_that_has_value_type_natural_keys_with_default_values()
			{
				Test.Given(_input)
					.When(asked_if_it_has_only_default_natural_keys)
					.With(a_domain_entity_that_has_value_type_natural_keys)
					.With(default_natural_key_values)
					.Should(return_true)
					.Verify();
			}

			private void a_domain_entity_that_has_collection_natural_keys()
			{
				_input = new DomainEntityWithCollectionNaturalKeys();
			}

			private void a_domain_entity_that_has_no_natural_keys()
			{
				_input = new DomainEntityWithNoNaturalKeys();
			}

			private void a_domain_entity_that_has_reference_natural_keys()
			{
				_input = new DomainEntityWithComponentNaturalKeys();
			}

			private void a_domain_entity_that_has_value_type_natural_keys()
			{
				_input = new DomainEntityWithValueTypeNaturalKeys();
			}

			private void a_non_default_reference_natural_key_value()
			{
				var nameProperty = _input
					.GetNaturalKeys()
					.First(x => x.Name == "Name");
				nameProperty.SetValue(_input, "Bob", null);
			}

			private void a_non_default_value_type_natural_key_value()
			{
				var nameProperty = _input
					.GetNaturalKeys()
					.First(x => x.Name == "Year");
				nameProperty.SetValue(_input, 2010, null);
			}

			private void a_non_empty_collection_natural_key_value()
			{
				var nameProperty = _input
					.GetNaturalKeys()
					.First(x => x.Name == "Years");
				nameProperty.SetValue(_input, new List<int>
					{
						2001,
						2003,
						2008
					}, null);
			}

			private void a_non_null_collection_natural_key_value()
			{
				var nameProperty = _input
					.GetNaturalKeys()
					.First(x => x.Name == "Years");
				nameProperty.SetValue(_input, new List<int>(), null);
			}

			private void asked_if_it_has_only_default_natural_keys()
			{
				_result = _input.HasOnlyDefaultNaturalKeys();
			}

			private void default_natural_key_values()
			{
				var keys = _input.GetNaturalKeys();
				foreach (var propertyInfo in keys)
				{
					object instance = null;
					if (propertyInfo.PropertyType.IsValueType)
					{
						instance = Activator.CreateInstance(propertyInfo.PropertyType);
					}
					propertyInfo.SetValue(_input, instance, null);
				}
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
		public class When_asked_to_compare_two_domain_entities
		{
			private const int Age = 12;
			private const string Description = "Description";
			private const int Id = 1145;
			private const string Name = "John Doe";
			private DomainEntity _input;
			private object _other;
			private bool _result;

			[Test][Retry(2)]
			public void Given_persisted_entity_and_transient_entity_with_matching_keys()
			{
				Test.Verify(
					with_a_persisted_entity,
					with_a_matching_entity_that_has_not_been_saved,
					when_equals_is_called,
					should_return_true);
			}

			[Test][Retry(2)]
			public void Given_two_persisted_entities_with_matching_keys_and_different_ids()
			{
				Test.Verify(
					with_a_persisted_entity,
					with_a_matching_entity_that_has_been_saved_with_a_different_id,
					when_equals_is_called,
					should_return_false);
			}

			[Test][Retry(2)]
			public void Given_two_persisted_entities_with_matching_keys_and_same_ids()
			{
				Test.Verify(
					with_a_persisted_entity,
					with_a_matching_entity_that_has_been_saved_with_the_same_id,
					when_equals_is_called,
					should_return_true);
			}

			private void should_return_false()
			{
				_result.ShouldBeFalse();
			}

			private void should_return_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_equals_is_called()
			{
				_result = _input.Equals(_other);
			}

			private void with_a_matching_entity_that_has_been_saved_with_a_different_id()
			{
				_other = new DomainEntityWithComponentNaturalKeys
					{
						Id = 2,
						Age = Age,
						Description = Description,
						Name = Name
					};
			}

			private void with_a_matching_entity_that_has_been_saved_with_the_same_id()
			{
				_other = new DomainEntityWithNonUserNaturalKeys
					{
						Id = Id,
						Age = Age,
						Description = Description,
						Name = Name
					};
			}

			private void with_a_matching_entity_that_has_not_been_saved()
			{
				_other = new DomainEntityWithNonUserNaturalKeys
					{
						Id = 0,
						Age = Age,
						Description = Description,
						Name = Name
					};
			}

			private void with_a_persisted_entity()
			{
				_input = new DomainEntityWithNonUserNaturalKeys
					{
						Id = Id,
						Age = Age,
						Description = Description,
						Name = Name
					};
			}
		}

		[TestFixture]
		public class When_asked_to_compare_two_domain_entities_with_component_natural_keys
		{
			private const int Age = 12;
			private const string Description = "Description";
			private const string Name = "John Doe";
			private DomainEntity _input;
			private object _other;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var component = new ComponentTests.ComponentWithNonUserTypeKeys
					{
						Age = Age,
						Name = Name
					};

				_input = new DomainEntityWithComponentNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = Name,
						SomeComponent = component
					};
			}

			[Test][Retry(2)]
			public void Given_a_different_type_of_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_different_type_of_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_null_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_matching_domain_entities()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_matching_domain_entity)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_non_matching_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_matching_domain_entity)
					.Should(return_false)
					.Verify();
			}

			private void a_different_type_of_domain_entity()
			{
				_other = new DomainEntityWithReferenceNaturalKeys();
			}

			private void a_matching_domain_entity()
			{
				var component = new ComponentTests.ComponentWithNonUserTypeKeys
					{
						Age = Age,
						Name = Name
					};

				_other = new DomainEntityWithComponentNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = Name,
						SomeComponent = component
					};
			}

			private void a_non_domain_entity()
			{
				_other = new ComponentTests.ComponentWithUserTypeKeys();
			}

			private void a_non_matching_domain_entity()
			{
				var component = new ComponentTests.ComponentWithNonUserTypeKeys
					{
						Age = 34,
						Name = Name
					};

				_other = new DomainEntityWithComponentNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = Name,
						SomeComponent = component
					};
			}

			private void a_null_domain_entity()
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
		public class When_asked_to_compare_two_domain_entities_with_non_user_type_natural_keys
		{
			private const int Age = 12;
			private const string Description = "Description";
			private const string Name = "John Doe";
			private DomainEntity _input;
			private object _other;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_input = new DomainEntityWithNonUserNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = Name
					};
			}

			[Test][Retry(2)]
			public void Given_a_different_type_of_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_different_type_of_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_null_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_matching_domain_entities()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_matching_domain_entity)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_non_matching_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_matching_domain_entity)
					.Should(return_false)
					.Verify();
			}

			private void a_different_type_of_domain_entity()
			{
				_other = new DomainEntityWithReferenceNaturalKeys();
			}

			private void a_matching_domain_entity()
			{
				_other = new DomainEntityWithNonUserNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = Name
					};
			}

			private void a_non_domain_entity()
			{
				_other = new ComponentTests.ComponentWithUserTypeKeys();
			}

			private void a_non_matching_domain_entity()
			{
				_other = new DomainEntityWithNonUserNaturalKeys
					{
						Age = Age,
						Description = Description,
						Name = "Some Other Name"
					};
			}

			private void a_null_domain_entity()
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
		public class When_asked_to_compare_two_domain_entities_with_reference_natural_keys
		{
			private const string Description = "Description";
			private const string Name = "John Doe";
			private DomainEntity _input;
			private object _other;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var entity = new ComponentTests.ReferenceEntity
					{
						Id = 1,
						Description = "Desc",
						Address = "New Address"
					};

				_input = new DomainEntityWithReferenceNaturalKeys
					{
						Description = Description,
						Name = Name,
						SomeEntity = entity
					};
			}

			[Test][Retry(2)]
			public void Given_a_different_type_of_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_different_type_of_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_null_domain_entity)
					.Should(return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_matching_domain_entities()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_matching_domain_entity)
					.Should(return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_non_matching_domain_entity()
			{
				Test.Given(_input)
					.When(equals_is_called)
					.With(a_non_matching_domain_entity)
					.Should(return_false)
					.Verify();
			}

			private void a_different_type_of_domain_entity()
			{
				_other = new DomainEntityWithComponentNaturalKeys();
			}

			private void a_matching_domain_entity()
			{
				var entity = new ComponentTests.ReferenceEntity
					{
						Id = 1,
						Description = "Desc",
						Address = "New Address"
					};

				_other = new DomainEntityWithReferenceNaturalKeys
					{
						Description = Description,
						Name = Name,
						SomeEntity = entity
					};
			}

			private void a_non_domain_entity()
			{
				_other = new ComponentTests.ComponentWithUserTypeKeys();
			}

			private void a_non_matching_domain_entity()
			{
				var entity = new ComponentTests.ReferenceEntity
					{
						Id = 0,
						Description = "Desc",
						Address = "Old Address"
					};

				_other = new DomainEntityWithReferenceNaturalKeys
					{
						Description = Description,
						Name = Name,
						SomeEntity = entity
					};
			}

			private void a_null_domain_entity()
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