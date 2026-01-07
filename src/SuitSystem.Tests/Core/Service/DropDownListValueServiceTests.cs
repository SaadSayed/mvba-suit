using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class DropDownListValueServiceTests
	{
		[TestFixture]
		public class When_asked_to_ExcludeWorkOrdersMissingLetterDate
		{
			[Test][Retry(2)]
			public void Given_input_WorkOrder_does_not_have_a_letter_date__should_exclude_it()
			{
				var input = new List<RavenWorkOrder>
				{
					new RavenWorkOrder
					{
						LetterDate = null
					}
				};
				var result = DropDownListValueService.ExcludeWorkOrdersMissingLetterDate(input).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_input_WorkOrder_has_a_letter_date__should_include_it()
			{
				var input = new List<RavenWorkOrder>
				{
					new RavenWorkOrder
					{
						LetterDate = new DateTime(2017, 6, 20)
					}
				};
				var result = DropDownListValueService.ExcludeWorkOrdersMissingLetterDate(input).ToList();
				result.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_get_counties_for_active_jurisdictions : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_2_active_Jurisdictions_in_1_County_and_1_inactive_Jurisdiction_in_another_County__Should_not_return_counties_that_are_only_linked_to_inactive_Jurisdictions()
			{
				var countyA = new County
				{
					Name = "A",
					Key = "A"
				};
				var countyB = new County
				{
					Name = "B",
					Key = "B"
				};
				var jurisdiction1 = new Jurisdiction { JurisdictionCode = "L001", IsTaxCollectionJurisdiction = true };
				jurisdiction1.FilingCounties.Add(countyA);

				var jurisdiction2 = new Jurisdiction
				{
					Inactive = true,
					JurisdictionCode = "002"
				};
				jurisdiction2.FilingCounties.Add(countyA);
				jurisdiction2.FilingCounties.Add(countyB);

				var jurisdiction4 = new Jurisdiction { JurisdictionCode = "L003", IsTaxCollectionJurisdiction = true };
				jurisdiction4.FilingCounties.Add(countyA);
				var jurisdictions = new List<Jurisdiction>
				{
					jurisdiction1,
					jurisdiction2,
					jurisdiction4
				};
				var repositoryFake = IoCUtility.GetInstance<IRepository>();
				foreach (var jurisdiction in jurisdictions)
				{
					repositoryFake.Save(jurisdiction);
				}

				var dropDownListValueServiceForUiMaps = IoCUtility.GetInstance<IDropDownListValueService>();
				var result = dropDownListValueServiceForUiMaps.GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName().ToList();
				var expected = new[] { countyA };
				result.Count.ShouldBeEqualTo(expected.Length);
				result.ShouldContainAll(expected);
			}

			[Test][Retry(2)]
			public void Given_2_Jurisdictions_with_the_same_name_and_county__Should_not_return_duplicates()
			{
				var countyA = new County
				{
					Name = "A",
					Key = "A"
				};
				var countyB = new County
				{
					Name = "B",
					Key = "B"
				};
				var jurisdiction1 = new Jurisdiction{JurisdictionCode = "L001", IsTaxCollectionJurisdiction = true };
				jurisdiction1.FilingCounties.Add(countyA);

				var jurisdiction2 = new Jurisdiction{ JurisdictionCode = "L002", IsTaxCollectionJurisdiction = true };
				jurisdiction2.FilingCounties.Add(countyA);
				jurisdiction2.FilingCounties.Add(countyB);

				var jurisdiction3 = new Jurisdiction{ JurisdictionCode = "L003", IsTaxCollectionJurisdiction = true };
				jurisdiction3.FilingCounties.Add(countyB);
				var jurisdictions = new List<Jurisdiction>
				{
					jurisdiction1,
					jurisdiction2,
					jurisdiction3
				};
				var repositoryFake = IoCUtility.GetInstance<IRepository>();
				foreach (var jurisdiction in jurisdictions)
				{
					repositoryFake.Save(jurisdiction);
				}

				var dropDownListValueServiceForUiMaps = IoCUtility.GetInstance<IDropDownListValueService>();
				var result = dropDownListValueServiceForUiMaps.GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName().ToList();
				var expected = new[] { countyA, countyB };
				result.Count.ShouldBeEqualTo(expected.Length);
				result.ShouldContainAll(expected);
			}

			[Test][Retry(2)]
			public void Given_two_active_jurisdictions_in_different_counties__Should_return_2_counties_sorted_by_name_ascending()
			{
				var countyA = new County
				{
					Name = "A",
					Key = "A"
				};
				var countyB = new County
				{
					Name = "B",
					Key = "B"
				};
				var jurisdiction1 = new Jurisdiction { JurisdictionCode = "L001", IsTaxCollectionJurisdiction = true };
				jurisdiction1.FilingCounties.Add(countyA);

				var jurisdiction3 = new Jurisdiction { JurisdictionCode = "L002", IsTaxCollectionJurisdiction = true };
				jurisdiction3.FilingCounties.Add(countyB);
				var jurisdictions = new List<Jurisdiction>
				{
					jurisdiction1,
					jurisdiction3
				};
				var repositoryFake = IoCUtility.GetInstance<IRepository>();
				foreach (var jurisdiction in jurisdictions)
				{
					repositoryFake.Save(jurisdiction);
				}

				var dropDownListValueServiceForUiMaps = IoCUtility.GetInstance<IDropDownListValueService>();
				var result = dropDownListValueServiceForUiMaps.GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName().ToList();
				var expected = new[] { countyA, countyB };
				result.Count.ShouldBeEqualTo(expected.Length);
				result.ShouldContainAllInOrder(expected);
			}
		}
	}
}