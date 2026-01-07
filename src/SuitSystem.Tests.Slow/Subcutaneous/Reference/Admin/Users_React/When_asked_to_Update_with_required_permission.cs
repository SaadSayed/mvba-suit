using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Create(null));
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<User>().Where(x => x != CurrentUser));
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousUsersReactControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 422);
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.LoginName.ShouldBeEqualTo(createResult.LoginName);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_FirstName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.FirstName = null;

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_FirstName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.FirstName = "";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_FirstName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.FirstName = new string('x', UserMap.FirstNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FirstName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.FirstName.ShouldBeEqualTo(createResult.FirstName);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_LastName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.LastName = null;

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_LastName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LastName = "";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_LastName_is_longer_that_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LastName = new string('x', UserMap.LastNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LastName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.LastName.ShouldBeEqualTo(createResult.LastName);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.Office = null;

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Office = new KeyAndDescriptionReactModel("", "");

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_invalid_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Office = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            SubcutaneousUsersReactControllerWrapper.Update(createResult); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Active()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Active.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Office()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            var office = IoCUtility.GetInstance<IMediator>().GetOffice(model.Office.Key);
            var expected = new KeyAndDescriptionReactModel(office);
            updateResult.Office.Key.ShouldBeEqualTo(expected.Key);
            updateResult.Office.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtesyTitle()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // by default there is no courtesy title
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CourtesyTitle.Key.ShouldBeEqualTo("");
            updateResult.CourtesyTitle.Description.ShouldBeEqualTo("");

            // create with a courtesy title
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)].Identifier;
            var expected = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected));
            createResult.CourtesyTitle = expected;

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            updateResult.CourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_CourtesyTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CourtesyTitle = new KeyAndDescriptionReactModel(new string('x', UserMap.CourtesyTitleMaxLength + 1), "");

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var officeModel = new OfficeReactModel();
            Offices_React.Common.SetRequiredFields(officeModel);
            officeModel.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob Jones",
                Street = "123 Main St",
                City = "Anywhere",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "31231",
                ZipPlus = "1231"
            };
            var officeCreateResult = SubcutaneousOfficesReactControllerWrapper.Create(officeModel);

            var office = IoCUtility.GetInstance<IMediator>().GetOffice(officeCreateResult.Id);
            var expected = new KeyAndDescriptionReactModel(office);
            createResult.Office = expected;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(officeModel.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Email = model.LoginName + "@mvbalaw.com";

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test]
        [Retry(2)]
        public void Given_Email_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Email = new string('x', UserMap.EmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EfileTexasPassword()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasPassword = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasPassword.ShouldBeEqualTo(createResult.EFileTexasPassword);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasPassword_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasPassword = new string('x', UserMap.EFileTexasPasswordMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasEmail = model.LoginName + "@mvbalaw.com";

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasEmail.ShouldBeEqualTo(createResult.EFileTexasEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasEmail = new string('x', UserMap.EFileTexasEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureEmail = model.LoginName + "@mvbalaw.com";

            // not saved for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.SignatureEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.SignatureEmail.ShouldBeEqualTo(createResult.SignatureEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AttorneyId()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // empty for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.AttorneyId.ShouldBeEqualTo("");

            // set for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.AttorneyId.ShouldNotBeNullOrEmpty();
            SubcutaneousAttorneysReactControllerWrapper.Get(updateResult.AttorneyId);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.SignatureEmail = new string('x', AttorneyMap.SignatureEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasServiceContactEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";

            // not saved for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasServiceContactEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";
            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasServiceContactEmail.ShouldBeEqualTo(createResult.EFileTexasServiceContactEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasServiceContactEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.EFileTexasServiceContactEmail = new string('x', AttorneyMap.EFileTexasServiceContactEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAttorney()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsAttorney = true;

            // without fields required by Attorney
            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false); // note: user creation succeeded, only attorney creation failed

            Common.SetRequiredFieldsForAttorney(createResult);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsAttorney.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetAttorney(updateResult.Key); // throws if not found
            IoCUtility.GetInstance<IMediator>().GetAttorney(updateResult.AttorneyId); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSuitLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            Common.SetRequiredFieldsForLegalAssistant(createResult);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsSuitLegalAssistant.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetLegalAssistant(updateResult.Key); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsLitigationLegalAssistant = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsLitigationLegalAssistant.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationAttorney()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsLitigationAttorney = true;

            // not saved for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsLitigationAttorney.ShouldBeFalse();

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcies()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeBankruptcies = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeBankruptcies.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeFilingStatus()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeFilingStatus = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeFilingStatus.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeLookupData = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcyLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeBankruptcyLookupData = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeBankruptcyLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeleteFile()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanDeleteFile = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanDeleteFile.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeactivateCase()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanDeactivateCase = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanDeactivateCase.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanEditAccountTaxes()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanEditAccountTaxes = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanEditAccountTaxes.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanImpersonatePermissions = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanRequestMassMail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanRequestMassMail = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanRequestMassMail.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeOtherUserComments()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeOtherUserComments = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeOtherUserComments.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSendLastAction()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanSendLastAction = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanSendLastAction.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanManageDataloads()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanManageDataloads = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanManageDataloads.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImportHolds()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanImportHolds = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanImportHolds.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSeeOthersEFilingsInTheMasterList()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanSeeOthersEFilingsInTheMasterList = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanSeeOthersEFilingsInTheMasterList.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeTEAData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeTEAData = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeTEAData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsAdmin = true;

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Key.ShouldBeEqualTo(User.CreateKey(createResult.LoginName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MiddleName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.MiddleName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.MiddleName.ShouldBeEqualTo(createResult.MiddleName);
        }

        [Test]
        [Retry(2)]
        public void Given_MiddleName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.MiddleName = new string('x', UserMap.MiddleNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NameSuffix()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.NameSuffix = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.NameSuffix.ShouldBeEqualTo(createResult.NameSuffix);
        }

        [Test]
        [Retry(2)]
        public void Given_NameSuffix_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.NameSuffix = new string('x', UserMap.NameSuffixMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Title()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Title = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Title.ShouldBeEqualTo(createResult.Title);
        }

        [Test]
        [Retry(2)]
        public void Given_Title_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Title = new string('x', UserMap.TitleMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BarNumber()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.BarNumber = Attorneys_React.Common.GetRandomBarNumber();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.BarNumber.ShouldBeEqualTo(createResult.BarNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_BarNumber_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.BarNumber = new string('x', UserMap.BarNumberMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NotaryExpiration()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var dateTime = new DateTime(2025, 12, 18);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.NotaryExpiration = null;

            // no value is OK
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.NotaryExpiration.ShouldBeEqualTo("");

            // valid date is OK
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);
            createResult.NotaryExpiration = dateTime.ToString();

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.NotaryExpiration.ShouldBeEqualTo(dateTime.ToIso8601String());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.SignatureName.ShouldBeEqualTo(createResult.SignatureName);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureName = new string('x', UserMap.SignatureNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureFontLetter()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var guid = Guid.NewGuid().ToString().Replace("-", "");
            createResult.SignatureFontLetter = guid.Substring(new Random().Next(guid.Length), 1);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.SignatureFontLetter.ShouldBeEqualTo(createResult.SignatureFontLetter);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureFontLetter_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureFontLetter = new string('x', UserMap.SignatureFontLetterMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "123"
            };

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            var expected = new ReactPhoneModel
            {
                Number = "5125551212",
                Extension = "123"
            };
            updateResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PreferredName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.PreferredName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.PreferredName.ShouldBeEqualTo(createResult.PreferredName);
        }

        [Test]
        [Retry(2)]
        public void Given_PreferredName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.PreferredName = new string('x', UserMap.PreferredNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Initials()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Initials = Guid.NewGuid().ToString().Substring(0, 3);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Initials.ShouldBeEqualTo(createResult.Initials);
        }

        [Test]
        [Retry(2)]
        public void Given_Initials_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Initials = new string('x', UserMap.InitialsMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(User.BuildDisplayName(createResult.FirstName, createResult.MiddleName, createResult.LastName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Gender()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // not saved for non-attorneys
            var options = SubcutaneousListsControllerWrapper.GetGenders();
            var selected = options[new Random().Next(options.Count)].Key;
            var expected = new KeyAndDescriptionReactModel(Gender.GetFor(selected));
            createResult.Gender = expected;
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Gender.Key.ShouldBeEqualTo("");
            updateResult.Gender.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.Gender = expected;

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Gender.Key.ShouldBeEqualTo(expected.Key);
            updateResult.Gender.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasServiceContactGuid()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            // not saved for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasServiceContactGuid.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();
            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasServiceContactGuid.ShouldBeEqualTo(createResult.EFileTexasServiceContactGuid);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasServiceContactGuid_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);

            // not saved for non-attorneys so no error
            SubcutaneousUsersReactControllerWrapper.Update(createResult); // success

            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);
            SubcutaneousUsersReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasGuid()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            FakeEFMClient.WriteAttorneysJson();
            var attorneyList = IoCUtility.GetInstance<FakeEFMClient>().GetAttorneyList(null).Attorneys;

            var efmAttorney = attorneyList.First();

            createResult.EFileTexasGuid = new KeyAndDescriptionReactModel(efmAttorney.Guid, User.BuildDisplayName(efmAttorney.FirstName, efmAttorney.MiddleName, efmAttorney.LastName));

            // not saved for non-attorneys
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasGuid.Key.ShouldBeEqualTo("");
            updateResult.EFileTexasGuid.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFieldsForAttorney(createResult);

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.EFileTexasGuid.Key.ShouldBeEqualTo(createResult.EFileTexasGuid.Key);
            updateResult.EFileTexasGuid.Description.ShouldBeEqualTo(createResult.EFileTexasGuid.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Alias()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.Alias.Key.ShouldBeEqualTo("");
            updateResult.Alias.Description.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OriginalLoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.OriginalLoginName.ShouldBeEqualTo(createResult.LoginName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_HasImage()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var fileSystem = IoCUtility.GetInstance<IFileSystemService>();
            var imageDir = Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages");
            fileSystem.CreateDirectory(imageDir);
            fileSystem.Writefile(Path.Combine(imageDir, createResult.LoginName + ".jpg"), "test");

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.HasImage.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ImagePath()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var fileSystem = IoCUtility.GetInstance<IFileSystemService>();
            var imageDir = Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages");
            fileSystem.CreateDirectory(imageDir);
            fileSystem.Writefile(Path.Combine(imageDir, createResult.LoginName + ".jpg"), "test");

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.ImagePath.ShouldBeEqualTo($"../../Content/UserImages/{createResult.LoginName}.jpg");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DataloadNotificationJurisdictions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var jurisdiction = TestObjects.AnyJurisdiction;
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            createResult.DataloadNotificationJurisdictions = new List<KeyAndDescriptionReactModel>
            {
                expected
            };

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.DataloadNotificationJurisdictions.Count.ShouldBeEqualTo(1);
            var item = updateResult.DataloadNotificationJurisdictions.First();
            item.Key.ShouldBeEqualTo(expected.Key);
            item.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SummaryReportJurisdictions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var jurisdiction = TestObjects.AnyJurisdiction;
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            createResult.SummaryReportJurisdictions = new List<KeyAndDescriptionReactModel>
            {
                expected
            };

            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.SummaryReportJurisdictions.Count.ShouldBeEqualTo(1);
            var item = updateResult.SummaryReportJurisdictions.First();
            item.Key.ShouldBeEqualTo(expected.Key);
            item.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBTotalsBuckets()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // non-admin
            var updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeBTotalsBuckets.ShouldBeFalse(); // depends on isAdmin

            // is admin
            createResult.IsAdmin = true;
            WithAdminPermission(); // current user has to be admin to make an admin

            updateResult = SubcutaneousUsersReactControllerWrapper.Update(createResult);
            updateResult.CanChangeBTotalsBuckets.ShouldBeTrue(); // depends on isAdmin
        }

    }
}