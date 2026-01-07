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
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Comments
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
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

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Text.ShouldBeEqualTo(model.Text);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreateDate()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.CreatedDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreatedBy()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            var createdBy = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            getResult.CreatedBy.Key.ShouldBeEqualTo(createdBy.Key);
            getResult.CreatedBy.Description.ShouldBeEqualTo(createdBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Type()
        {
            var model = Create(x=>x.Type = "fee");

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Type.ShouldBeEqualTo(model.Type);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Version()
        {
            var model = Create(x => x.Version = "fee");

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Version.ShouldBeEqualTo(model.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Id.ShouldBeEqualTo(model.Id);
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Status()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.Status.ShouldBeEqualTo(DomainEntityCommentStatusType.Active.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedDate()
        {
            var model = Create();

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var comment = ravenDbRepository.Get<RavenDomainEntityComment>(model.Id);
            Debug.Assert(comment != null, nameof(comment) + " != null");
            comment.Status = DomainEntityCommentStatusType.Deleted.Key;
            comment.DeletedBy = comment.CreatedBy;
            comment.DeletedDate = DateTime.Now;

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(comment);

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.DeletedDate.ShouldBeEqualTo(comment.DeletedDate.ToIso8601String());
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_DeletedBy()
        {
            var model = Create();

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var comment = ravenDbRepository.Get<RavenDomainEntityComment>(model.Id);
            Debug.Assert(comment != null, nameof(comment) + " != null");
            comment.Status = DomainEntityCommentStatusType.Deleted.Key;
            comment.DeletedBy = comment.CreatedBy;
            comment.DeletedDate = DateTime.Now;

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(comment);

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            var deletedBy = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            Debug.Assert(getResult.DeletedBy != null, "getResult.DeletedBy != null");
            getResult.DeletedBy.Key.ShouldBeEqualTo(deletedBy.Key);
            getResult.DeletedBy.Description.ShouldBeEqualTo(deletedBy.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedDate()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.UpdatedDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdatedBy()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.UpdatedBy.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdateId()
        {
            var model = Create();

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.UpdateId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClientContext()
        {
            var model = Create(x=>x.ClientContext.Add(new KeyAndDescription("Foo", Guid.NewGuid().ToString())));

            var getResult = SubcutaneousCommentsReactControllerWrapper.Get(model.Id);
            getResult.ClientContext.Count.ShouldBeEqualTo(1);
            getResult.ClientContext.First().Key.ShouldBeEqualTo(model.ClientContext.First().Key);
            getResult.ClientContext.First().Description.ShouldBeEqualTo(model.ClientContext.First().Description);
        }
    }
}