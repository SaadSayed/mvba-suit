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
    public class When_asked_to_RemoveOneOrAllHoldsFromMultipleAccounts : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;
        private Jurisdiction _jurisdiction;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();

            _jurisdiction =TestObjects.AnyJurisdiction;
            TestObjects.GetOrCreateHold("Other");
            TestObjects.GetOrCreateHold("Exempt");
        }

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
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
                },
                Holds = new List<PropertyAccountHold>
                {
                    new PropertyAccountHold
                    {
                        AlteringUser = "sshetty",
                        Date = new DateTime(2021, 3, 21),
                        HoldKey = "Other",
                        Source = null
                    }
                }
            };

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(_account);
        }

        [Test][Retry(2)]
        public void Given_an_account_in_ravendb__Should_remove_selected_hold_from_account()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(1);

            result.ShouldNotBeNull();

            var request = new RemoveMultipleHoldsFromMultipleAccountsAngular.Request
            {
                HoldType = "Other",
                EnterprisePropertyAccountIds = new List<string>
                {
                    _account.EnterprisePropertyAccountId
                }
            };
            var alert = SubcutaneousAccountsControllerWrapper.RemoveOneOrAllHoldsFromMultipleAccounts(request);
            alert.IsSuccess().ShouldBeTrue();
            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_an_account_in_ravendb__Should_remove_selected_hold_from_all_accounts()
        {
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
                        Date = new DateTime(2021, 3, 21),
                        HoldKey = "Other",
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
            result?.Holds.Count.ShouldBeEqualTo(1);


            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result.ShouldNotBeNull();
            result?.Holds.Count.ShouldBeEqualTo(1);

            var request = new RemoveMultipleHoldsFromMultipleAccountsAngular.Request
            {
                HoldType = "Other",
                EnterprisePropertyAccountIds = new List<string>
                {
                    _account.EnterprisePropertyAccountId
                },
                ApplyToAllAccountsForThisOwner = true
            };
            var alert = SubcutaneousAccountsControllerWrapper.RemoveOneOrAllHoldsFromMultipleAccounts(request);
            alert.IsSuccess().ShouldBeTrue();

            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);

            var history = result?.History.First(x => x.Description == "Removed Other hold.");
            history.ShouldNotBeNull();
            if (!(history is null))
            {
                history.EventDate.ShouldBeEqualTo(history.CreateDate);
                history.User.ShouldBeEqualTo(currentUser.LoginName);
            }

            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);

            history = result?.History.First(x => x.Description == "Removed Other hold.");
            history.ShouldNotBeNull();
            if (!(history is null))
            {
                history.EventDate.ShouldBeEqualTo(history.CreateDate);
                history.User.ShouldBeEqualTo(currentUser.LoginName);
            }
        }

        [Test][Retry(2)]
        public void Given_an_account_in_ravendb__Should_remove_all_holds_from_all_accounts()
        {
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
                        Date = new DateTime(2021, 3, 1),
                        HoldKey = "Other",
                        Source = null
                    },
                    new PropertyAccountHold
                    {
                        AlteringUser = "sshetty",
                        Date = new DateTime(2021, 3, 21),
                        HoldKey = "Exempt",
                        Source = null
                    }
                }
            };

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(account);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result.ShouldNotBeNull();
            result?.Holds.Count.ShouldBeEqualTo(1);


            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result.ShouldNotBeNull();
            result?.Holds.Count.ShouldBeEqualTo(2);

            var request = new RemoveMultipleHoldsFromMultipleAccountsAngular.Request
            {
                HoldType = GetPropertySearchRequestAngularModel.AllHoldKey,
                EnterprisePropertyAccountIds = new List<string>
                {
                    _account.EnterprisePropertyAccountId
                },
                ApplyToAllAccountsForThisOwner = true
            };
            var alert = SubcutaneousAccountsControllerWrapper.RemoveOneOrAllHoldsFromMultipleAccounts(request);
            alert.IsSuccess().ShouldBeTrue();

            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);
            result = mediator.TryGetEnterprisePropertyAccount(account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(0);
        }
    }
}