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
    public class When_asked_to_search_bankruptcies_with_Tract_AssessedName_info : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_multi_word_assessed_name__should_find_the_case()
        {
            const string assessedName = "June Jones";
            PerformTest(assessedName, assessedName);
        }

        [Test][Retry(2)]
        public void Given_a_multi_word_assessed_name_with_percent_symbol__should_find_the_case()
        {
            const string assessedName = "100% Vegan";
            const string query = "Vegan 100%";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
        {
            const string assessedName = "John Doe";
            const string query = "\"John Doe\"";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_a_single_word_assessed_name__should_find_the_case()
        {
            const string assessedName = "Gschwend";
            PerformTest(assessedName, assessedName);
        }

        [Test][Retry(2)]
        public void Given_a_single_word_assessed_name_with_single_quotes__should_find_the_case()
        {
            const string assessedName = "she'd've";
            PerformTest(assessedName, assessedName);
        }

        [Test][Retry(2)]
        public void Given_an_out_of_order_multi_word_assessed_name__should_find_the_case()
        {
            const string assessedName = "June B Jones";
            const string query = "B Jones June";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_and_search_term_with_1_less_letter__should_find_the_case()
        {
            const string assessedName = "Aztech Rentals";
            const string query = "Rental* Aztec*";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_and_search_term_with_comma__should_find_the_case()
        {
            const string assessedName = "Bobby Smith Jr.";
            const string query = "Smith, Bobby";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
        {
            const string assessedName = "Bob & Son";
            PerformTest(assessedName, assessedName);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_with_comma__should_find_the_case()
        {
            const string assessedName = "Johny Smith, Jr.";
            const string query = "Smith Johny";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_with_dotted_acronym_and_undotted_search_term__should_find_the_case()
        {
            const string assessedName = "C.D.E. Research";
            const string query = "cde";
            PerformTest(assessedName, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_assessed_name_with_undotted_acronym_and_dotted_search_term__should_find_the_case()
        {
            const string assessedName = "ABC Research";
            const string query = "a.b.c.";
            PerformTest(assessedName, query);
        }

        private static void PerformTest(string assessedName, string query)
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Tract_Angular.Common.SetRequiredFields(model, bankruptcyCase);
            model.AssessedName = assessedName;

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