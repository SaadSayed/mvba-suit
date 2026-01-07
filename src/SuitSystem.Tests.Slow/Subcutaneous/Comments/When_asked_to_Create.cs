using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Comments
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateDomainEntityComment.Request();

            SubcutaneousCommentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_DomainId__should_return_an_error_alert()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.DomainId = "";

            SubcutaneousCommentsReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Text__should_return_an_error_alert()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Text = "";

            SubcutaneousCommentsReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Type__should_return_an_error_alert()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Type = "";

            SubcutaneousCommentsReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Version__should_return_an_error_alert()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Version = "";

            SubcutaneousCommentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            SubcutaneousCommentsReactControllerWrapper.Create(model); // implicit
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_CreateDate()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.CreatedDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreatedBy()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            var createdBy = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            createResult.CreatedBy.Key.ShouldBeEqualTo(createdBy.Key);
            createResult.CreatedBy.Description.ShouldBeEqualTo(createdBy.Description);
        }

        [Test][Retry(2)]
        public void Given_DomainId__should_populate_the_value_in_the_result()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_Text__should_populate_the_value_in_the_result()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.Text.ShouldBeEqualTo(model.Text);
        }

        [Test][Retry(2)]
        public void Given_Type__should_populate_the_value_in_the_result()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Type = "fee";

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.Type.ShouldBeEqualTo(model.Type);
        }

        [Test][Retry(2)]
        public void Given_Version__should_populate_the_value_in_the_result()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Version = "fee";

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.Version.ShouldBeEqualTo(model.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Status()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.Status.ShouldBeEqualTo(DomainEntityCommentStatusType.Active.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedDate()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.DeletedDate.ShouldBeEqualTo("");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedBy()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            if (!(createResult.DeletedBy is null)) // always null, the following fix a build complaint
            {
                createResult.DeletedBy.Key.ShouldBeNull();
                createResult.DeletedBy.Description.ShouldBeNull();
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedId()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.UpdateId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedDate()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.UpdatedDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedBy()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            if (!(createResult.UpdatedBy is null)) // always null, the following fix a build complaint
            {
                createResult.UpdatedBy.Key.ShouldBeNull();
                createResult.UpdatedBy.Description.ShouldBeNull();
            }
        }

        [Test][Retry(2)]
        public void Given_ClientContext__should_populate_the_result()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());
            model.ClientContext.Add(new KeyAndDescription("Foo", Guid.NewGuid().ToString()));

            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            createResult.ClientContext.Count.ShouldBeEqualTo(1);
            createResult.ClientContext.First().Key.ShouldBeEqualTo(model.ClientContext.First().Key);
            createResult.ClientContext.First().Description.ShouldBeEqualTo(model.ClientContext.First().Description);
        }
    }
}
