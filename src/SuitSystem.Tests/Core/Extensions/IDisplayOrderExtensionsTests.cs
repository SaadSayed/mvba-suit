using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Extensions
{
	[UsedImplicitly]
	public class IDisplayOrderExtensionsTests
	{
		public class TestClass : IDisplayOrder
		{
			public int Id { get; set; }
			public int DisplayOrderNumber { get; set; }
		}

		public class TestClassThatCanBeDismissed : IDisplayOrder, ICanBeDismissed, IEquatable<TestClassThatCanBeDismissed>
		{
			public int Id { get; set; }
			public int OriginalDisplayOrderNumber { get; set; }
			public bool Inactive { get; set; }
			public int DisplayOrderNumber { get; set; }

			public bool Equals(TestClassThatCanBeDismissed other)
			{
				if (other is null)
				{
					return false;
				}
				return OriginalDisplayOrderNumber == other.OriginalDisplayOrderNumber;
			}
		}
		public class TestClassThatCanBeDeactivated : IDisplayOrder, ICanBeDeactivated, IEquatable<TestClassThatCanBeDeactivated>
		{
			public int Id { get; set; }
			public int OriginalDisplayOrderNumber { get; set; }
			public bool Inactive { get; set; }
			public int DisplayOrderNumber { get; set; }

			public bool Equals(TestClassThatCanBeDeactivated other)
			{
				if (other is null)
				{
					return false;
				}
				return OriginalDisplayOrderNumber == other.OriginalDisplayOrderNumber;
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_next_element
		{
			private IDisplayOrder _default;
			private int _expected;
			private IList<IDisplayOrder> _items;
			private IDisplayOrder _next;
			private IDisplayOrder _thisItem;

			[SetUp]
			public void BeforeEachTest()
			{
				_items = new List<IDisplayOrder>();
				_default = new TestClass
					           {
						           DisplayOrderNumber = 75
					           };

				_thisItem = new TestClass
					            {
						            DisplayOrderNumber = 6
					            };
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_only_this_item__Should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_only_this_item)
				    .Should(return_the_default)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_display_order_number_less_than_that_of_another_element_and_is_not_the_last_element()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_this_item_does_not_have_highest_display_order_number)
				    .With(given_an_element_with_display_order_number_higher_than_this_element)
				    .Should(return_the_next_highest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_display_order_number_less_than_that_of_another_element_and_is_the_last_element()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_this_item_does_not_have_highest_display_order_number)
				    .Should(return_the_next_highest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_highest_display_order_number_and_is_the_last_element__Should_return_the_first_item_in_the_list()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_an_element_with_display_order_number_lower_than_this_element)
				    .With(given_this_item_has_the_highest_display_order_number)
				    .Should(return_the_first_item_in_the_list__ordered_by_DisplayOrderNumber)
				    .Verify();
			}

			private void return_the_first_item_in_the_list__ordered_by_DisplayOrderNumber()
			{
				_next.DisplayOrderNumber.ShouldBeEqualTo(_items.OrderBy(x=>x.DisplayOrderNumber).First().DisplayOrderNumber);
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_highest_display_order_number_but_is_not_the_last_element__should_return_the_next_element()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_this_item_has_the_highest_display_order_number)
				    .With(given_an_element_with_display_order_number_lower_than_this_element)
				    .Should(return_the_next_highest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_not_containing_this_item__should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_a_list_not_containing_this_item)
				    .Should(return_the_default)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_empty_list__should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_next_element)
				    .With(given_an_empty_list)
				    .Should(return_the_default)
				    .Verify();
			}

			private void asked_to_get_the_next_element()
			{
				_next = _items.Next(_thisItem, _default);
			}

			private void given_a_list_not_containing_this_item()
			{
				_items.Remove(_thisItem);
			}

			private void given_an_element_with_display_order_number_higher_than_this_element()
			{
				_items.Add(new TestClass
					           {
						           DisplayOrderNumber = _items.Max(x => x.DisplayOrderNumber, _thisItem.DisplayOrderNumber) + 4
					           });
			}

			private void given_an_element_with_display_order_number_lower_than_this_element()
			{
				var testClass = new TestClass
				                {
					                DisplayOrderNumber = _thisItem.DisplayOrderNumber - 3
				                };
				_items.Add(testClass);
				_expected = testClass.DisplayOrderNumber;
			}

			private void given_an_empty_list()
			{
				_items.Clear();
			}

			private void given_only_this_item()
			{
				_items.Add(_thisItem);
			}

			private void given_this_item_does_not_have_highest_display_order_number()
			{
				var next = new TestClass
					           {
						           DisplayOrderNumber = _thisItem.DisplayOrderNumber + 1
					           };
				_items.Add(next);
				_items.Add(_thisItem);
				_expected = next.DisplayOrderNumber;
			}

			private void given_this_item_has_the_highest_display_order_number()
			{
				_items.Add(_thisItem);
			}

			private void return_the_default()
			{
				_next.DisplayOrderNumber.ShouldBeEqualTo(_default.DisplayOrderNumber);
			}

			private void return_the_next_highest_display_order_number()
			{
				_next.DisplayOrderNumber.ShouldBeEqualTo(_expected);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_previous_element
		{
			private IDisplayOrder _default;
			private int _expected;
			private IList<IDisplayOrder> _items;
			private IDisplayOrder _previous;
			private IDisplayOrder _thisItem;

			[SetUp]
			public void BeforeEachTest()
			{
				_items = new List<IDisplayOrder>();
				_default = new TestClass
					           {
						           DisplayOrderNumber = 75
					           };

				_thisItem = new TestClass
					            {
						            DisplayOrderNumber = 6
					            };
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_only_this_item__should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_only_this_item)
				    .Should(return_the_default)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_display_order_number_higher_than_that_of_another_element_and_is_not_the_first_element()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_this_item_does_not_have_lowest_display_order_number)
				    .With(given_an_element_with_display_order_number_lower_than_this_element)
				    .Should(return_the_previous_lowest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_display_order_number_higher_than_that_of_another_element_and_is_the_first_element()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_this_item_does_not_have_lowest_display_order_number)
				    .Should(return_the_previous_lowest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_lowest_display_order_number_and_is_the_first_element__should_return_the_last_item_in_the_list()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_an_element_with_display_order_number_higher_than_this_element)
				    .With(given_this_item_has_the_lowest_display_order_number)
					.Should(return_the_last_item_in_the_list__ordered_by_DisplayOrderNumber)
				    .Verify();
			}


			private void return_the_last_item_in_the_list__ordered_by_DisplayOrderNumber()
			{
				_previous.DisplayOrderNumber.ShouldBeEqualTo(_items.OrderByDescending(x => x.DisplayOrderNumber).First().DisplayOrderNumber);
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_this_item_with_lowest_display_order_number_but_is_not_the_first_element__should_return_the_previous_element()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_this_item_has_the_lowest_display_order_number)
				    .With(given_an_element_with_display_order_number_higher_than_this_element)
				    .Should(return_the_previous_lowest_display_order_number)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_not_containing_this_item__should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_a_list_not_containing_this_item)
				    .Should(return_the_default)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_empty_list__should_return_the_default()
			{
				Test.Static()
				    .When(asked_to_get_the_previous_element)
				    .With(given_an_empty_list)
				    .Should(return_the_default)
				    .Verify();
			}

			private void asked_to_get_the_previous_element()
			{
				_previous = _items.Previous(_thisItem, _default);
			}

			private void given_a_list_not_containing_this_item()
			{
				_items.Remove(_thisItem);
			}

			private void given_an_element_with_display_order_number_higher_than_this_element()
			{
				var testClass = new TestClass
				                {
					                DisplayOrderNumber = _items.Max(x => x.DisplayOrderNumber, _thisItem.DisplayOrderNumber) + 4
				                };
				_items.Add(testClass);
				_expected = testClass.DisplayOrderNumber;
			}

			private void given_an_element_with_display_order_number_lower_than_this_element()
			{
				_items.Add(new TestClass
					           {
						           DisplayOrderNumber = _thisItem.DisplayOrderNumber - 3
					           });
			}

			private void given_an_empty_list()
			{
				_items.Clear();
			}

			private void given_only_this_item()
			{
				_items.Add(_thisItem);
			}

			private void given_this_item_does_not_have_lowest_display_order_number()
			{
				var previous = new TestClass
					               {
						               DisplayOrderNumber = _thisItem.DisplayOrderNumber - 1
					               };
				_items.Add(previous);
				_items.Add(_thisItem);
				_expected = previous.DisplayOrderNumber;
			}

			private void given_this_item_has_the_lowest_display_order_number()
			{
				_items.Add(_thisItem);
			}

			private void return_the_default()
			{
				_previous.DisplayOrderNumber.ShouldBeEqualTo(_default.DisplayOrderNumber);
			}

			private void return_the_previous_lowest_display_order_number()
			{
				_previous.DisplayOrderNumber.ShouldBeEqualTo(_expected);
			}
		}

		[TestFixture]
		public class When_asked_to_normalize_the_display_order_numbers
		{
			private IList<TestClass> _items;
			private int _lastItem;

			[SetUp]
			public void BeforeEachTest()
			{
				_items = new List<TestClass>();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_at_least_one_item_with_display_order_number_as_zero()
			{
				Test.Static()
				    .When(asked_to_normalize_the_display_order_number)
				    .With(given_a_list_containing_at_least_one_item_with_display_order_number_as_zero)
				    .Should(normalize_the_display_order_numbers)
				    .Should(put_the_item_with_display_order_number_as_zero_in_the_end_of_the_list)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_more_than_two_items()
			{
				Test.Static()
				    .When(asked_to_normalize_the_display_order_number)
				    .With(given_more_than_two_items)
				    .Should(normalize_the_display_order_numbers)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_one_item()
			{
				Test.Static()
				    .When(asked_to_normalize_the_display_order_number)
				    .With(given_only_one_item)
				    .Should(normalize_the_display_order_numbers)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_containing_two_items()
			{
				Test.Static()
				    .When(asked_to_normalize_the_display_order_number)
				    .With(given_two_items)
				    .Should(normalize_the_display_order_numbers)
				    .Verify();
			}

			private void asked_to_normalize_the_display_order_number()
			{
				_items.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
			}

			private void given_a_list_containing_at_least_one_item_with_display_order_number_as_zero()
			{
				_items.Add(
					new TestClass
						{
							Id = 2,
							DisplayOrderNumber = 4
						});
				_items.Add(new TestClass
					           {
						           Id = 1,
						           DisplayOrderNumber = 3
					           });
				_items.Add(new TestClass
					           {
						           Id = 3,
						           DisplayOrderNumber = 7
					           });

				_lastItem = 4;
				_items.Add(new TestClass
					           {
						           Id = _lastItem,
						           DisplayOrderNumber = 0
					           });
			}

			private void given_more_than_two_items()
			{
				_items.Add(
					new TestClass
						{
							Id = 2,
							DisplayOrderNumber = 4
						});
				_items.Add(new TestClass
					           {
						           Id = 1,
						           DisplayOrderNumber = 3
					           });
				_items.Add(new TestClass
					           {
						           Id = 3,
						           DisplayOrderNumber = 7
					           });
			}

			private void given_only_one_item()
			{
				_items.Add(
					new TestClass
						{
							Id = 1,
							DisplayOrderNumber = 4
						});
			}

			private void given_two_items()
			{
				_items.Add(
					new TestClass
						{
							Id = 2,
							DisplayOrderNumber = 4
						});
				_items.Add(new TestClass
					           {
						           Id = 1,
						           DisplayOrderNumber = 3
					           });
			}

			private void normalize_the_display_order_numbers()
			{
				var id = 1;
				var displayOrderNumber = 1;
				foreach (var item in _items.OrderBy(x => x.Id))
				{
					item.Id.ShouldBeEqualTo(id++);
					item.DisplayOrderNumber.ShouldBeEqualTo(displayOrderNumber++);
				}
			}

			private void put_the_item_with_display_order_number_as_zero_in_the_end_of_the_list()
			{
				var item = _items.OrderByDescending(x => x.DisplayOrderNumber).First();
				item.Id.ShouldBeEqualTo(_lastItem);
			}
		}

		[UsedImplicitly]
		public class When_asked_to_normalize_the_display_order_numbers_of_items_that_can_be_dismissed
		{
			[TestFixture]
			public class Given_a_list_containing_both_dismissed_and_non_dismissed_items
			{
				private IList<TestClassThatCanBeDismissed> _items;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					given_both_dismissed_and_non_dismissed_items();
					when_asked_to_normalize_the_display_order_numbers();
				}

				[Test][Retry(2)]
				public void All_active_items_should_retain_the_original_sort_order_when_sorted_by_display_order_number()
				{
					var itemsInOriginalOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.OriginalDisplayOrderNumber).ToList();
					var itemsInNewOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.DisplayOrderNumber).ToList();
					itemsInOriginalOrder.ShouldContainAllInOrder(itemsInNewOrder);
				}

				[Test][Retry(2)]
				public void All_non_dismissed_items_should_come_before_all_dismissed_items()
				{
					var highestActiveDisplayOrderNumber = _items.Where(x => !x.Inactive).OrderByDescending(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					var lowestDismissedDisplayOrderNumber = _items.Where(x => x.Inactive).OrderBy(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					highestActiveDisplayOrderNumber.ShouldBeLessThan(lowestDismissedDisplayOrderNumber);
				}

				private void given_both_dismissed_and_non_dismissed_items()
				{
					_items = new List<TestClassThatCanBeDismissed>
						         {
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 75,
									         OriginalDisplayOrderNumber = 75,
									         Inactive = false
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 6,
									         OriginalDisplayOrderNumber = 6,
									         Inactive = true
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 7,
									         OriginalDisplayOrderNumber = 7,
									         Inactive = false
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 1,
									         OriginalDisplayOrderNumber = 1,
									         Inactive = true
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 8,
									         OriginalDisplayOrderNumber = 8,
									         Inactive = false
								         }
						         };
				}

				private void when_asked_to_normalize_the_display_order_numbers()
				{
					_items.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
				}
			}

			[TestFixture]
			public class Given_a_list_containing_dismissed_non_dismissed_and_a_just_dismissed_item
			{
				private IList<TestClassThatCanBeDismissed> _items;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					given_both_dismissed_and_non_dismissed_items();
					when_asked_to_normalize_the_display_order_numbers();
				}

				[Test][Retry(2)]
				public void All_active_items_should_retain_the_original_sort_order_when_sorted_by_display_order_number()
				{
					var itemsInOriginalOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.OriginalDisplayOrderNumber).ToList();
					var itemsInNewOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.DisplayOrderNumber).ToList();
					itemsInOriginalOrder.ShouldContainAllInOrder(itemsInNewOrder);
				}

				[Test][Retry(2)]
				public void All_non_dismissed_items_should_come_before_all_dismissed_items()
				{
					var highestActiveDisplayOrderNumber = _items.Where(x => !x.Inactive).OrderByDescending(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					var lowestDismissedDisplayOrderNumber = _items.Where(x => x.Inactive).OrderBy(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					highestActiveDisplayOrderNumber.ShouldBeLessThan(lowestDismissedDisplayOrderNumber);
				}

				[Test][Retry(2)]
				public void The_just_dismissed_item_should_have_the_highest_display_order_number()
				{
					var justDismissedItem = _items.Single(x => x.OriginalDisplayOrderNumber == 0);
					var highestDisplayOrderNumber = _items.OrderByDescending(x => x.DisplayOrderNumber).First();
					justDismissedItem.ShouldBeSameInstanceAs(highestDisplayOrderNumber);
				}

				private void given_both_dismissed_and_non_dismissed_items()
				{
					_items = new List<TestClassThatCanBeDismissed>
						         {
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 75,
									         OriginalDisplayOrderNumber = 75,
									         Inactive = false
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 6,
									         OriginalDisplayOrderNumber = 6,
									         Inactive = true
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 7,
									         OriginalDisplayOrderNumber = 7,
									         Inactive = false
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 0,
									         OriginalDisplayOrderNumber = 0,
									         Inactive = true
								         },
							         new TestClassThatCanBeDismissed
								         {
									         DisplayOrderNumber = 8,
									         OriginalDisplayOrderNumber = 8,
									         Inactive = false
								         }
						         };
				}

				private void when_asked_to_normalize_the_display_order_numbers()
				{
					_items.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
				}
			}
		}

		[UsedImplicitly]
		public class When_asked_to_normalize_the_display_order_numbers_of_items_that_can_be_deactivated
		{
			[TestFixture]
			public class Given_a_list_containing_both_deactivated_and_non_deactivated_items
			{
				private IList<TestClassThatCanBeDeactivated> _items;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					given_both_deactivated_and_non_deactivated_items();
					when_asked_to_normalize_the_display_order_numbers();
				}

				[Test][Retry(2)]
				public void All_active_items_should_retain_the_original_sort_order_when_sorted_by_display_order_number()
				{
					var itemsInOriginalOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.OriginalDisplayOrderNumber).ToList();
					var itemsInNewOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.DisplayOrderNumber).ToList();
					itemsInOriginalOrder.ShouldContainAllInOrder(itemsInNewOrder);
				}

				[Test][Retry(2)]
				public void All_non_deactivated_items_should_come_before_all_deactivated_items()
				{
					var highestActiveDisplayOrderNumber = _items.Where(x => !x.Inactive).OrderByDescending(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					var lowestDeactivatedDisplayOrderNumber = _items.Where(x => x.Inactive).OrderBy(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					highestActiveDisplayOrderNumber.ShouldBeLessThan(lowestDeactivatedDisplayOrderNumber);
				}

				private void given_both_deactivated_and_non_deactivated_items()
				{
					_items = new List<TestClassThatCanBeDeactivated>
						         {
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 75,
									         OriginalDisplayOrderNumber = 75,
									         Inactive = false
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 6,
									         OriginalDisplayOrderNumber = 6,
									         Inactive = true
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 7,
									         OriginalDisplayOrderNumber = 7,
									         Inactive = false
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 1,
									         OriginalDisplayOrderNumber = 1,
									         Inactive = true
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 8,
									         OriginalDisplayOrderNumber = 8,
									         Inactive = false
								         }
						         };
				}

				private void when_asked_to_normalize_the_display_order_numbers()
				{
					_items.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
				}
			}

			[TestFixture]
			public class Given_a_list_containing_deactivated_non_deactivated_and_a_just_deactivated_item
			{
				private IList<TestClassThatCanBeDeactivated> _items;

				[OneTimeSetUp]
				public void Before_first_test()
				{
					given_both_deactivated_and_non_deactivated_items();
					when_asked_to_normalize_the_display_order_numbers();
				}

				[Test][Retry(2)]
				public void All_active_items_should_retain_the_original_sort_order_when_sorted_by_display_order_number()
				{
					var itemsInOriginalOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.OriginalDisplayOrderNumber).ToList();
					var itemsInNewOrder = _items.Where(x => !x.Inactive).OrderBy(x => x.DisplayOrderNumber).ToList();
					itemsInOriginalOrder.ShouldContainAllInOrder(itemsInNewOrder);
				}

				[Test][Retry(2)]
				public void All_non_deactivated_items_should_come_before_all_deactivated_items()
				{
					var highestActiveDisplayOrderNumber = _items.Where(x => !x.Inactive).OrderByDescending(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					var lowestDeactivatedDisplayOrderNumber = _items.Where(x => x.Inactive).OrderBy(x => x.DisplayOrderNumber).First().DisplayOrderNumber;
					highestActiveDisplayOrderNumber.ShouldBeLessThan(lowestDeactivatedDisplayOrderNumber);
				}

				[Test][Retry(2)]
				public void The_just_deactivated_item_should_have_the_highest_display_order_number()
				{
					var justDeactivatedItem = _items.Single(x => x.OriginalDisplayOrderNumber == 0);
					var highestDisplayOrderNumber = _items.OrderByDescending(x => x.DisplayOrderNumber).First();
					justDeactivatedItem.ShouldBeSameInstanceAs(highestDisplayOrderNumber);
				}

				private void given_both_deactivated_and_non_deactivated_items()
				{
					_items = new List<TestClassThatCanBeDeactivated>
						         {
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 75,
									         OriginalDisplayOrderNumber = 75,
									         Inactive = false
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 6,
									         OriginalDisplayOrderNumber = 6,
									         Inactive = true
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 7,
									         OriginalDisplayOrderNumber = 7,
									         Inactive = false
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 0,
									         OriginalDisplayOrderNumber = 0,
									         Inactive = true
								         },
							         new TestClassThatCanBeDeactivated
								         {
									         DisplayOrderNumber = 8,
									         OriginalDisplayOrderNumber = 8,
									         Inactive = false
								         }
						         };
				}

				private void when_asked_to_normalize_the_display_order_numbers()
				{
					_items.Cast<IDisplayOrder>().ToList().NormalizeDisplayOrderNumbers();
				}
			}
		}
	}
}