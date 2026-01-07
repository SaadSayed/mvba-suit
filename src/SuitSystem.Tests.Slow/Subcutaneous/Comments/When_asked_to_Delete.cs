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
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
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
        public void Given_success__should_populate_Text()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.Text.ShouldBeEqualTo(model.Text);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreateDate()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.CreatedDate.ShouldBeEqualTo(model.CreatedDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreatedBy()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.CreatedBy.Key.ShouldBeEqualTo(model.CreatedBy.Key);
            deleteResult.CreatedBy.Description.ShouldBeEqualTo(model.CreatedBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_value_in_the_result()
        {
            var model = Create(x => x.Type = "fee");

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.Type.ShouldBeEqualTo(model.Type);
        }

        [Test][Retry(2)]
        public void Given_Version__should_populate_Version()
        {
            var model = Create(x => x.Version = "fee");

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.Version.ShouldBeEqualTo(model.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.Id.ShouldBeEqualTo(model.Id);
            deleteResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Status()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.Status.ShouldBeEqualTo(DomainEntityCommentStatusType.Deleted.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedDate()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.DeletedDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedBy()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            var deletedBy = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            Debug.Assert(deleteResult.DeletedBy != null, "deleteResult.DeletedBy != null");
            deleteResult.DeletedBy.Key.ShouldBeEqualTo(deletedBy.Key);
            deleteResult.DeletedBy.Description.ShouldBeEqualTo(deletedBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedDate()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.UpdatedDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedBy()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.UpdatedBy.ShouldBeNull();
            if (!(deleteResult.UpdatedBy is null)) // always null, the following fix a build complaint
            {
                deleteResult.UpdatedBy.Key.ShouldBeNull();
                deleteResult.UpdatedBy.Description.ShouldBeNull();
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdateId()
        {
            var model = Create();

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.UpdateId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientContext()
        {
            var model = Create(x => x.ClientContext.Add(new KeyAndDescription("Foo", Guid.NewGuid().ToString())));

            var deleteResult = SubcutaneousCommentsReactControllerWrapper.Delete(model.Id);
            deleteResult.ClientContext.Count.ShouldBeEqualTo(1);
            deleteResult.ClientContext.First().Key.ShouldBeEqualTo(model.ClientContext.First().Key);
            deleteResult.ClientContext.First().Description.ShouldBeEqualTo(model.ClientContext.First().Description);
        }

        [Test][Retry(2)]
        public void Given_an_Id_for_a_Comment_that_has_been_marked_deleted__should_return_an_error_alert()
        {
            var createResult = Create();
            SubcutaneousCommentsReactControllerWrapper.Delete(createResult.Id); // implicit
            SubcutaneousCommentsReactControllerWrapper.Delete(createResult.Id, expectSuccess: false);
        }
    }
}