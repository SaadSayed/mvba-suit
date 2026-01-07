using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.UserPreferences
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        private UserPreferenceReactModel Create(params Action<CreateUserPreference.Request>[] actions)
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());
            foreach (var action in actions)
            {
                action(model);
            }

            return SubcutaneousUserPreferencesReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_an_empty_id__should_return_an_error_alert()
        {
            SubcutaneousUserPreferencesReactControllerWrapper.Get("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_id__should_return_an_error_alert()
        {
            SubcutaneousUserPreferencesReactControllerWrapper.Get("6", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UserKey()
        {
            var model = Create();
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            var createdBy = IoCUtility.GetInstance<IMediator>().CurrentUser();
            updateResult.UserKey.ShouldBeEqualTo(createdBy.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = Create();
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            updateResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SettingIds()
        {
            var model = Create();
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.SettingIds = new[]{Guid.NewGuid().ToString()};

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            updateResult.SettingIds.ShouldContainAll(updateRequest.SettingIds);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Type()
        {
            var model = Create(x=>x.Type = "fee");
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.Type = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            updateResult.Type.ShouldBeEqualTo(updateRequest.Type);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Version()
        {
            var model = Create(x => x.Version = "fee");
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };
            updateRequest.Version = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            updateResult.Version.ShouldBeEqualTo(updateRequest.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = Create();
            var updateRequest = new UpdateUserPreference.Request
            {
                SettingIds = model.SettingIds,
                Id = model.Id,
                Type = model.Type,
                Version = model.Version
            };

            var updateResult = SubcutaneousUserPreferencesReactControllerWrapper.Update(updateRequest);
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
            updateResult.Id.ShouldBeEqualTo(model.Id);
        }
    }
}