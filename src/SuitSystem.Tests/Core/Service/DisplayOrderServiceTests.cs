using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class DisplayOrderServiceTests
	{
		[TestFixture]
		public class When_asked_to_assign_display_order_to_a_list_of_domain_entities
		{
			private List<Defendant> _defendants;
			private IDisplayOrderService _displayOrderService;
			private List<int> _source;

			[SetUp]
			public void BeforeEachTest()
			{
				_displayOrderService = new DisplayOrderService();
			}

			[Test][Retry(2)]
			public void Given_a_list_with_multiple_elements()
			{
				Test.Given(_displayOrderService)
					.When(Asked_to_assign_display_order)
					.With(List_with_multiple_elements)
					.Should(Set_the_display_order_number)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_with_multiple_elements_with_non_matching_id()
			{
				Test.Given(_displayOrderService)
					.When(Asked_to_assign_display_order)
					.With(List_with_multiple_elements_with_non_matching_id)
					.Should(Set_the_display_order_number)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_with_one_element()
			{
				Test.Given(_displayOrderService)
					.When(Asked_to_assign_display_order)
					.With(List_with_one_element)
					.Should(Set_the_display_order_number)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_empty_list()
			{
				Test.Given(_displayOrderService)
					.When(Asked_to_assign_display_order)
					.With(Empty_list)
					.Should(Do_nothing)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_not_all_elements_of_the_target_list_are_in_the_id_list()
			{
				Test.Given(_displayOrderService)
					.When(Asked_to_assign_display_order)
					.With(List_where_not_all_target_list_ids_are_in_the_source_list)
					.Should(Set_the_display_order_number)
					.Verify();
			}

			private void Asked_to_assign_display_order()
			{
				_displayOrderService.ReAssignDisplayOrder(_source, _defendants);
			}

			private void Do_nothing()
			{
				_source.Count.ShouldBeEqualTo(0);
				_defendants.Count.ShouldBeEqualTo(0);
			}

			private void Empty_list()
			{
				_source = new List<int>();
				_defendants = new List<Defendant>();
			}

			private void List_where_not_all_target_list_ids_are_in_the_source_list()
			{
				_source = new List<int>
				          {
					          12,
					          13,
					          14
				          };
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 12,
						              DisplayOrderNumber = 2
					              },
					              new Defendant
					              {
						              Id = 13,
						              DisplayOrderNumber = 1
					              },
					              new Defendant
					              {
						              Id = 14,
						              DisplayOrderNumber = 4
					              },
					              new Defendant
					              {
						              Id = 16,
						              DisplayOrderNumber = 3
					              }
				              };
			}

			private void List_with_multiple_elements()
			{
				_source = new List<int>
				          {
					          12,
					          13,
					          14,
					          15,
					          16
				          };
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 12,
						              DisplayOrderNumber = 2
					              },
					              new Defendant
					              {
						              Id = 13,
						              DisplayOrderNumber = 1
					              },
					              new Defendant
					              {
						              Id = 14,
						              DisplayOrderNumber = 4
					              },
					              new Defendant
					              {
						              Id = 15,
						              DisplayOrderNumber = 5
					              },
					              new Defendant
					              {
						              Id = 16,
						              DisplayOrderNumber = 3
					              }
				              };
			}

			private void List_with_multiple_elements_with_non_matching_id()
			{
				_source = new List<int>
				          {
					          12,
					          13,
					          14,
					          15,
					          16
				          };
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 12,
						              DisplayOrderNumber = 2
					              },
					              new Defendant
					              {
						              Id = 13,
						              DisplayOrderNumber = 1
					              },
					              new Defendant
					              {
						              Id = 14,
						              DisplayOrderNumber = 4
					              },
					              new Defendant
					              {
						              Id = 16,
						              DisplayOrderNumber = 3
					              }
				              };
			}

			private void List_with_one_element()
			{
				_source = new List<int>
				          {
					          12
				          };
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 12,
						              DisplayOrderNumber = 2
					              }
				              };
			}

			private void Set_the_display_order_number()
			{
				var displayOrderNumber = 1;
				foreach (var defendant in _defendants)
				{
					defendant.DisplayOrderNumber.ShouldBeEqualTo(displayOrderNumber++);
				}
			}
		}
	}
}