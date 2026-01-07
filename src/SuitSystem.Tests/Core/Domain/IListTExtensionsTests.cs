using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class IListTExtensionsTests
	{
		public class Item
		{
			public int Indexer { get; set; }
			public string Name { get; set; }
		}

		[TestFixture]
		public class When_asked_to_make_ranges
		{
			private int _endValue;
			private List<Item> _inputList;
			private List<Range<Item>> _result;

			[Test][Retry(2)]
			public void Given_an_empty_input_list_should_return_empty_result()
			{
				Test.Verify(
					with_list_of_items,
					that_is_empty,
					with_end_value_of_1,
					when_asked_for_a_range,
					should_return_an_empty_IEnumerable_of_ranges
					);
			}

			[Test][Retry(2)]
			public void Given_an_input_list_with_1_item_and_end_range_6_greater_than_item_indexer_should_return_1_result()
			{
				Test.Verify(
					with_list_of_items,
					that_has_one_item,
					with_end_value_6_greater_than_last_item_indexer,
					when_asked_for_a_range,
					should_return_1_result,
					should_have_first_result_with_start_range_of_first_item_indexer,
					should_have_end_range_of_end_value,
					should_have_first_result_payload_of_first_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_input_list_with_1_item_and_end_range_equal_to_item_indexer_should_return_1_result()
			{
				Test.Verify(
					with_list_of_items,
					that_has_one_item,
					with_end_value_equal_to_item_indexer,
					when_asked_for_a_range,
					should_return_1_result,
					should_have_first_result_with_start_range_of_first_item_indexer,
					should_have_end_range_of_item_indexer,
					should_have_first_result_payload_of_first_item
					);
			}

			[Test][Retry(2)]
			public void Given_an_input_list_with_2_items_and_end_range_6_greater_than_last_item_indexer_should_return_2_results()
			{
				Test.Verify(
					with_list_of_items,
					that_has_2_items,
					with_end_value_6_greater_than_last_item_indexer,
					when_asked_for_a_range,
					should_return_2_results,
					should_have_first_result_with_start_range_of_first_item_indexer,
					should_have_first_result_with_end_range_of_second_item_indexer_minus_1,
					should_have_first_result_payload_of_first_item,
					should_have_second_result_with_start_range_of_second_item_indexer,
					should_have_second_result_with_end_range_of_end_value,
					should_have_second_result_payload_of_second_item
					);
			}

			private void should_have_end_range_of_end_value()
			{
				_result.First().End.ShouldBeEqualTo(_endValue);
			}

			private void should_have_end_range_of_item_indexer()
			{
				_result.First().End.ShouldBeEqualTo(_inputList.First().Indexer);
			}

			private void should_have_first_result_payload_of_first_item()
			{
				_result.First().Payload.ShouldBeEqualTo(_inputList.First());
			}

			private void should_have_first_result_with_end_range_of_second_item_indexer_minus_1()
			{
				_result.First().End.ShouldBeEqualTo(_result.Last().Start - 1);
			}

			private void should_have_first_result_with_start_range_of_first_item_indexer()
			{
				_result.First().Start.ShouldBeEqualTo(_inputList.First().Indexer);
			}

			private void should_have_second_result_payload_of_second_item()
			{
				_result.Last().Payload.ShouldBeEqualTo(_inputList.Last());
			}

			private void should_have_second_result_with_end_range_of_end_value()
			{
				_result.Last().End.ShouldBeEqualTo(_endValue);
			}

			private void should_have_second_result_with_start_range_of_second_item_indexer()
			{
				_result.Last().Start.ShouldBeEqualTo(_inputList.Last().Indexer);
			}

			private void should_return_1_result()
			{
				_result.Count.ShouldBeEqualTo(1);
			}

			private void should_return_2_results()
			{
				_result.Count.ShouldBeEqualTo(2);
			}

			private void should_return_an_empty_IEnumerable_of_ranges()
			{
				_result.ShouldBeEmpty();
			}

			private void that_has_2_items()
			{
				_inputList.Add(new Item
					{
						Indexer = 42
					});

				_inputList.Add(new Item
					{
						Indexer = 81
					});
			}

			private void that_has_one_item()
			{
				_inputList = new List<Item>
					{
						new Item
							{
								Indexer = 42
							}
					};
			}

			private void that_is_empty()
			{
				_inputList.Clear();
			}

			private void when_asked_for_a_range()
			{
				_result = _inputList.ToRanges(x => x.Indexer, _endValue).ToList();
			}

			private void with_end_value_6_greater_than_last_item_indexer()
			{
				_endValue = _inputList.First().Indexer + 6;
			}

			private void with_end_value_equal_to_item_indexer()
			{
				_endValue = _inputList.First().Indexer;
			}

			private void with_end_value_of_1()
			{
				_endValue = 1;
			}

			private void with_list_of_items()
			{
				_inputList = new List<Item>();
			}
		}
	}
}