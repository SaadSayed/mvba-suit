using System;
using System.Diagnostics;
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
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Comments
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        private DomainEntityCommentReactModel Create(params Action<CreateDomainEntityComment.Request>[] actions)
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());
            foreach (var action in actions)
            {
                action(model);
            }

            return SubcutaneousCommentsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_an_empty_id__should_return_an_error_alert()
        {
            SubcutaneousCommentsReactControllerWrapper.Get("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_id__should_return_an_error_alert()
        {
            SubcutaneousCommentsReactControllerWrapper.Get("6", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreateDate()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.CreatedDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreatedBy()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            var createdBy = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            updateResult.CreatedBy.Key.ShouldBeEqualTo(createdBy.Key);
            updateResult.CreatedBy.Description.ShouldBeEqualTo(createdBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version

            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_Text__should_populate_the_value_in_the_result()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.Text = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.Text.ShouldBeEqualTo(updateRequest.Text);
        }

        [Test][Retry(2)]
        public void Given_Type__should_populate_the_value_in_the_result()
        {
            var model = Create(x=>x.Type = "fee");
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.Type = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.Type.ShouldBeEqualTo(updateRequest.Type);
        }

        [Test][Retry(2)]
        public void Given_Version__should_populate_the_value_in_the_result()
        {
            var model = Create(x => x.Version = "fee");
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.Version = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.Version.ShouldBeEqualTo(updateRequest.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.Id.ShouldNotBeEqualTo(model.Id);
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
            updateResult.Id.ShouldNotBeEqualTo(model.Id); // updates get a new id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Status_and_change_old_comment_status()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.Status.ShouldBeEqualTo(DomainEntityCommentStatusType.Active.Key);

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Status.ShouldBeEqualTo(DomainEntityCommentStatusType.Updated.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedDate()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.DeletedDate.ShouldBeEqualTo("");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedBy()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version

            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            if (!(updateResult.DeletedBy is null))  // always null, the following fix a build complaint
            {
                updateResult.DeletedBy.Key.ShouldBeNull();
                updateResult.DeletedBy.Description.ShouldBeNull();
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedDate_on_the_old_comment()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.UpdatedDate.ShouldBeEqualTo("");

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.UpdatedDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedBy_on_the_old_comment()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            if (!(updateResult.UpdatedBy is null))// always null, the following fix a build complaint
            {
                updateResult.UpdatedBy.Key.ShouldBeNull();
                updateResult.UpdatedBy.Description.ShouldBeNull();
            }

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            Debug.Assert(getResult.UpdatedBy != null, "getResult.UpdatedBy != null");
            getResult.UpdatedBy.Key.ShouldBeEqualTo(updateResult.CreatedBy.Key);
            getResult.UpdatedBy.Description.ShouldBeEqualTo(updateResult.CreatedBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdateId_on_the_new_comment()
        {
            var model = Create();
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.UpdateId.ShouldBeEqualTo(model.Id);
            updateResult.UpdateId.ShouldNotContain("/");

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.UpdateId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientContext()
        {
            var model = Create(x=>x.ClientContext.Add(new KeyAndDescription("Foo", Guid.NewGuid().ToString())));
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = model.Text,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);
            updateResult.ClientContext.Count.ShouldBeEqualTo(1);
            updateResult.ClientContext.First().Key.ShouldBeEqualTo(model.ClientContext.First().Key);
            updateResult.ClientContext.First().Description.ShouldBeEqualTo(model.ClientContext.First().Description);
        }

        [Test][Retry(2)]
        public void Given_an_Id_for_a_Comment_that_has_already_been_updated__should_return_an_error_alert()
        {
            var createResult = Create();

            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = createResult.Text,
                Id = createResult.Id,
                Type = createResult.Type,
                Version = createResult.Version
            };

            SubcutaneousCommentsReactControllerWrapper.Update(updateRequest); // implicit
            SubcutaneousCommentsReactControllerWrapper.Update(updateRequest, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_an_Id_for_a_Comment_that_has_been_marked_deleted__should_return_an_error_alert()
        {
            var createResult = Create();
            SubcutaneousCommentsReactControllerWrapper.Delete(createResult.Id); // implicit
            
            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = createResult.Text,
                Id = createResult.Id,
                Type = createResult.Type,
                Version = createResult.Version
            };
            SubcutaneousCommentsReactControllerWrapper.Update(updateRequest, expectSuccess: false);
        }
    }
}