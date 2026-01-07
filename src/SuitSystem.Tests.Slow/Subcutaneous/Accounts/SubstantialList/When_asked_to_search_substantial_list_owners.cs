using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.SubstantialList
{
    [TestFixture]
    public class When_asked_to_search_substantial_list_owners : SubcutaneousIntegrationTestBase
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
        public void Given_a_jurisdiction_having_accounts_is_selected__should_return_matching_accounts()
        {
            var jurisdiction = GetJurisdiction(_bowieData);
            Start
                .OnHomePage().Menu().Accounts().SubstantialList()
                .ByOwner()
                .SelectJurisdiction(jurisdiction.ContractSortName)
                .Search()
                .State(
                    x =>
                    {
                        x.List.Count.ShouldBeGreaterThan(0);
                    }
                )
                ;
        }
    }
}