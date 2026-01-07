using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Search
{
    [TestFixture]
    public class When_asked_to_search_bankruptcies_using_Debtor_FKA_info : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_multi_word_participant_name__should_find_the_case()
        {
            const string name = "June Jones";
            PerformTest(name, name);
        }

        [Test][Retry(2)]
        public void Given_a_multi_word_participant_name_with_percent_symbol__should_find_the_case()
        {
            const string name = "100% Vegetarian";
            const string query = "Vegetarian 100%";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
        {
            const string name = "John Doe";
            const string query = "\"John Doe\"";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_a_single_word_participant_name__should_find_the_case()
        {
            const string name = "Gschwend";
            PerformTest(name, name);
        }

        [Test][Retry(2)]
        public void Given_a_single_word_participant_name_with_single_quotes__should_find_the_case()
        {
            const string name = "she'd've";
            PerformTest(name, name);
        }

        [Test][Retry(2)]
        public void Given_an_out_of_order_multi_word_participant_name__should_find_the_case()
        {
            const string name = "June B Jones";
            const string query = "B Jones June";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_and_search_term_with_1_less_letter__should_find_the_case()
        {
            const string name = "Aztech Rentals";
            const string query = "Rental* Aztec*";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_and_search_term_with_comma__should_find_the_case()
        {
            const string name = "Bobby Smith Jr.";
            const string query = "Smith, Bobby";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
        {
            const string name = "Bob & Son";
            PerformTest(name, name);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_with_comma__should_find_the_case()
        {
            const string name = "Johny Smith, Jr.";
            const string query = "Smith Johny";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_with_dotted_acronym_and_search_term__should_find_the_case()
        {
            const string name = "C.D.E. Research";
            const string query = "c.d.e.";
            PerformTest(name, query);
        }

        [Test][Retry(2)]
        public void Given_multi_word_participant_name_with_uppercase_acronym_and_lowercase_search_term__should_find_the_case()
        {
            const string name = "ABC Research";
            const string query = "abc";
            PerformTest(name, query);
        }

        private static void PerformTest(string fka, string query)
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Participants.Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Description;
            model.FKAs = new List<string>(new []{fka});
            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model); // implicit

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

            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(model.BankruptcyCaseId);
            first.CaseNumber.ShouldBeEqualTo(bankruptcyCase.CaseNumber);
        }
    }
}