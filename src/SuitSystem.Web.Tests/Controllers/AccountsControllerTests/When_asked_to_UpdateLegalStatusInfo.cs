using System;
using System.Collections.Generic;
using System.Diagnostics;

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
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.Tests.Controllers.AccountsControllerTests
{
    [TestFixture]
    public class When_asked_to_UpdateLegalStatusInfo : SubcutaneousIntegrationTestBase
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
        public void Given_an_account_in_ravendb_and_new_situs_address_state_is_null__Should_save_the_changes()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);
            result?.Holds.Count.ShouldBeEqualTo(1);

            result.ShouldNotBeNull();

            var request = new UpdateAccountLegalStatusInfoAngular.Request
            {
                EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId,
                SitusAddress = new AddressRequestModel
                {
                    Street = "700 Jeffrey Way"
                }
            };
            var alert = SubcutaneousAccountsControllerWrapper.UpdateLegalStatusInfo(request);
            alert.IsSuccess().ShouldBeTrue(alert.Text);
            result = mediator.TryGetEnterprisePropertyAccount(_account.EnterprisePropertyAccountId);


            Debug.Assert(!(result is null));
            var situsAddress = result.GetSitusAddress();
            situsAddress.ShouldNotBeNull();
            situsAddress.Street.ShouldBeEqualTo(request.SitusAddress.Street);
            situsAddress.State.ShouldBeNull();
        }

    }
}