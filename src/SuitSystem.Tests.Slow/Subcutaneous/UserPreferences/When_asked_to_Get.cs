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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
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
        public void Given_success__should_populate_SettingIds()
        {
            var model = Create();

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            getResult.SettingIds.ShouldContainAll(model.SettingIds);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UserKey()
        {
            var model = Create();

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            var createdBy = IoCUtility.GetInstance<IMediator>().CurrentUser();
            getResult.UserKey.ShouldBeEqualTo(createdBy.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = Create();

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            getResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Type()
        {
            var model = Create(x=>x.Type = "fee");

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            getResult.Type.ShouldBeEqualTo(model.Type);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Version()
        {
            var model = Create(x => x.Version = "fee");

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            getResult.Version.ShouldBeEqualTo(model.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = Create();

            var getResult = SubcutaneousUserPreferencesReactControllerWrapper.Get(model.Id);
            getResult.Id.ShouldBeEqualTo(model.Id);
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

    }
}