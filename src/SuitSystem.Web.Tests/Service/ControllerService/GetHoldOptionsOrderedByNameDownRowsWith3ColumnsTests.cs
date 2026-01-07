using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Account.Mediator;

namespace SuitSystem.Web.Tests.Service.ControllerService
{
	[UsedImplicitly]
	public class GetHoldOptionsOrderedByNameDownRowsWith3ColumnsTests
	{
		[TestFixture]
		public class When_asked_to_GetHoldKeyValuesOrderedDown
		{
			[Test][Retry(2)]
			public void Given_number_holds_is_3__should_get_holds_in_same_order()
			{
				var input = new List<Hold>
				{
                    new Hold { Name = "A", Key = "A"},
                    new Hold { Name = "B", Key = "B"},
                    new Hold { Name = "C", Key = "C"},
                };
				var result = GetHoldOptionsOrderedByNameDownRowsWith3Columns.GetHoldKeyValuesOrderedDown(input);
				result.Count.ShouldBeEqualTo(input.Count);
				result[0].Key.ShouldBeEqualTo(input[0].Name);
				result[1].Key.ShouldBeEqualTo(input[1].Name);
				result[2].Key.ShouldBeEqualTo(input[2].Name);
			}

			[Test][Retry(2)]
			public void Given_number_holds_divided_by_3_has_remainder_0__should_get_holds_ordered_down_the_rows_with_correct_number_of_rows()
			{
				var input = new List<Hold>
				{
					new Hold { Name = "A", Key = "A"}, 
					new Hold { Name = "B", Key = "B"}, 
					new Hold { Name = "C", Key = "C"},
					new Hold { Name = "D", Key = "D"},
					new Hold { Name = "E", Key = "E"},
					new Hold { Name = "F", Key = "F"},
				};
				var result = GetHoldOptionsOrderedByNameDownRowsWith3Columns.GetHoldKeyValuesOrderedDown(input);
				result.Count.ShouldBeEqualTo(input.Count);
				// 1st row
				result[0].Key.ShouldBeEqualTo(input[0].Name); 
				result[1].Key.ShouldBeEqualTo(input[2].Name);
				result[2].Key.ShouldBeEqualTo(input[4].Name);
				// 2nd row
				result[3].Key.ShouldBeEqualTo(input[1].Name); 
				result[4].Key.ShouldBeEqualTo(input[3].Name);
				result[5].Key.ShouldBeEqualTo(input[5].Name);
			}

			[Test][Retry(2)]
			public void Given_number_holds_divided_by_3_has_remainder_1__should_get_holds_ordered_down_the_rows_with_correct_number_of_rows()
			{
				var input = new List<Hold>
				{
                    new Hold { Name = "A", Key = "A"},
                    new Hold { Name = "B", Key = "B"},
                    new Hold { Name = "C", Key = "C"},
                    new Hold { Name = "D", Key = "D"},
                    new Hold { Name = "E", Key = "E"},
                    new Hold { Name = "F", Key = "F"},
                    new Hold { Name = "G", Key = "G"},
                };
				var result = GetHoldOptionsOrderedByNameDownRowsWith3Columns.GetHoldKeyValuesOrderedDown(input);
				result.Count.ShouldBeEqualTo(input.Count);
				// 1st row
				result[0].Key.ShouldBeEqualTo(input[0].Name); 
				result[1].Key.ShouldBeEqualTo(input[3].Name);
				result[2].Key.ShouldBeEqualTo(input[5].Name);
				// 2nd row
				result[3].Key.ShouldBeEqualTo(input[1].Name); 
				result[4].Key.ShouldBeEqualTo(input[4].Name);
				result[5].Key.ShouldBeEqualTo(input[6].Name);
				// 3rd row
				result[6].Key.ShouldBeEqualTo(input[2].Name);
			}

			[Test][Retry(2)]
			public void Given_number_holds_divided_by_3_has_remainder_2__should_get_holds_ordered_down_the_rows_with_correct_number_of_rows()
			{
				var input = new List<Hold>
				{
                    new Hold { Name = "A", Key = "A"},
                    new Hold { Name = "B", Key = "B"},
                    new Hold { Name = "C", Key = "C"},
                    new Hold { Name = "D", Key = "D"},
                    new Hold { Name = "E", Key = "E"},
                    new Hold { Name = "F", Key = "F"},
                    new Hold { Name = "G", Key = "G"},
					new Hold { Name = "H", Key = "H"},
				};
				var result = GetHoldOptionsOrderedByNameDownRowsWith3Columns.GetHoldKeyValuesOrderedDown(input);
				result.Count.ShouldBeEqualTo(input.Count);
				// 1st row
				result[0].Key.ShouldBeEqualTo(input[0].Name); 
				result[1].Key.ShouldBeEqualTo(input[3].Name);
				result[2].Key.ShouldBeEqualTo(input[6].Name);
				// 2nd row
				result[3].Key.ShouldBeEqualTo(input[1].Name); 
				result[4].Key.ShouldBeEqualTo(input[4].Name);
				result[5].Key.ShouldBeEqualTo(input[7].Name);
				// 3rd row
				result[6].Key.ShouldBeEqualTo(input[2].Name);
				result[7].Key.ShouldBeEqualTo(input[5].Name);
			}
		}
	}
}
