using System;
using System.Linq;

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
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        private static UserPreferenceReactModel CreateUserPreference()
        {
            var model = new CreateUserPreference.Request();
            Common.SetRequiredFields(model, Guid.NewGuid().ToString().Split('-')[0]);
            var createResult = SubcutaneousUserPreferencesReactControllerWrapper.Create(model);
            return createResult;
        }

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentUser = mediator.CurrentUser();
            var preferences = SubcutaneousUserPreferencesReactControllerWrapper.List(currentUser.Key);
            foreach (var item in preferences)
            {
                SubcutaneousUserPreferencesReactControllerWrapper.Delete(item.Id);
            }
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousUserPreferencesReactControllerWrapper.List("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousUserPreferencesReactControllerWrapper.List(" ", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_invalid_User_key__should_return_a_success_alert()
        {
            SubcutaneousUserPreferencesReactControllerWrapper.List("6");   // because could be entity w/o UserPreferences
        }

        [Test][Retry(2)]
        public void Given_valid_User_key_and_an_active_UserPreference_exists__should_return_it_in_the_list()
        {
            var createResult = CreateUserPreference();

            var listResult = SubcutaneousUserPreferencesReactControllerWrapper.List(createResult.UserKey);
            listResult.Count.ShouldBeEqualTo(1);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }
    }
}