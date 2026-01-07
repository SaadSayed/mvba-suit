using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Comments
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        private static DomainEntityCommentReactModel CreateComment()
        {
            var model = new CreateDomainEntityComment.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString().Split('-')[0]);
            var createResult = SubcutaneousCommentsReactControllerWrapper.Create(model);
            return createResult;
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousCommentsReactControllerWrapper.List("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousCommentsReactControllerWrapper.List(" ", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_invalid_DomainId__should_return_a_success_alert()
        {
            SubcutaneousCommentsReactControllerWrapper.List("6");   // because could be entity w/o comments
        }

        [Test][Retry(2)]
        public void Given_valid_DomainId_and_an_active_Comment_exists__should_return_it_in_the_list()
        {
            var createResult = CreateComment();

            var listResult = SubcutaneousCommentsReactControllerWrapper.List(createResult.DomainId);
            listResult.Count.ShouldBeEqualTo(1);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_DomainId_and_a_deleted_Comment_exists__should_return_it_in_the_list()
        {
            var createResult = CreateComment();

            SubcutaneousCommentsReactControllerWrapper.Delete(createResult.Id);

            var listResult = SubcutaneousCommentsReactControllerWrapper.List(createResult.DomainId);
            listResult.Count.ShouldBeEqualTo(1);
            listResult.Any(x => x.Id == createResult.Id).ShouldBeTrue();

        }

        [Test][Retry(2)]
        public void Given_valid_DomainId_and_an_updated_Comment_exists__should_return_it_in_the_list()
        {
            var createResult = CreateComment();

            var updateRequest = new UpdateDomainEntityComment.Request
            {
                Text = createResult.Text,
                Id = createResult.Id,
                Type = createResult.Type,
                Version = createResult.Version
            };

            var updateResult = SubcutaneousCommentsReactControllerWrapper.Update(updateRequest);

            var listResult = SubcutaneousCommentsReactControllerWrapper.List(createResult.DomainId);
            listResult.Count.ShouldBeEqualTo(2); // original and the update
            listResult.Any(x => x.Id == createResult.Id).ShouldBeTrue();
            listResult.Any(x => x.Id == updateResult.Id).ShouldBeTrue();
        }

    }
}