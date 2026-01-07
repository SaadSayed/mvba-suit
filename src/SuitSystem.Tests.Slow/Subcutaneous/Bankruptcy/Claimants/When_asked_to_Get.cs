using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        [Test][Retry(2)]
        public void Given_item_exists__should_return_a_success_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id); // implicit
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionName()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().TryGetJurisdiction(new Identifier(model.JurisdictionKeys.First()));
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            getResult.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            getResult.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsFullClaimant()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.IsFullClaimant.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientNoticeStatus()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.ClientNoticeStatus.Key.ShouldBeEqualTo(ClientNoticeStatusType.Unknown.Key);
            getResult.ClientNoticeStatus.Description.ShouldBeEqualTo(ClientNoticeStatusType.Unknown.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.BankruptcyClaimIds.ShouldBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.IsActive.ShouldBeTrue();

            var claimant = IoCUtility.GetInstance<IMediator>().GetClaimant(first.Id);
            claimant.Inactive = true;
            getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanBeDeleted()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.CanBeDeleted.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Summaries()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var getResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Get(first.Id);
            getResult.Summaries.ShouldNotBeNull();
        }
    }
}