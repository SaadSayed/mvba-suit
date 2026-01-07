using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_SearchSuitsForBankruptcyCase : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_suit_with_matching_defendant_name_exists__should_find_it()
        {
            var suit = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateCase();
            var defendant = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateDefendant(suit);

            var bankruptcy = Common.CreateBankruptcyCase();
            var model = new SearchSuitsForBankruptcyCaseReact.Request
            {
                Id = bankruptcy.Id.ToString(),
                DebtorSearchTerms = defendant.Name
            };

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.SearchSuitsForBankruptcyCase(model);
            result.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_suit_with_matching_tract_property_account_EnterprisePropertyAccountNumber_exists__should_find_it()
        {
            var suit = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateCase();
            var tract = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateTract(suit);
            var tractPropertyAccount = Web.Tests.Controllers.TractPropertyAccountControllerTests.Common.CreateTractPropertyAccount(tract, Guid.NewGuid().ToString());
            tractPropertyAccount.EnterprisePropertyAccountId = "Washington";

            var bankruptcy = Common.CreateBankruptcyCase();
            var bankruptcyTract = Tract_React.Common.CreateBankruptcyTract(bankruptcy, Guid.NewGuid().ToString());
            var bankruptcyPropertyAccount = PropertyAccounts_React.Common.CreateBankruptcyPropertyAccount(bankruptcyTract, bankruptcyTract.AccountNumber);
            bankruptcyPropertyAccount.EnterprisePropertyAccountId = tractPropertyAccount.EnterprisePropertyAccountId;

            var model = new SearchSuitsForBankruptcyCaseReact.Request
            {
                Id = bankruptcy.Id.ToString()
            };

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.SearchSuitsForBankruptcyCase(model);
            result.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_suit_with_matching_tract_account_number_exists__should_find_it()
        {
            var suit = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateCase();
            var tract = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateTract(suit);
            Web.Tests.Controllers.TractPropertyAccountControllerTests.Common.CreateTractPropertyAccount(tract, tract.AccountNumber);

            var bankruptcy = Common.CreateBankruptcyCase();
            var bankruptcyTract = Tract_React.Common.CreateBankruptcyTract(bankruptcy, tract.AccountNumber);
            PropertyAccounts_React.Common.CreateBankruptcyPropertyAccount(bankruptcyTract, bankruptcyTract.AccountNumber);

            var model = new SearchSuitsForBankruptcyCaseReact.Request
            {
                Id = bankruptcy.Id.ToString()
            };

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.SearchSuitsForBankruptcyCase(model);
            result.Count.ShouldBeEqualTo(1);
        }
    }
}