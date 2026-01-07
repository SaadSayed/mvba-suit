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
    public class When_asked_to_Clone_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousUsersReactControllerWrapper.Clone(model, expectSuccess:false, expectedStatusCode: 422);
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.LoginName.ShouldBeEqualTo(createResult.LoginName);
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

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_FirstName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.FirstName = "";

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_FirstName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.FirstName = new string('x', UserMap.FirstNameMaxLength + 1);

            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FirstName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.FirstName.ShouldBeEqualTo(createResult.FirstName);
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

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_LastName__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LastName = "";

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_LastName_is_longer_that_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LastName = new string('x', UserMap.LastNameMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LastName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.LastName.ShouldBeEqualTo(createResult.LastName);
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

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Office = new KeyAndDescriptionReactModel("", "");

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_invalid_Office__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Office = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Active()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Active.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Office()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            var office = IoCUtility.GetInstance<IMediator>().GetOffice(model.Office.Key);
            var expected = new KeyAndDescriptionReactModel(office);
            cloneResult.Office.Key.ShouldBeEqualTo(expected.Key);
            cloneResult.Office.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtesyTitle()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // by default there is no courtesy title
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CourtesyTitle.Key.ShouldBeEqualTo("");
            cloneResult.CourtesyTitle.Description.ShouldBeEqualTo("");

            // create with a courtesy title
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)].Identifier;
            var expected = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected));
            createResult.CourtesyTitle = expected;

            createResult.LoginName += "clone";
            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            cloneResult.CourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_CourtesyTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CourtesyTitle = new KeyAndDescriptionReactModel(new string('x', UserMap.CourtesyTitleMaxLength + 1), "");

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Address.ShouldBeEqualToAddress(officeModel.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Email = model.LoginName + "@mvbalaw.com";

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test]
        [Retry(2)]
        public void Given_Email_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Email = new string('x', UserMap.EmailMaxLength) + "@mvbalaw.com";

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EfileTexasPassword()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasPassword = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasPassword.ShouldBeEqualTo(createResult.EFileTexasPassword);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasPassword_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasPassword = new string('x', UserMap.EFileTexasPasswordMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasEmail = model.LoginName + "@mvbalaw.com";

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasEmail.ShouldBeEqualTo(createResult.EFileTexasEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasEmail_is_longer_than_maximum__should_return_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasEmail = new string('x', UserMap.EFileTexasEmailMaxLength) + "@mvbalaw.com";

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.SignatureEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";

            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.SignatureEmail.ShouldBeEqualTo(createResult.SignatureEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AttorneyId()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            // empty for non-attorneys
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.AttorneyId.ShouldBeEqualTo("");

            // set for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";
            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.AttorneyId.ShouldNotBeNullOrEmpty();
            SubcutaneousAttorneysReactControllerWrapper.Get(cloneResult.AttorneyId);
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

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasServiceContactEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";
            createResult.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";
            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasServiceContactEmail.ShouldBeEqualTo(createResult.EFileTexasServiceContactEmail);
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

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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
            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false); // note: user creation succeeded, only attorney creation failed

            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";

            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsAttorney.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetAttorney(cloneResult.Key); // throws if not found
            IoCUtility.GetInstance<IMediator>().GetAttorney(cloneResult.AttorneyId); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSuitLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            Common.SetRequiredFieldsForLegalAssistant(createResult);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsSuitLegalAssistant.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetLegalAssistant(cloneResult.Key); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsLitigationLegalAssistant = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsLitigationLegalAssistant.ShouldBeTrue();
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsLitigationAttorney.ShouldBeFalse();

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.IsLitigationAttorney = true;

            createResult.LoginName += "clone";

            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcies()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeBankruptcies = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeBankruptcies.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeFilingStatus()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeFilingStatus = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeFilingStatus.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeLookupData = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcyLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeBankruptcyLookupData = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeBankruptcyLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeleteFile()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanDeleteFile = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanDeleteFile.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeactivateCase()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanDeactivateCase = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanDeactivateCase.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanEditAccountTaxes()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanEditAccountTaxes = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanEditAccountTaxes.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanImpersonatePermissions = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanRequestMassMail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanRequestMassMail = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanRequestMassMail.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeOtherUserComments()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeOtherUserComments = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeOtherUserComments.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSendLastAction()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanSendLastAction = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanSendLastAction.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanManageDataloads()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanManageDataloads = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanManageDataloads.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImportHolds()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanImportHolds = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanImportHolds.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSeeOthersEFilingsInTheMasterList()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanSeeOthersEFilingsInTheMasterList = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanSeeOthersEFilingsInTheMasterList.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeTEAData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.CanChangeTEAData = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeTEAData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.IsAdmin = true;

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Key.ShouldBeEqualTo(User.CreateKey(createResult.LoginName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MiddleName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.MiddleName = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.MiddleName.ShouldBeEqualTo(createResult.MiddleName);
        }

        [Test]
        [Retry(2)]
        public void Given_MiddleName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.MiddleName = new string('x', UserMap.MiddleNameMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NameSuffix()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.NameSuffix = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.NameSuffix.ShouldBeEqualTo(createResult.NameSuffix);
        }

        [Test]
        [Retry(2)]
        public void Given_NameSuffix_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.NameSuffix = new string('x', UserMap.NameSuffixMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Title()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Title = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Title.ShouldBeEqualTo(createResult.Title);
        }

        [Test]
        [Retry(2)]
        public void Given_Title_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Title = new string('x', UserMap.TitleMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BarNumber()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.BarNumber = Attorneys_React.Common.GetRandomBarNumber();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.BarNumber.ShouldBeEqualTo(createResult.BarNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_BarNumber_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.BarNumber = new string('x', UserMap.BarNumberMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.NotaryExpiration.ShouldBeEqualTo("");

            // valid date is OK
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);
            createResult.NotaryExpiration = dateTime.ToString();

            createResult.LoginName += "clone";
            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.NotaryExpiration.ShouldBeEqualTo(dateTime.ToIso8601String());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureName = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.SignatureName.ShouldBeEqualTo(createResult.SignatureName);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureName = new string('x', UserMap.SignatureNameMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.SignatureFontLetter.ShouldBeEqualTo(createResult.SignatureFontLetter);
        }

        [Test]
        [Retry(2)]
        public void Given_SignatureFontLetter_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.SignatureFontLetter = new string('x', UserMap.SignatureFontLetterMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            var expected = new ReactPhoneModel
            {
                Number = "5125551212",
                Extension = "123"
            };
            cloneResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PreferredName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.PreferredName = Guid.NewGuid().ToString();

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.PreferredName.ShouldBeEqualTo(createResult.PreferredName);
        }

        [Test]
        [Retry(2)]
        public void Given_PreferredName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.PreferredName = new string('x', UserMap.PreferredNameMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Initials()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Initials = Guid.NewGuid().ToString().Substring(0, 3);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Initials.ShouldBeEqualTo(createResult.Initials);
        }

        [Test]
        [Retry(2)]
        public void Given_Initials_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.Initials = new string('x', UserMap.InitialsMaxLength + 1);

            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Name.ShouldBeEqualTo(User.BuildDisplayName(createResult.FirstName, createResult.MiddleName, createResult.LastName));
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Gender.Key.ShouldBeEqualTo("");
            cloneResult.Gender.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";
            createResult.Gender = expected;

            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Gender.Key.ShouldBeEqualTo(expected.Key);
            cloneResult.Gender.Description.ShouldBeEqualTo(expected.Description);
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasServiceContactGuid.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";
            createResult.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();
            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasServiceContactGuid.ShouldBeEqualTo(createResult.EFileTexasServiceContactGuid);
        }

        [Test]
        [Retry(2)]
        public void Given_EFileTexasServiceContactGuid_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);
            createResult.LoginName += "clone";

            // not saved for non-attorneys so no error
            createResult.LoginName += "clone";
            SubcutaneousUsersReactControllerWrapper.Clone(createResult); // success

            Common.SetRequiredFieldsForAttorney(createResult);
            createResult.EFileTexasServiceContactGuid = new string('x', AttorneyMap.EFileTexasServiceContactGuidMaxLength + 1);
            SubcutaneousUsersReactControllerWrapper.Clone(createResult, expectSuccess: false);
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasGuid.Key.ShouldBeEqualTo("");
            cloneResult.EFileTexasGuid.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model); // create all new
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            Common.SetRequiredFieldsForAttorney(createResult);

            createResult.LoginName += "clone";

            cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.EFileTexasGuid.Key.ShouldBeEqualTo(createResult.EFileTexasGuid.Key);
            cloneResult.EFileTexasGuid.Description.ShouldBeEqualTo(createResult.EFileTexasGuid.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Alias()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.Alias.Key.ShouldBeEqualTo("");
            cloneResult.Alias.Description.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OriginalLoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.OriginalLoginName.ShouldBeEqualTo(createResult.LoginName);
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
            createResult.LoginName += "clone";
            fileSystem.Writefile(Path.Combine(imageDir, createResult.LoginName + ".jpg"), "test");

            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.HasImage.ShouldBeTrue();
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

            createResult.LoginName += "clone";
            fileSystem.Writefile(Path.Combine(imageDir, createResult.LoginName + ".jpg"), "test");
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.ImagePath.ShouldBeEqualTo($"../../Content/UserImages/{createResult.LoginName}.jpg");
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

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.DataloadNotificationJurisdictions.Count.ShouldBeEqualTo(1);
            var item = cloneResult.DataloadNotificationJurisdictions.First();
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

            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.SummaryReportJurisdictions.Count.ShouldBeEqualTo(1);
            var item = cloneResult.SummaryReportJurisdictions.First();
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
            createResult.LoginName += "clone";
            var cloneResult = SubcutaneousUsersReactControllerWrapper.Clone(createResult);
            cloneResult.CanChangeBTotalsBuckets.ShouldBeFalse(); // depends on isAdmin

            // is admin
            cloneResult.IsAdmin = true;
            cloneResult.LoginName += "2";
            WithAdminPermission(); // current user has to be admin to make an admin

            cloneResult = SubcutaneousUsersReactControllerWrapper.Update(cloneResult);
            cloneResult.CanChangeBTotalsBuckets.ShouldBeTrue(); // depends on isAdmin
        }

    }
}