using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.SearchControllerTests
{
    [TestFixture]
    public class When_asked_to_SearchCitations_and_corresponding_cases_are_in_SqlServer : SubcutaneousIntegrationTestBase
    {
        protected override void Before_First_Test()
        {
            TestObjects.GetOrCreateJurisdiction("L001");
 
            AdvancedSearchData.Populate(true);
            base.Before_First_Test();
        }

        private static void SelectAnderson(SuitCaseSearchModel model)
        {
            var first = model.Jurisdictions.Values.First(); // Anderson
            model.Jurisdictions.SelectedValues.Add(first);
        }

        [Test][Retry(2)]
        public void Given_suits_interventions_citation_date_range_and_all_outcomes__Should_return_expected_number_of_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.SuitTypes.ForEach(x=>x.Selected = x.Key == SuitType.Intervention.Key || x.Key == SuitType.Suit.Key);
            model.CitationDateRangeFrom = new DateTime(2014, 6, 1);
            model.CitationDateRangeTo = new DateTime(2014, 7, 1);
            model.OutcomeTypes.SelectedValues.AddRange(model.OutcomeTypes.Values);
            var result = SubcutaneousSearchControllerWrapper.SearchCitations(model);
            result.TotalCount.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_suits_county_anderson_and_all_outcomes__Should_return_expected_number_of_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.SuitTypes.ForEach(x => x.Selected = x.Key == SuitType.Suit.Key);
            SelectAnderson(model);
            model.OutcomeTypes.SelectedValues.AddRange(model.OutcomeTypes.Values);
            var result = SubcutaneousSearchControllerWrapper.SearchCitations(model);
            result.TotalCount.ShouldBeEqualTo(1);
        }
    }
}