using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.BarNumber.ShouldBeEqualTo(saveResult.BarNumber);
            attorneyModel.Gender.Key.ShouldBeEqualTo(userModel.Gender.SelectedValue?.Key);
            attorneyModel.Gender.Description.ShouldBeEqualTo(Gender.GetFor(userModel.Gender.SelectedValue?.Key).Description);
        }

        [Test][Retry(2)]
        public void Given_EmailAddress__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.Email = "attorney@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.Email.ShouldBeEqualTo(userModel.Email);
        }

        [Test][Retry(2)]
        public void Given_SignatureEmail__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.SignatureEmail = "attorney@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.SignatureEmail.ShouldBeEqualTo(userModel.SignatureEmail);
        }
        
        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactGuid__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.EFileTexasServiceContactGuid.ShouldBeEqualTo(userModel.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactEmail__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid()+"@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.EFileTexasServiceContactEmail.ShouldBeEqualTo(userModel.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasGuid__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasGuid.SelectedValue = new KeyValue(Guid.NewGuid().ToString(), "");

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.EFileTexasGuid.ShouldBeEqualTo(userModel.EFileTexasGuid.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_IsDefaultBankruptcyAttorney__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorney = IoCUtility.GetInstance<IMediator>().GetAttorney(saveResult.AttorneyId);
            attorney.IsDefaultBankruptcyAttorney = true;

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.IsDefaultBankruptcyAttorney.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_attorney_has_an_office_with_mailing_address__should_populate_MailingAddress()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorney = IoCUtility.GetInstance<IMediator>().GetAttorney(saveResult.AttorneyId);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.MailingAddress.ShouldBeEqualToAddress(attorney.Office.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid() + "@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);
            var user = IoCUtility.GetInstance<IMediator>().GetUserAndResolveAlias(saveResult.Id.ToInt32());

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            // ReSharper disable once PossibleNullReferenceException
            attorneyModel.Name.ShouldBeEqualTo(user.DisplayName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid() + "@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysReactControllerWrapper.Get(saveResult.AttorneyId);
            attorneyModel.Key.ShouldBeEqualTo(saveResult.Key);
        }
    }
}