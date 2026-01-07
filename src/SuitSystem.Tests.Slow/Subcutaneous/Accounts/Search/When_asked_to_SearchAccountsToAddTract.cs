using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.Search
{
    [TestFixture]
    public class When_asked_to_SearchAccountsToAddTract : SubcutaneousIntegrationTestBase
    {
        private static Jurisdiction GetJurisdiction(IEnumerable<PropertyAccount> accounts)
        {
            var jurisdictionKey = accounts.First().JurisdictionKey;
            var mediator = IoCUtility.GetInstance<IMediator>();
            var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
            return jurisdiction;
        }

        private IList<PropertyAccount> _bowieData;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bowieData = EnterprisePropertyAccountData.Populate(); // bowie
        }

        [Test][Retry(2)]
        public void Given_a_JurisdictionKey__should_return_matching_accounts()
        {
            var jurisdiction = GetJurisdiction(_bowieData);

            var request = new SearchAccountsToAddTractReact.Request
            {
                JurisdictionKey = jurisdiction.Key,
                PageSize = GetMenuModel.PageSize,
                PageNumber = 1
            };
            var result = SubcutaneousAccountsReactControllerWrapper.SearchAccountsToAddTract(request);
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
    }
}