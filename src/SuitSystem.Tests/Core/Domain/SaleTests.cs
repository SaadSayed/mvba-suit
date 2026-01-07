using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class SaleTests
	{
		[TestFixture]
		public class When_asked_to_delete_a_Case_from_the_Sale
		{
			[Test][Retry(2)]
			public void Given_the_Case_has_Tracts_in_the_Sale__should_return_false_and_should_not_remove_the_Case_from_the_Sale()
			{
				var sale = new Sale();
				var @case = new Case
				            {
					            Id = 6
				            };

				sale.Cases.Add(new SaleCase
				               {
					               Case = @case
				               });
				sale.Cases.Any().ShouldBeTrue();

				var tract = new Tract
				            {
					            Id = 7
				            };
				@case.Tracts.Add(tract);
				@case.Tracts.Any().ShouldBeTrue();

				sale.Tracts.Add(new SaleTract
				                {
					                Tract = tract
				                });
				sale.Tracts.Any().ShouldBeTrue();

				var result = sale.RemoveCase(@case);
				result.ShouldBeFalse();

				sale.Cases.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_no_Tracts_in_the_Sale__should_return_true_and_should_remove_the_Case_from_the_Sale()
			{
				var sale = new Sale();
				var @case = new Case
				            {
					            Id = 6
				            };

				sale.Cases.Add(new SaleCase
				               {
					               Case = @case
				               });
				sale.Cases.Any().ShouldBeTrue();

				var result = sale.RemoveCase(@case);
				result.ShouldBeTrue();

				sale.Cases.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_Case_is_not_part_of_the_Sale__should_return_true()
			{
				var sale = new Sale();
				var @case = new Case
				            {
					            Id = 6
				            };

				var result = sale.RemoveCase(@case);
				result.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_SearchName
		{
			[Test][Retry(2)]
			public void Given_Anderson_05_March_2013__should_return__Anderson_03_SLASH_05_SLASH_2013()
			{
				var sale = new Sale
				           {
					           SaleDate = new DateTime(2013, 3, 5),
					           County = new County
					                    {
						                    Name = "Anderson"
										},
							   SaleType = SaleType.CatalogOnly
				           };
				var searchName = sale.SearchName;
				// otherwise sales for a tract don't sort by date
				// bugz: 29906
                searchName.ShouldBeEqualTo("Anderson 03/05/2013");
			}
		}
	}
}