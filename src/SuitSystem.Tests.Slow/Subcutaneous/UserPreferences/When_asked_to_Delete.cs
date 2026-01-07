using System;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.UserPreferences
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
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
        public void Given_success__should_return_success_message()
        {
            var model = Create();

            SubcutaneousUserPreferencesReactControllerWrapper.Delete(model.Id, expectSuccess:true,expectedMessage: "User Preference was successfully deleted.");
        }
    }
}