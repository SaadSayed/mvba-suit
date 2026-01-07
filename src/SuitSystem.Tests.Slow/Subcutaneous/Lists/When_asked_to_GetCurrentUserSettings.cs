using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Lists
{
    [TestFixture]
    public class When_asked_to_GetCurrentUserSettings : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_populate_LoginName()
        {
            var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.LoginName.ShouldBeEqualTo(user.LoginName);
        }

        [Test][Retry(2)]
        public void Should_populate_UserId()
        {
            var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.UserId.ShouldBeEqualTo(user.Id.ToString());
        }

        [Test][Retry(2)]
        public void Should_populate_UserDisplayName()
        {
            var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.UserDisplayName.ShouldBeEqualTo(user.DisplayName);
        }

        [Test][Retry(2)]
        public void Given_current_user_does_not_have_a_batch__should_NOT_populate_DefaultBatch()
        {
            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.DefaultBatch.Key.ShouldBeEqualTo("");
            settings.DefaultBatch.Description.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_current_user_has_a_batch__should_populate_DefaultBatch()
        {
            var batch = SubcutaneousBatchesControllerWrapper.Create(new CreateBatchAngular.Request { Name = "My batch", IsDefault = true });
            batch.Id.ShouldNotBeNull();

            var batchInfo = SubcutaneousBatchesControllerWrapper.Edit(batch.Id);

            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.DefaultBatch.Key.ShouldBeEqualTo(batch.Id);
            settings.DefaultBatch.Description.ShouldBeEqualTo(batchInfo.Name);
        }

        [Test][Retry(2)]
        public void Given_current_user_does_not_have_a_working_set__should_NOT_populate_DefaultWorkingSet()
        {
            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.DefaultWorkingSet.Key.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_current_user_has_a_working_set__should_populate_DefaultBatch()
        {
            var workingSet = SubcutaneousWorkingSetsControllerWrapper.CreateNormalWorkingSet(new CreateNormalWorkingSetAngular.Request { Name = "My batch" });
            workingSet.Identifier.ShouldNotBeNull();

            var settings = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            settings.DefaultWorkingSet.Key.ShouldBeEqualTo(workingSet.Identifier);
            settings.DefaultWorkingSet.Description.ShouldBeEqualTo(workingSet.DisplayText);
        }
    }
}