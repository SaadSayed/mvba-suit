using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private AttorneyAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid()+"@foo.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);
            _saved = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
        }

        [Test][Retry(2)]
        public void Given_BarNumber_is_changed__should_return_a_success_alert()
        {
            _saved.BarNumber = Common.GetRandomBarNumber();

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.BarNumber.ShouldBeEqualTo(_saved.BarNumber);
        }


        [Test][Retry(2)]
        public void Given_Gender_is_changed__should_populate_the_model()
        {
            _saved.Gender = GetGenderDropDownList.GetItem(Gender.Male).Key;

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.Gender.ShouldBeEqualTo(_saved.Gender);
        }


        [Test][Retry(2)]
        public void Given_EmailAddress_is_changed__should_populate_the_model()
        {
            _saved.Email = "woo@mvba.com";

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.Email.ShouldBeEqualTo(_saved.Email);
        }

        [Test][Retry(2)]
        public void Given_SignatureEmail_is_changed__should_populate_the_model()
        {
            _saved.SignatureEmail = "woo@mvba.com";

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.SignatureEmail.ShouldBeEqualTo(_saved.SignatureEmail);
        }

        [Test][Retry(2)]
        public void Given_IsLitigationAttorney_is_changed__should_populate_the_model()
        {
            _saved.IsLitigationAttorney = true;

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.IsLitigationAttorney.ShouldBeEqualTo(_saved.IsLitigationAttorney);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactGuid_is_changed__should_populate_the_model()
        {
            _saved.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactGuid.ShouldBeEqualTo(_saved.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactEmail_is_changed__should_populate_the_model()
        {
            _saved.EFileTexasServiceContactEmail = "e@mvbalaw.com";

            var updated = SubcutaneousAttorneysControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactEmail.ShouldBeEqualTo(_saved.EFileTexasServiceContactEmail);
        }

    }
}