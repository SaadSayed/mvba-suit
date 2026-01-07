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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Create(null));
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<User>().Where(x=>x != CurrentUser));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LoginName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.LoginName = null;

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_LoginName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.LoginName = "";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.LoginName.ShouldBeEqualTo(model.LoginName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LoginName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.LoginName = new string('x', UserMap.LoginNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_FirstName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.FirstName = null;

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_FirstName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.FirstName = "";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_FirstName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.FirstName = new string('x', UserMap.FirstNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FirstName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.FirstName.ShouldBeEqualTo(model.FirstName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LastName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.LastName = null;

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_LastName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.LastName = "";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LastName_is_longer_that_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.LastName = new string('x', UserMap.LastNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LastName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.LastName.ShouldBeEqualTo(model.LastName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Office = null;

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.Office = new KeyAndDescriptionReactModel("", "");

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_invalid_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            model.Office = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 404);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousUsersReactControllerWrapper.Create(model); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Active()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Active.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Office()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var office = IoCUtility.GetInstance<IMediator>().GetOffice(model.Office.Key);
            var expected = new KeyAndDescriptionReactModel(office);
            createResult.Office.Key.ShouldBeEqualTo(expected.Key);
            createResult.Office.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtesyTitle()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // by default there is no courtesy title
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CourtesyTitle.Key.ShouldBeEqualTo(""); 
            createResult.CourtesyTitle.Description.ShouldBeEqualTo("");

            // create with a courtesy title
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)].Identifier;
            var expected = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected));
            model.CourtesyTitle = expected;

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            createResult.CourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_CourtesyTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CourtesyTitle = new KeyAndDescriptionReactModel(new string('x', UserMap.CourtesyTitleMaxLength + 1), "");

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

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
            model.Office = expected;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(officeModel.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Email = model.LoginName + "@mvbalaw.com";

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_Email_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Email = new string('x', UserMap.EmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EfileTexasPassword()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasPassword = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasPassword.ShouldBeEqualTo(model.EFileTexasPassword);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasPassword_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasPassword = new string('x', UserMap.EFileTexasPasswordMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasEmail = model.LoginName + "@mvbalaw.com";

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasEmail.ShouldBeEqualTo(model.EFileTexasEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasEmail = new string('x', UserMap.EFileTexasEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.SignatureEmail = model.LoginName + "@mvbalaw.com";

            // not saved for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.SignatureEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.SignatureEmail.ShouldBeEqualTo(model.SignatureEmail);

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AttorneyId()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // empty for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.AttorneyId.ShouldBeEqualTo("");

            // set for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.AttorneyId.ShouldNotBeNullOrEmpty();
            SubcutaneousAttorneysReactControllerWrapper.Get(createResult.AttorneyId); 
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.SignatureEmail = new string('x', AttorneyMap.SignatureEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasServiceContactEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";

            // not saved for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasServiceContactEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasServiceContactEmail.ShouldBeEqualTo(model.EFileTexasServiceContactEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasServiceContactEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactEmail = new string('x', AttorneyMap.EFileTexasServiceContactEmailMaxLength) + "@mvbalaw.com";

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAttorney()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsAttorney = true;

            // without fields required by Attorney
            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false); // note: user creation succeeded, only attorney creation failed

            Common.SetRequiredFields(model); // start a completely new User
            Common.SetRequiredFieldsForAttorney(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsAttorney.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetAttorney(createResult.Key); // throws if not found
            IoCUtility.GetInstance<IMediator>().GetAttorney(createResult.AttorneyId); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSuitLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsSuitLegalAssistant.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetLegalAssistant(createResult.Key); // throws if not found

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsLitigationLegalAssistant = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsLitigationLegalAssistant.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationAttorney()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsLitigationAttorney = true;

            // not saved for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsLitigationAttorney.ShouldBeFalse();
            
            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcies()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcies = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeBankruptcies.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeFilingStatus()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeFilingStatus = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeFilingStatus.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeLookupData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcyLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcyLookupData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeBankruptcyLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeleteFile()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanDeleteFile = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanDeleteFile.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeactivateCase()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanDeactivateCase = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanDeactivateCase.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanEditAccountTaxes()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanEditAccountTaxes = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanEditAccountTaxes.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanImpersonatePermissions = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanRequestMassMail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanRequestMassMail = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanRequestMassMail.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeOtherUserComments()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeOtherUserComments = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeOtherUserComments.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSendLastAction()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanSendLastAction = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanSendLastAction.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanManageDataloads()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanManageDataloads = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanManageDataloads.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImportHolds()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanImportHolds = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanImportHolds.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSeeOthersEFilingsInTheMasterList()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanSeeOthersEFilingsInTheMasterList = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanSeeOthersEFilingsInTheMasterList.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeTEAData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeTEAData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeTEAData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsAdmin = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Key.ShouldBeEqualTo(User.CreateKey(model.LoginName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MiddleName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.MiddleName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.MiddleName.ShouldBeEqualTo(model.MiddleName);
        }

        [Test]
        [Retry(2)]
        public void Given_MiddleName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model); 
            model.MiddleName = new string('x', UserMap.MiddleNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NameSuffix()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.NameSuffix = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.NameSuffix.ShouldBeEqualTo(model.NameSuffix);
        }

        [Test]
        [Retry(2)]
        public void Given_NameSuffix_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.NameSuffix = new string('x', UserMap.NameSuffixMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Title()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Title = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Title.ShouldBeEqualTo(model.Title);
        }

        [Test]
        [Retry(2)]
        public void Given_Title_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Title = new string('x', UserMap.TitleMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BarNumber()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.BarNumber = Attorneys_React.Common.GetRandomBarNumber();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.BarNumber.ShouldBeEqualTo(model.BarNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_BarNumber_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.BarNumber = new string('x', UserMap.BarNumberMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NotaryExpiration()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var dateTime = new DateTime(2025, 12, 18);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.NotaryExpiration = null;

            // no value is OK
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.NotaryExpiration.ShouldBeEqualTo("");

            // valid date is OK
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);
            model.NotaryExpiration = dateTime.ToString();

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.NotaryExpiration.ShouldBeEqualTo(dateTime.ToIso8601String());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.SignatureName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.SignatureName.ShouldBeEqualTo(model.SignatureName);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.SignatureName = new string('x', UserMap.SignatureNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureFontLetter()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var guid = Guid.NewGuid().ToString().Replace("-","");
            model.SignatureFontLetter = guid.Substring(new Random().Next(guid.Length), 1);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.SignatureFontLetter.ShouldBeEqualTo(model.SignatureFontLetter);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureFontLetter_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.SignatureFontLetter = new string('x', UserMap.SignatureFontLetterMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "123"
            };

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var expected = new ReactPhoneModel
            {
                Number = "5125551212",
                Extension = "123"
            };
            createResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PreferredName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.PreferredName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.PreferredName.ShouldBeEqualTo(model.PreferredName);
        }

        [Test]
        [Retry(2)]
        public void Given_PreferredName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.PreferredName = new string('x', UserMap.PreferredNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Initials()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Initials = Guid.NewGuid().ToString().Substring(0, 3);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Initials.ShouldBeEqualTo(model.Initials);
        }

        [Test]
        [Retry(2)]
        public void Given_Initials_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Initials = new string('x', UserMap.InitialsMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(User.BuildDisplayName(model.FirstName, model.MiddleName, model.LastName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Gender()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // not saved for non-attorneys
            var options = SubcutaneousListsControllerWrapper.GetGenders();
            var selected = options[new Random().Next(options.Count)].Key;
            var expected = new KeyAndDescriptionReactModel(Gender.GetFor(selected));
            model.Gender = expected;
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Gender.Key.ShouldBeEqualTo("");
            createResult.Gender.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.Gender = expected;

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Gender.Key.ShouldBeEqualTo(expected.Key);
            createResult.Gender.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasServiceContactGuid()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            // not saved for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasServiceContactGuid.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasServiceContactGuid.ShouldBeEqualTo(model.EFileTexasServiceContactGuid);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasServiceContactGuid_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);

            // not saved for non-attorneys so no error
            SubcutaneousUsersReactControllerWrapper.Create(model); // success

            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);
            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasGuid()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            FakeEFMClient.WriteAttorneysJson();
            var attorneyList = IoCUtility.GetInstance<FakeEFMClient>().GetAttorneyList(null).Attorneys;

            var efmAttorney = attorneyList.First();

            model.EFileTexasGuid = new KeyAndDescriptionReactModel(efmAttorney.Guid, User.BuildDisplayName(efmAttorney.FirstName, efmAttorney.MiddleName, efmAttorney.LastName));

            // not saved for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasGuid.Key.ShouldBeEqualTo("");
            createResult.EFileTexasGuid.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.EFileTexasGuid.Key.ShouldBeEqualTo(model.EFileTexasGuid.Key);
            createResult.EFileTexasGuid.Description.ShouldBeEqualTo(model.EFileTexasGuid.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Alias()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.Alias.Key.ShouldBeEqualTo("");
            createResult.Alias.Description.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OriginalLoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.OriginalLoginName.ShouldBeEqualTo(model.LoginName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_HasImage()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var fileSystem = IoCUtility.GetInstance<IFileSystemService>();
            var imageDir = Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages");
            fileSystem.CreateDirectory(imageDir);
            fileSystem.Writefile(Path.Combine(imageDir, model.LoginName + ".jpg"), "test");

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.HasImage.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ImagePath()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var fileSystem = IoCUtility.GetInstance<IFileSystemService>();
            var imageDir = Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages");
            fileSystem.CreateDirectory(imageDir);
            fileSystem.Writefile(Path.Combine(imageDir, model.LoginName+".jpg"), "test");

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.ImagePath.ShouldBeEqualTo($"../../Content/UserImages/{model.LoginName}.jpg");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DataloadNotificationJurisdictions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var jurisdiction = TestObjects.AnyJurisdiction;
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            model.DataloadNotificationJurisdictions = new List<KeyAndDescriptionReactModel>
            {
                expected
            };

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.DataloadNotificationJurisdictions.Count.ShouldBeEqualTo(1);
            var item = createResult.DataloadNotificationJurisdictions.First();
            item.Key.ShouldBeEqualTo(expected.Key);
            item.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SummaryReportJurisdictions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var jurisdiction = TestObjects.AnyJurisdiction;
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            model.SummaryReportJurisdictions = new List<KeyAndDescriptionReactModel>
            {
                expected
            };

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.SummaryReportJurisdictions.Count.ShouldBeEqualTo(1);
            var item = createResult.SummaryReportJurisdictions.First();
            item.Key.ShouldBeEqualTo(expected.Key);
            item.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBTotalsBuckets()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // non-admin
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeBTotalsBuckets.ShouldBeFalse(); // depends on isAdmin

            // is admin
            Common.SetRequiredFields(model);
            model.IsAdmin = true;
            WithAdminPermission(); // current user has to be admin to make an admin

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            createResult.CanChangeBTotalsBuckets.ShouldBeTrue(); // depends on isAdmin
        }
    }
}