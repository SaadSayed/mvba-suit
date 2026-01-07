using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_CreateMultiple_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKeys = new List<string>();

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKeys = new List<string>{"x"};

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model); // implicit
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.Id.ShouldNotBeNullOrEmpty();
            first.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionName()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(createResult.First().Jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            first.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }
        
        [Test][Retry(2)]
        public void Given_existing_Claimant_for_the_Jurisdiction__should_return_success_but_empty_added_list()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            var items = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model, expectSuccess:true);
            items.Count.ShouldBeEqualTo(0); // failed to add
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsFullClaimant()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.IsFullClaimant.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientNoticeStatus()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.ClientNoticeStatus.Key.ShouldBeEqualTo(ClientNoticeStatusType.Unknown.Key);
            first.ClientNoticeStatus.Description.ShouldBeEqualTo(ClientNoticeStatusType.Unknown.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.BankruptcyClaimIds.ShouldBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanBeDeleted()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.CanBeDeleted.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Summaries()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.Summaries.ShouldNotBeNull();
        }
    }
}
