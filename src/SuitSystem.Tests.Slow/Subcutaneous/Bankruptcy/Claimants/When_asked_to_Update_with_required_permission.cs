using System.Collections.Generic;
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
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new BankruptcyClaimantReactModel();

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKeys = new List<string>();
            var request = model.MapToRequest<BankruptcyClaimantReactModel>();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKeys = new List<string>{"x"};

            var request = model.MapToRequest<BankruptcyClaimantReactModel>();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            var request = model.MapToRequest<BankruptcyClaimantReactModel>();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            var request = model.MapToRequest<BankruptcyClaimantReactModel>();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult= SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first); // implicit
        }

        [Test][Retry(2)]
        public void Given_item_with_changed_ClientNoticeStatus_and_comments__should_create_a_history_event_containing_the_comments()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.ClientNoticeStatus = new KeyAndDescriptionReactModel(ClientNoticeStatusType.NoTaxes); // default is Unknown
            const string comment = "Not in dataload";
            
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first, comment);
            var history = SubcutaneousBankruptcyCaseHistoryReactControllerWrapper.List(first.BankruptcyCaseId);
            var matches = history.Where(x => x.EventCategory.Key == BankruptcyCaseEventType.ClaimantEvent.Key).ToList();
            matches.Count.ShouldBeEqualTo(1);
            var match = matches.First();
            match.Comment.Contains(comment).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionName()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().TryGetJurisdiction(new Identifier(model.JurisdictionKeys.First()));
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            updateResult.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            updateResult.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }
        
        [Test][Retry(2)]
        public void Given_existing_Claimant_for_the_Jurisdiction__should_return_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            var request = model.MapToRequest<BankruptcyClaimantReactModel>();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsFullClaimant()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.IsFullClaimant = true;
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.IsFullClaimant.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientNoticeStatus()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            first.ClientNoticeStatus = new KeyAndDescriptionReactModel(ClientNoticeStatusType.NoTaxes);
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.ClientNoticeStatus.Key.ShouldBeEqualTo(ClientNoticeStatusType.NoTaxes.Key);
            updateResult.ClientNoticeStatus.Description.ShouldBeEqualTo(ClientNoticeStatusType.NoTaxes.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.BankruptcyClaimIds.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.IsActive.ShouldBeTrue();
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.SetIsActive(new ChangeBankruptcyClaimantIsActive.Request{Id =first.Id, IsActive = false});
            updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanBeDeleted()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.CanBeDeleted.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Summaries()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            var updateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.Update(first);
            updateResult.Summaries.ShouldNotBeNull();
        }

    }
}