using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Controllers.SearchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.AdvancedCaseSearch
{
    [TestFixture]
    public class When_asked_to_search : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            AdvancedSearchData.Populate(true);
        }

        [Test][Retry(2)]
        public void Given_a_filing_date_range__should_return_expected_results()
        {
            Start
                .OnHomePage().Menu().Case().AdvancedSearch()
                .CheckIntervention()
                .SetFilingDateFrom(new DateTime(2014, 5, 29))
                .SetFilingDateTo(new DateTime(2014, 5, 29))
                .Search()
                .Do(x=>x.ReturnResultsMessage.ShouldContain("Search returned 1 results"))
                .Do(x=>x.List.All(y=>y.DateFiled == "5/29/2014").ShouldBeTrue())
                ;
        }
    }
}
