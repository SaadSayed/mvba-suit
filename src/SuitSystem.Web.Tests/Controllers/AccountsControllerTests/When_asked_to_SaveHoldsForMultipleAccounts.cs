using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.Tests.Controllers.AccountsControllerTests
{
    [TestFixture]
    public class When_asked_to_SaveHoldsForMultipleAccounts : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;
        private Jurisdiction _jurisdiction;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            _jurisdiction =TestObjects.AnyJurisdiction;
        }

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            TestObjects.GetOrCreateHold("Other");

            _account = new EnterprisePropertyAccount
            {
                AccountNumber = "69987589405",
                JurisdictionKey = _jurisdiction.JurisdictionCode,
                MvbaOwner = new Owner
                {
                    Name = "sshetty",
                    Address = new Address
                    {
                        Street = "700 Jeffrey Way",
                        City = "Round Rock",
                        State = State.Texas.StateCode,
                        ZipCode = "78665"
                    }
                }
            };

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(_account);
        }

        [Test][Retry(2)]
        public void Given_an_account_in_ravendb_add_selected_hold_to_account()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();

            var result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);
            result.ShouldNotBeNull();

            var accounts = new List<string>
            {
                _account.EnterprisePropertyAccountId
            };
            var alert = SubcutaneousAccountsControllerWrapper.SaveHoldsForMultipleAccounts(new AddHoldToMultipleAccountsAngular.Request("Other", new DateTime(2021, 3, 21).ToString(), accounts, false));
            alert.IsSuccess().ShouldBeTrue();
            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_an_account_in_ravendb_add_selected_hold_to_all_accounts()
        {
            var holdDate = new DateTime(2021, 3, 21);
            var account = new EnterprisePropertyAccount
            {
                AccountNumber = "69984599315",
                JurisdictionKey = _jurisdiction.JurisdictionCode,
                MvbaOwner = new Owner
                {
                    Name = "sshetty",
                    Address = new Address
                    {
                        Street = "700 Jeffrey Way",
                        City = "Round Rock",
                        State = State.Texas.StateCode,
                        ZipCode = "78665"
                    }
                },
                Holds = new List<PropertyAccountHold>
                {
                    new PropertyAccountHold
                    {
                        AlteringUser = "sshetty",
                        Date = holdDate,
                        HoldKey = "Exempt",
                        Source = null
                    }
                }
            };

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(account);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentUser = mediator.CurrentUser();

            var result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result.ShouldNotBeNull();
            result?.Holds.Count.ShouldBeEqualTo(0);


            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result.ShouldNotBeNull();
            result?.Holds.Count.ShouldBeEqualTo(1);

            var accounts = new List<string>
            {
                _account.EnterprisePropertyAccountId
            };
            var alert = SubcutaneousAccountsControllerWrapper.SaveHoldsForMultipleAccounts(new AddHoldToMultipleAccountsAngular.Request("Other", holdDate.ToString(), accounts, true));
            alert.IsSuccess().ShouldBeTrue();

            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(1);
            var history = result?.History.First(x => x.Description == "Added Other hold.");
            history.ShouldNotBeNull();
            if (!(history is null))
            {
                history.EventDate.ShouldBeEqualTo(holdDate);
                history.User.ShouldBeEqualTo(currentUser.LoginName);
            }

            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(2);
            history = result?.History.First(x => x.Description == "Added Other hold.");
            history.ShouldNotBeNull();
            if (!(history is null))
            {
                history.EventDate.ShouldBeEqualTo(holdDate);
                history.User.ShouldBeEqualTo(currentUser.LoginName);
            }
        }
    }
}