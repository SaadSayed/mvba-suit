using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Search
{
    [TestFixture]
    public class When_asked_to_advanced_search_bankruptcies_using_status : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_case_status__should_find_the_case()
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Tract_Angular.Common.SetRequiredFields(model, bankruptcyCase);
            SubcutaneousBankruptcyTractControllerWrapper.Save(model); // implicit

            var searchModel = new AdvancedSearchBankruptciesReact.Request();
            Common.SetSearchFields(searchModel, bankruptcyCase);
            var searchResult = SubcutaneousBankruptcySearchReactControllerWrapper.AdvancedSearch(searchModel);
            Debug.Assert(!(searchResult.Pagination is null), "searchResult.Pagination != null");
            searchResult.Pagination.TotalItems.ShouldBeEqualTo(1);
            searchResult.Pagination.ItemsPerPage.ShouldBeEqualTo(100);
            searchResult.Pagination.CurrentPage.ShouldBeEqualTo(1);
            searchResult.Pagination.TotalPages.ShouldBeEqualTo(1);
            searchResult.Items.ShouldNotBeNull();
            var first = searchResult.Items.First();
            first.CaseNumber.ShouldBeEqualTo(bankruptcyCase.CaseNumber);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_AsyncNotifications()
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Tract_Angular.Common.SetRequiredFields(model, bankruptcyCase);
            SubcutaneousBankruptcyTractControllerWrapper.Save(model); // implicit

            var searchModel = new AdvancedSearchBankruptciesReact.Request();
            Common.SetSearchFields(searchModel, bankruptcyCase);
            var searchResult = SubcutaneousBankruptcySearchReactControllerWrapper.AdvancedSearch(searchModel);
            searchResult.AsyncNotifications.ShouldNotBeNull();
        }
    }
}