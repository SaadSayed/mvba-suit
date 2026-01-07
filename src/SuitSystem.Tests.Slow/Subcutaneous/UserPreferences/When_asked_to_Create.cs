using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.UserPreferences
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateUserPreference.Request();

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_DomainId__should_return_an_error_alert()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.DomainId = "";

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Json__should_return_an_error_alert()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            // ReSharper disable once AssignNullToNotNullAttribute
            model.SettingIds = null;

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Type__should_return_an_error_alert()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Type = "";

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Version__should_return_an_error_alert()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Version = "";

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            SubcutaneousUserPreferencesReactControllerWrapper.Create(model); // implicit
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_DomainId()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.DomainId.ShouldBeEqualTo(model.DomainId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SettingIds()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.SettingIds.ShouldContainAll(model.SettingIds);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Type()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Type = "fee";

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.Type.ShouldBeEqualTo(model.Type);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Version()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            model.Version = "fee";

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.Version.ShouldBeEqualTo(model.Version);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_UserKey()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString());

            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            createResult.UserKey.ShouldNotBeNullOrEmpty();
            createResult.UserKey.ShouldBeEqualTo(IoCUtility.GetInstance<IMediator>().CurrentUser().Key);
        }

    }
}
