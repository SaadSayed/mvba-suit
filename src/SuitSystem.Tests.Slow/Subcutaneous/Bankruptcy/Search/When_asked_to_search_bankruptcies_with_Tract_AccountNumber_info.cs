using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Search
{
    [TestFixture]
    public class When_asked_to_search_bankruptcies_with_Tract_AccountNumber_info : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_known_account_number__should_find_the_case()
        {
            const string accountNumber = "ABC123";
            PerformTest(accountNumber, accountNumber);
        }

        [Test][Retry(2)]
        public void Given_a_query_with_an_account_number_and_a_wildcard___should_find_the_case()
        {
            const string accountNumber = "CDE345";
            const string query = "CDE3*";
            PerformTest(accountNumber, query);
        }

        [Test][Retry(2)]
        public void Given_a_query_with_a_partial_account_number___should_find_the_case()
        {
            const string accountNumber = "DEF456";
            const string query = "456";
            PerformTest(accountNumber, query);
        }

        private static void PerformTest(string accountNumber, string query)
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Tract_Angular.Common.SetRequiredFields(model, bankruptcyCase);
            model.AccountNumber = accountNumber;

            SubcutaneousBankruptcyTractControllerWrapper.Save(model); // implicit

            var searchModel = new SearchBankruptciesReact.Request
            {
                Query = query,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1
            };
            var searchResult = SubcutaneousBankruptcySearchReactControllerWrapper.Search(searchModel);
            Debug.Assert(!(searchResult.Pagination is null), "searchResult.Pagination != null");
            searchResult.Pagination.TotalItems.ShouldBeEqualTo(1);
            searchResult.Pagination.ItemsPerPage.ShouldBeEqualTo(100);
            searchResult.Items.ShouldNotBeNull();
            var first = searchResult.Items.First();
            first.CaseNumber.ShouldBeEqualTo(bankruptcyCase.CaseNumber);
        }
    }
}
