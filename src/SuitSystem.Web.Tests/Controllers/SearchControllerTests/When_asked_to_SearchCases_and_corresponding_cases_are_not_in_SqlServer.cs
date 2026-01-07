using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.SearchControllerTests
{
    [TestFixture]
    public class When_asked_to_SearchCases_and_corresponding_cases_are_not_in_SqlServer : SubcutaneousIntegrationTestBase
    {
        protected override void Before_First_Test()
        {
            TestObjects.GetOrCreateJurisdiction("L001");
 
            AdvancedSearchData.Populate();
            base.Before_First_Test();
        }

        private static void SelectAnderson(SuitCaseSearchModel model)
        {
            var first = model.Jurisdictions.Values.First(); // Anderson
            model.Jurisdictions.SelectedValues.Add(first);
        }

        [Test][Retry(2)]
        public void Given_Anderson_suit_and_intervention__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            SelectAnderson(model);
            model.SuitTypes.ForEach(x => x.Selected = x.Key == SuitType.Intervention.Key || x.Key == SuitType.Suit.Key);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_Anderson_pending_cases__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            SelectAnderson(model);
            model.CaseStatus.SelectedValues.Add(model.CaseStatus.Values.First(x => x.Key == SuitCaseStatusType.Pending.Key));
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_Anderson_court_cost_judgment_cases__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            SelectAnderson(model);
            model.CaseStatus.SelectedValues.Add(model.CaseStatus.Values.First(x => x.Key == SuitCaseStatusType.Judgment.Key));
            model.JudgmentTypes.ForEach(x => x.Selected = x.Key == JudgmentType.CourtCostsJudgment.Key);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_filing_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.FilingDateRangeFrom = new DateTime(2015, 6, 1);
            model.FilingDateRangeTo = new DateTime(2015, 12, 1);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_single_day_filing_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.FilingDateRangeFrom = new DateTime(2014, 5, 29);
            model.FilingDateRangeTo = new DateTime(2014, 5, 29);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_single_day_judgment_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.SuitTypes.ForEach(x => x.Selected = x.Key == SuitType.Intervention.Key);
            model.JudgmentDateRangeFrom = new DateTime(2015, 8, 2);
            model.JudgmentDateRangeTo = new DateTime(2015, 8, 2);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_judgment_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.JudgmentDateRangeFrom = new DateTime(2015, 9, 1);
            model.JudgmentDateRangeTo = new DateTime(2015, 12, 1);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }


        [Test][Retry(2)]
        public void Given_single_day_create_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.CreateDateRangeFrom = new DateTime(2012, 4, 2);
            model.CreateDateRangeTo = new DateTime(2012, 4, 2);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.List.Count.ShouldBeEqualTo(0);
        }
        
        [Test][Retry(2)]
        public void Given_create_date_range__should_return_no_cases()
        {
            var model = SubcutaneousSearchControllerWrapper.AdvancedHome();
            model.CreateDateRangeFrom = new DateTime(2012, 1, 1);
            model.CreateDateRangeTo = new DateTime(2012, 12, 1);
            var result = SubcutaneousSearchControllerWrapper.SearchCases(model);
            result.TotalCount.ShouldBeEqualTo(0);
        }
    }
}