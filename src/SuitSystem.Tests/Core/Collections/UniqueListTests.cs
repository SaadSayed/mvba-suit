using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Collections;
using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Tests.Core.Collections
{
	[UsedImplicitly]
	public class UniqueListTests
	{
		public class EntityWithName : DomainEntity<EntityWithName>
		{
			[NaturalKey]
			public string Name { get; set; }
		}

		[TestFixture]
		public class When_asked_for_a_count_of_the_items_in_the_list
		{
			private UniqueList<EntityWithName> _list;
			private int _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_two_items()
			{
				Test.Verify(
					with_a_random_item,
					with_a_random_item,
					when_asked_for_a_count_of_the_items_in_the_list,
					should_return_two
					);
			}

			[Test][Retry(2)]
			public void Given_an_empty_list()
			{
				Test.Verify(
					with_an_empty_list,
					when_asked_for_a_count_of_the_items_in_the_list,
					should_return_zero
					);
			}

			private void should_return_two()
			{
				_result.ShouldBeEqualTo(2);
			}

			private void should_return_zero()
			{
				_result.ShouldBeEqualTo(0);
			}

			private void when_asked_for_a_count_of_the_items_in_the_list()
			{
				_result = _list.Count;
			}

			private void with_a_random_item()
			{
				_list.Add(new EntityWithName
					{
						Name = Guid.NewGuid().ToString()
					});
			}

			private void with_an_empty_list()
			{
				_list.Clear();
			}
		}

		[TestFixture]
		public class When_asked_for_the_list_index_of_an_item
		{
			private int _expectedIndex;
			private EntityWithName _item;
			private EntityWithName _john;
			private UniqueList<EntityWithName> _list;
			private int _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_expectedIndex = -1;
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_an_item_that_matches_an_item_in_the_list_by_natural_key()
			{
				Test.Verify(
					with_an_item_having_the_natural_key_Mary_in_the_list,
					with_an_item_having_the_natural_key_John_in_the_list,
					with_the_item_to_find_being_a_new_object_with_the_same_natural_key_as_the_John_object,
					when_asked_for_the_list_index_of_the_item,
					should_return_the_list_index_of_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_matches_an_item_in_the_list_by_reference()
			{
				Test.Verify(
					with_an_item_having_the_natural_key_Mary_in_the_list,
					with_an_item_having_the_natural_key_John_in_the_list,
					with_the_item_to_find_being_the_John_object,
					when_asked_for_the_list_index_of_the_item,
					should_return_the_list_index_of_the_item
					);
			}

			private void should_return_the_list_index_of_the_item()
			{
				_result.ShouldBeEqualTo(_expectedIndex);
			}

			private void when_asked_for_the_list_index_of_the_item()
			{
				_result = _list.IndexOf(_item);
			}

			private void with_an_item_having_the_natural_key_John_in_the_list()
			{
				_john = new EntityWithName
					{
						Name = "John"
					};
				_list.Add(_john);
				_expectedIndex++;
			}

			private void with_an_item_having_the_natural_key_Mary_in_the_list()
			{
				_expectedIndex++;
				_list.Add(new EntityWithName
					{
						Name = "Mary"
					});
			}

			private void with_the_item_to_find_being_a_new_object_with_the_same_natural_key_as_the_John_object()
			{
				_item = new EntityWithName
					{
						Name = "John"
					};
			}

			private void with_the_item_to_find_being_the_John_object()
			{
				_item = _john;
			}
		}

		[TestFixture]
		public class When_asked_if_the_list_contains_an_item
		{
			private EntityWithName _item;
			private UniqueList<EntityWithName> _list;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_the_list_contains_the_item()
			{
				Test.Verify(
					with_the_item_in_the_list,
					when_asked_if_the_list_contains_the_item,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_the_list_does_not_contain_the_item()
			{
				Test.Verify(
					with_a_different_item_in_the_list,
					when_asked_if_the_list_contains_the_item,
					should_return_false
					);
			}

			private void should_return_false()
			{
				_result.ShouldBeFalse();
			}

			private void should_return_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_asked_if_the_list_contains_the_item()
			{
				_result = _list.Contains(_item);
			}

			private void with_a_different_item_in_the_list()
			{
				_list.Add(new EntityWithName
					{
						Name = "Mary"
					});
			}

			private void with_the_item_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "Bob"
					};
				_list.Add(_item);
			}
		}

		[TestFixture]
		public class When_asked_to_add_an_item_to_the_list
		{
			private int _expectedCount;
			private EntityWithName _item;
			private EntityWithName _john;
			private UniqueList<EntityWithName> _list;

			[SetUp]
			public void BeforeEachTest()
			{
				_expectedCount = 0;
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_a_null_item()
			{
				Test.Verify(
					with_a_null_item,
					when_asked_to_add_the_item_to_the_list,
					should_not_add_the_item_to_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_having_only_default_natural_keys()
			{
				Test.Verify(
					with_an_item_having_only_default_natural_keys,
					when_asked_to_add_the_item_to_the_list,
					should_not_add_the_item_to_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_natural_keys()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list,
					when_asked_to_add_the_item_to_the_list,
					should_not_add_the_item_to_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_reference()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list,
					when_asked_to_add_the_item_to_the_list,
					should_not_add_the_item_to_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_does_not_match_one_already_in_the_list()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list,
					when_asked_to_add_the_item_to_the_list,
					should_add_the_item_to_the_list
					);
			}

			private void should_add_the_item_to_the_list()
			{
				_list.Count.ShouldBeEqualTo(_expectedCount);
				_list.Contains(_item).ShouldBeTrue();
			}

			private void should_not_add_the_item_to_the_list()
			{
				_list.Count.ShouldBeEqualTo(_expectedCount);
			}

			private void when_asked_to_add_the_item_to_the_list()
			{
				_list.Add(_item);
			}

			private void with_a_null_item()
			{
				_item = null;
			}

			private void with_an_item_having_only_default_natural_keys()
			{
				_item = new EntityWithName();
			}

			private void with_an_item_in_the_list()
			{
				_john = new EntityWithName
					{
						Name = "John"
					};
				_list.Add(_john);
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "John"
					};
			}

			private void with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "Mary"
					};
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list()
			{
				_item = _john;
			}
		}

		[TestFixture]
		public class When_asked_to_clear_the_list
		{
			private UniqueList<EntityWithName> _list;

			[SetUp]
			public void BeforeEachTest()
			{
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_a_non_empty_list()
			{
				Test.Verify(
					with_a_non_empty_list,
					when_asked_to_clear_the_list,
					should_remove_all_items_from_the_list
					);
			}

			private void should_remove_all_items_from_the_list()
			{
				_list.Count.ShouldBeEqualTo(0);
			}

			private void when_asked_to_clear_the_list()
			{
				_list.Clear();
			}

			private void with_a_non_empty_list()
			{
				_list.Add(new EntityWithName
					{
						Name = "John"
					});
				_list.Count.ShouldNotBeEqualTo(0);
			}
		}

		[TestFixture]
		public class When_asked_to_insert_an_item_into_the_list_at_a_particular_index
		{
			private int _expectedCount;
			private int _index;
			private EntityWithName _item;
			private EntityWithName _john;
			private UniqueList<EntityWithName> _list;

			[SetUp]
			public void BeforeEachTest()
			{
				_index = 0;
				_expectedCount = 0;
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_a_null_item()
			{
				Test.Verify(
					with_a_null_item,
					when_asked_to_insert_the_item_into_the_list_at_a_particular_index,
					should_not_insert_the_item_into_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_having_only_default_natural_keys()
			{
				Test.Verify(
					with_an_item_having_only_default_natural_keys,
					when_asked_to_insert_the_item_into_the_list_at_a_particular_index,
					should_not_insert_the_item_into_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_natural_keys()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list,
					when_asked_to_insert_the_item_into_the_list_at_a_particular_index,
					should_not_insert_the_item_into_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_reference()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list,
					when_asked_to_insert_the_item_into_the_list_at_a_particular_index,
					should_not_insert_the_item_into_the_list
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_does_not_match_one_already_in_the_list()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list,
					when_asked_to_insert_the_item_into_the_list_at_a_particular_index,
					should_insert_the_item_into_the_list,
					should_insert_the_item_into_the_list_at_the_requested_index
					);
			}

			private void should_insert_the_item_into_the_list()
			{
				_list.Count.ShouldBeEqualTo(_expectedCount);
				_list.Contains(_item).ShouldBeTrue();
			}

			private void should_insert_the_item_into_the_list_at_the_requested_index()
			{
				_list[_index].ShouldBeEqualTo(_item);
			}

			private void should_not_insert_the_item_into_the_list()
			{
				_list.Count.ShouldBeEqualTo(_expectedCount);
			}

			private void when_asked_to_insert_the_item_into_the_list_at_a_particular_index()
			{
				_list.Insert(_index, _item);
			}

			private void with_a_null_item()
			{
				_item = null;
			}

			private void with_an_item_having_only_default_natural_keys()
			{
				_item = new EntityWithName();
			}

			private void with_an_item_in_the_list()
			{
				_john = new EntityWithName
					{
						Name = "John"
					};
				_list.Add(_john);
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "John"
					};
			}

			private void with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "Mary"
					};
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list()
			{
				_item = _john;
			}
		}

		[TestFixture]
		public class When_asked_to_remove_an_item_from_the_list
		{
			private EntityWithName _item;
			private EntityWithName _john;
			private UniqueList<EntityWithName> _list;

			[SetUp]
			public void BeforeEachTest()
			{
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_an_item_that_exists_in_the_list_by_natural_key()
			{
				Test.Verify(
					with_an_item_having_the_natural_key_John_in_the_list,
					with_an_item_having_the_natural_key_Mary_in_the_list,
					with_the_item_to_remove_being_a_new_object_having_the_natural_key_John,
					when_asked_to_remove_the_item,
					should_remove_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_exists_in_the_list_by_reference()
			{
				Test.Verify(
					with_an_item_having_the_natural_key_John_in_the_list,
					with_an_item_having_the_natural_key_Mary_in_the_list,
					with_the_item_to_remove_being_the_John_object,
					when_asked_to_remove_the_item,
					should_remove_the_item
					);
			}

			private void should_remove_the_item()
			{
				_list.Count.ShouldBeEqualTo(1);
				_list.Contains(_item).ShouldBeFalse();
			}

			private void when_asked_to_remove_the_item()
			{
				_list.Remove(_item);
			}

			private void with_an_item_having_the_natural_key_John_in_the_list()
			{
				_john = new EntityWithName
					{
						Name = "John"
					};
				_list.Add(_john);
			}

			private void with_an_item_having_the_natural_key_Mary_in_the_list()
			{
				_list.Add(new EntityWithName
					{
						Name = "Mary"
					});
			}

			private void with_the_item_to_remove_being_a_new_object_having_the_natural_key_John()
			{
				_item = new EntityWithName
					{
						Name = "John"
					};
			}

			private void with_the_item_to_remove_being_the_John_object()
			{
				_item = _john;
			}
		}

		[TestFixture]
		public class When_asked_to_replace_the_list_item_at_a_particular_index
		{
			private int _expectedCount;
			private int _index;
			private EntityWithName _item;
			private EntityWithName _john;
			private UniqueList<EntityWithName> _list;

			[SetUp]
			public void BeforeEachTest()
			{
				_index = 0;
				_expectedCount = 0;
				_list = new UniqueList<EntityWithName>();
			}

			[Test][Retry(2)]
			public void Given_a_negative_index()
			{
				Test.VerifyThrowsException<ArgumentOutOfRangeException>(
					with_a_negative_index,
					when_asked_to_replace_the_list_item_at_a_particular_index
					);
			}

			[Test][Retry(2)]
			public void Given_a_null_item()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_a_null_item,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_not_replace_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_index_higher_than_the_size_of_the_collection()
			{
				Test.VerifyThrowsException<ArgumentOutOfRangeException>(
					with_an_index_higher_than_the_size_of_the_collection,
					when_asked_to_replace_the_list_item_at_a_particular_index
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_having_only_default_natural_keys()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_an_item_having_only_default_natural_keys,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_not_replace_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_natural_keys_at_a_different_index()
			{
				Test.Verify(
					with_a_non_matching_item_in_the_list,
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_not_replace_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_natural_keys_at_the_requested_index()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_a_non_matching_item_in_the_list,
					with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_replace_the_list_item_at_the_requested_index
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_reference_at_a_different_index()
			{
				Test.Verify(
					with_a_non_matching_item_in_the_list,
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_not_replace_the_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_already_exists_in_the_list_by_reference_at_a_the_requested_index()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_a_non_matching_item_in_the_list,
					with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_replace_the_list_item_at_the_requested_index
					);
			}

			[Test][Retry(2)]
			public void Given_an_item_that_does_not_match_one_already_in_the_list()
			{
				Test.Verify(
					with_an_item_in_the_list,
					with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list,
					when_asked_to_replace_the_list_item_at_a_particular_index,
					should_replace_the_list_item_at_the_requested_index
					);
			}

			private void should_not_replace_the_item()
			{
				_list.Count.ShouldBeEqualTo(_expectedCount);
			}

			private void should_replace_the_list_item_at_the_requested_index()
			{
				_list[_index].ShouldBeEqualTo(_item);
			}

			private void when_asked_to_replace_the_list_item_at_a_particular_index()
			{
				_list[_index] = _item;
			}

			private void with_a_negative_index()
			{
				_index = -1;
			}

			private void with_a_non_matching_item_in_the_list()
			{
				_list.Add(new EntityWithName
					{
						Name = "Mary"
					});
				_expectedCount++;
			}

			private void with_a_null_item()
			{
				_item = null;
			}

			private void with_an_index_higher_than_the_size_of_the_collection()
			{
				_index = 100;
			}

			private void with_an_item_having_only_default_natural_keys()
			{
				_item = new EntityWithName();
			}

			private void with_an_item_in_the_list()
			{
				_john = new EntityWithName
					{
						Name = "John"
					};
				_list.Add(_john);
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_a_new_object_having_the_same_natural_keys_as_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "John"
					};
			}

			private void with_the_item_to_add_to_the_list_being_one_that_does_not_match_one_already_in_the_list()
			{
				_item = new EntityWithName
					{
						Name = "Mary"
					};
				_expectedCount++;
			}

			private void with_the_item_to_add_to_the_list_being_the_same_object_as_one_already_in_the_list()
			{
				_item = _john;
			}
		}
	}
}