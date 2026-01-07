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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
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
            SubcutaneousUsersReactControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);

            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.LoginName.ShouldBeEqualTo(model.LoginName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FirstName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.FirstName.ShouldBeEqualTo(model.FirstName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LastName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.LastName.ShouldBeEqualTo(model.LastName);
        }

        [Test]
        [Retry(2)]
        public void Given_item_exists__should_return_a_success_alert()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            SubcutaneousUsersReactControllerWrapper.Get(getResult.Id); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Active()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Active.ShouldBeTrue();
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

            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Office.Key.ShouldBeEqualTo(expected.Key);
            getResult.Office.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtesyTitle()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // by default there is no courtesy title
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CourtesyTitle.Key.ShouldBeEqualTo("");
            getResult.CourtesyTitle.Description.ShouldBeEqualTo("");

            // create with a courtesy title
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)].Identifier;
            var expected = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected));
            model.CourtesyTitle = expected;

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            getResult.CourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(officeModel.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Email = model.LoginName + "@mvbalaw.com";

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EfileTexasPassword()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasPassword = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasPassword.ShouldBeEqualTo(model.EFileTexasPassword);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFileTexasEmail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.EFileTexasEmail = model.LoginName + "@mvbalaw.com";

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasEmail.ShouldBeEqualTo(model.EFileTexasEmail);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.SignatureEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.SignatureEmail.ShouldBeEqualTo(model.SignatureEmail);

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AttorneyId()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // empty for non-attorneys
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.AttorneyId.ShouldBeEqualTo("");

            // set for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.AttorneyId.ShouldNotBeNullOrEmpty();
            SubcutaneousAttorneysReactControllerWrapper.Get(getResult.AttorneyId);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasServiceContactEmail.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactEmail = model.LoginName + "@mvbalaw.com";
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasServiceContactEmail.ShouldBeEqualTo(model.EFileTexasServiceContactEmail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAttorney()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsAttorney = true;

            // without fields required by Attorney
            SubcutaneousUsersReactControllerWrapper.Create(model, expectSuccess: false); // note: user creation succeeded, only attorney creation failed

            Common.SetRequiredFields(model); // start a completely new User
            Common.SetRequiredFieldsForAttorney(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsAttorney.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetAttorney(getResult.Key); // throws if not found
            IoCUtility.GetInstance<IMediator>().GetAttorney(getResult.AttorneyId); // throws if not found
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSuitLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsSuitLegalAssistant.ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().GetLegalAssistant(getResult.Key); // throws if not found

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationLegalAssistant()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsLitigationLegalAssistant = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsLitigationLegalAssistant.ShouldBeTrue();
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsLitigationAttorney.ShouldBeFalse();

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcies()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcies = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeBankruptcies.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeFilingStatus()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeFilingStatus = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeFilingStatus.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeLookupData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBankruptcyLookupData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcyLookupData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeBankruptcyLookupData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeBTotalsBuckets()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            // non-admin
            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeBTotalsBuckets.ShouldBeFalse(); // depends on isAdmin

            // is admin
            Common.SetRequiredFields(model);
            model.IsAdmin = true;
            WithAdminPermission(); // current user has to be admin to make an admin

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeBTotalsBuckets.ShouldBeTrue(); // depends on isAdmin
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeleteFile()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanDeleteFile = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanDeleteFile.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDeactivateCase()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanDeactivateCase = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanDeactivateCase.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanEditAccountTaxes()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanEditAccountTaxes = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanEditAccountTaxes.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanImpersonatePermissions = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanRequestMassMail()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanRequestMassMail = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanRequestMassMail.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeOtherUserComments()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeOtherUserComments = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeOtherUserComments.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSendLastAction()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanSendLastAction = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanSendLastAction.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanManageDataloads()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanManageDataloads = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanManageDataloads.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImportHolds()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanImportHolds = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanImportHolds.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanSeeOthersEFilingsInTheMasterList()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanSeeOthersEFilingsInTheMasterList = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanSeeOthersEFilingsInTheMasterList.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanChangeTEAData()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.CanChangeTEAData = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.CanChangeTEAData.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.IsAdmin = true;

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Key.ShouldBeEqualTo(User.CreateKey(model.LoginName));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MiddleName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.MiddleName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.MiddleName.ShouldBeEqualTo(model.MiddleName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NameSuffix()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.NameSuffix = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.NameSuffix.ShouldBeEqualTo(model.NameSuffix);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Title()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Title = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Title.ShouldBeEqualTo(model.Title);
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BarNumber()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.BarNumber = Attorneys_React.Common.GetRandomBarNumber();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.BarNumber.ShouldBeEqualTo(model.BarNumber);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.NotaryExpiration.ShouldBeEqualTo("");

            // valid date is OK
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForLegalAssistant(model);
            model.NotaryExpiration = dateTime.ToString();

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.NotaryExpiration.ShouldBeEqualTo(dateTime.ToIso8601String());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.SignatureName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.SignatureName.ShouldBeEqualTo(model.SignatureName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SignatureFontLetter()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            model.SignatureFontLetter = guid.Substring(new Random().Next(guid.Length), 1);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.SignatureFontLetter.ShouldBeEqualTo(model.SignatureFontLetter);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            var expected = new ReactPhoneModel
            {
                Number = "5125551212",
                Extension = "123"
            };
            getResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PreferredName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.PreferredName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.PreferredName.ShouldBeEqualTo(model.PreferredName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Initials()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);
            model.Initials = Guid.NewGuid().ToString().Substring(0, 3);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Initials.ShouldBeEqualTo(model.Initials);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(User.BuildDisplayName(model.FirstName, model.MiddleName, model.LastName));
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Gender.Key.ShouldBeEqualTo("");
            getResult.Gender.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.Gender = expected;

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Gender.Key.ShouldBeEqualTo(expected.Key);
            getResult.Gender.Description.ShouldBeEqualTo(expected.Description);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasServiceContactGuid.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);
            model.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();
            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasServiceContactGuid.ShouldBeEqualTo(model.EFileTexasServiceContactGuid);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasGuid.Key.ShouldBeEqualTo("");
            getResult.EFileTexasGuid.Description.ShouldBeEqualTo("");

            // saved for attorneys
            Common.SetRequiredFields(model);
            Common.SetRequiredFieldsForAttorney(model);

            createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.EFileTexasGuid.Key.ShouldBeEqualTo(model.EFileTexasGuid.Key);
            getResult.EFileTexasGuid.Description.ShouldBeEqualTo(model.EFileTexasGuid.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Alias()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.Alias.Key.ShouldBeEqualTo("");
            getResult.Alias.Description.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OriginalLoginName()
        {
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.OriginalLoginName.ShouldBeEqualTo(model.LoginName);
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.HasImage.ShouldBeTrue();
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
            fileSystem.Writefile(Path.Combine(imageDir, model.LoginName + ".jpg"), "test");

            var createResult = SubcutaneousUsersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.ImagePath.ShouldBeEqualTo($"../../Content/UserImages/{model.LoginName}.jpg");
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.DataloadNotificationJurisdictions.Count.ShouldBeEqualTo(1);
            var item = getResult.DataloadNotificationJurisdictions.First();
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
            var getResult = SubcutaneousUsersReactControllerWrapper.Get(createResult.Id);
            getResult.SummaryReportJurisdictions.Count.ShouldBeEqualTo(1);
            var item = getResult.SummaryReportJurisdictions.First();
            item.Key.ShouldBeEqualTo(expected.Key);
            item.Description.ShouldBeEqualTo(expected.Description);
        }

    }
}