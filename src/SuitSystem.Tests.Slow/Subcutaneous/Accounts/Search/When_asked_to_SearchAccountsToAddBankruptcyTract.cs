using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Common = SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular.Common;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.Search
{
    [TestFixture]
    public class When_asked_to_SearchAccountsToAddBankruptcyTract : SubcutaneousIntegrationTestBase
    {
        private static Jurisdiction GetJurisdiction(IEnumerable<PropertyAccount> accounts)
        {
            var jurisdictionKey = accounts.First().JurisdictionKey;
            var mediator = IoCUtility.GetInstance<IMediator>();
            var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
            return jurisdiction;
        }

        private static PropertyAccountSearchResultReactModel GetRandomFrom(IList<PropertyAccountSearchResultReactModel> options)
        {
            return options[new Random().Next(options.Count)];
        }

        private IList<PropertyAccount> _bowieData;
        private string _bankruptcyCaseId;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bowieData = EnterprisePropertyAccountData.Populate(); // bowie

            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            model.CaseNumber = new Random().Next(1000000,9999999).ToString();

            _bankruptcyCaseId = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
        }

        [Test][Retry(2)]
        public void Given_a_JurisdictionKey_but_no_BankruptcyCaseId__should_return_an_error_alert()
        {
            var jurisdiction = GetJurisdiction(_bowieData);

            var request = new SearchAccountsToAddBankruptcyTractReact.Request
            {
                JurisdictionKey = jurisdiction.Key,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1
            };
            SubcutaneousAccountsReactControllerWrapper.SearchAccountsToAddBankruptcyTract(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_a_JurisdictionKey_and_BankruptcyCaseId_for_Case_without_tracts__should_return_matching_accounts()
        {
            var jurisdiction = GetJurisdiction(_bowieData);

            var request = new SearchAccountsToAddBankruptcyTractReact.Request
            {
                JurisdictionKey = jurisdiction.Key,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1,
                BankruptcyCaseId = _bankruptcyCaseId
            };
            var result = SubcutaneousAccountsReactControllerWrapper.SearchAccountsToAddBankruptcyTract(request);
            result.Items.ShouldNotBeNull();
            var accountsJurisdictions = result.Items.Select(x => x.Jurisdiction.Key).Distinct().ToList();
            accountsJurisdictions.ForEach(x => x.ShouldBeEqualTo(jurisdiction.Key));

            result.AsyncNotifications.ShouldNotBeNull();
            Debug.Assert(result.Pagination != null, "result.Pagination != null");
            result.Pagination.CurrentPage.ShouldBeEqualTo(1); // 1 based
            result.Pagination.TotalPages.ShouldBeEqualTo(2);
            result.Pagination.ItemsPerPage.ShouldBeEqualTo(100);
            result.Pagination.TotalItems.ShouldBeEqualTo(117);
        }

        [Test][Retry(2)]
        public void Given_a_JurisdictionKey_and_BankruptcyCaseId_for_Case_with_tract_having_matching_account__should_return_matching_accounts_EXCEPT_the_accounts_on_the_Bankruptcy()
        {
            var jurisdiction = GetJurisdiction(_bowieData);
            var request = new SearchAccountsToAddBankruptcyTractReact.Request
            {
                JurisdictionKey = jurisdiction.Key,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1,
                BankruptcyCaseId = _bankruptcyCaseId
            };

            PropertyAccountSearchResultReactModel account;
            { // create a tract on the bankruptcy from an account that would show up in the search results
                var result = SubcutaneousAccountsReactControllerWrapper.SearchAccountsToAddBankruptcyTract(request);
                result.Items.ShouldNotBeNull();
                account = GetRandomFrom(result.Items);
                var model = new CreateBankruptcyTractReact.Request();
                Bankruptcy.Tract_React.Common.SetRequiredFields(model, _bankruptcyCaseId);
                model.EnterprisePropertyAccountId = account.EnterprisePropertyAccountId;
                SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            }

            { // search accounts, results should NOT include accounts that are already on the bankruptcy
                var result = SubcutaneousAccountsReactControllerWrapper.SearchAccountsToAddBankruptcyTract(request);
                result.Items.ShouldNotBeNull();
                var accountsJurisdictions = result.Items.Select(x => x.Jurisdiction.Key).Distinct().ToList();
                accountsJurisdictions.ForEach(x => x.ShouldBeEqualTo(jurisdiction.Key));

                result.AsyncNotifications.ShouldNotBeNull();
                Debug.Assert(result.Pagination != null, "result.Pagination != null");
                result.Pagination.CurrentPage.ShouldBeEqualTo(1); // 1 based
                result.Pagination.TotalPages.ShouldBeEqualTo(2);
                result.Pagination.ItemsPerPage.ShouldBeEqualTo(100);
                // result.Pagination.TotalItems.ShouldBeEqualTo(116); // <--- 1 less than all the items
                result.Items.Any(x=>x.EnterprisePropertyAccountId == account.EnterprisePropertyAccountId).ShouldBeFalse();
            }
        }
    }
}