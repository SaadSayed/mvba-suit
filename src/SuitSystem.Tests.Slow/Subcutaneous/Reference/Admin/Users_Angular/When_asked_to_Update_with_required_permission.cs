using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private UserAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousUsersControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_FirstName__should_return_an_error_alert()
        {
            _saved.FirstName = null;

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LastName__should_return_an_error_alert()
        {
            _saved.LastName = null;

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LoginName__should_NOT_return_an_error_alert_and_should_not_update_the_model()
        {
            _saved.LoginName = null;
            // loginName changes are ignored on updates
            var notUpdated = SubcutaneousUsersControllerWrapper.Update(_saved); // successful save
            notUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Office__should_return_an_error_alert()
        {
            _saved.Office = null;

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_FirstName_is_changed__should_populate_the_model()
        {
            _saved.FirstName = "am";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.FirstName.ShouldBeEqualTo(_saved.FirstName);
        }

        [Test][Retry(2)]
        public void Given_LastName_is_changed__should_populate_the_model()
        {
            _saved.LastName = "am";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.LastName.ShouldBeEqualTo(_saved.LastName);
        }

        [Test][Retry(2)]
        public void Given_PreferredName_is_changed_is_changed__should_populate_the_model()
        {
            _saved.PreferredName = "bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.PreferredName.ShouldNotBeNull();
            updated.PreferredName.ShouldBeEqualTo(_saved.PreferredName);
        }

        [Test][Retry(2)]
        public void Given_Title_is_changed_is_changed__should_populate_the_model()
        {
            _saved.Title = "bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.Title.ShouldNotBeNull();
            updated.Title.ShouldBeEqualTo(_saved.Title);
        }

        [Test][Retry(2)]
        public void Given_CourtesyTitle_is_changed__should_populate_the_model()
        {
            _saved.CourtesyTitle = new SemanticDropDownListModel
            {
                SelectedValue = GetCourtesyTitleTypesDropDownList.GetItem(CourtesyTitleType.Mrs)
            };

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CourtesyTitle.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.CourtesyTitle.SelectedValue?.Key.ShouldBeEqualTo(_saved.CourtesyTitle.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_MiddleName_is_changed__should_populate_the_model()
        {
            _saved.MiddleName = "bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.MiddleName.ShouldNotBeNull();
            updated.MiddleName.ShouldBeEqualTo(_saved.MiddleName);
        }

        [Test][Retry(2)]
        public void Given_NameSuffix_is_changed__should_populate_the_model()
        {
            _saved.NameSuffix = "bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.NameSuffix.ShouldNotBeNull();
            updated.NameSuffix.ShouldBeEqualTo(_saved.NameSuffix);
        }

        [Test][Retry(2)]
        public void Given_Initials_is_changed__should_populate_the_model()
        {
            _saved.Initials = "bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.Initials.ShouldNotBeNull();
            updated.Initials.ShouldBeEqualTo(_saved.Initials);
        }

        [Test][Retry(2)]
        public void Given_NotaryExpiration_is_changed__should_populate_the_model()
        {
            _saved.NotaryExpiration = new DateTime(2022, 10, 6);

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.NotaryExpiration.ShouldNotBeNull();
            updated.NotaryExpiration.ShouldBeEqualTo(_saved.NotaryExpiration);
        }

        [Test][Retry(2)]
        public void Given_Phone_is_changed__should_populate_the_model()
        {
            _saved.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.Phone.ShouldNotBeNull();
            updated.Phone.ShouldBeEqualToPhone(_saved.Phone);
        }

        [Test][Retry(2)]
        public void Given_Email_is_changed__should_populate_the_model()
        {
            _saved.Email = "a@b.com";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.Email.ShouldNotBeNull();
            updated.Email.ShouldBeEqualTo(_saved.Email);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasEmail_is_changed__should_populate_the_model()
        {
            _saved.EFileTexasEmail = "a@b.com";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasEmail.ShouldNotBeNull();
            updated.EFileTexasEmail.ShouldBeEqualTo(_saved.EFileTexasEmail);
        }


        [Test][Retry(2)]
        public void Given_IsAttorney_is_set_without_required_attorney_fields__should_get_error_from_save()
        {
            _saved.IsAttorney = true;

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasPassword_is_changed__should_populate_the_model()
        {
            _saved.EFileTexasPassword = "secret";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasPassword.ShouldNotBeNull();
            updated.EFileTexasPassword.ShouldBeEqualTo(_saved.EFileTexasPassword);
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_is_set_with_required_attorney_fields__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.IsAttorney.ShouldBeEqualTo(true);
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_with_required_attorney_fields_and_BarNumber_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.BarNumber = "7777777";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.BarNumber.ShouldNotBeNull();
            updated.BarNumber.ShouldBeEqualTo(_saved.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_with_required_attorney_fields_and_Gender_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.Gender.SelectedValue = GetGenderDropDownList.GetItem(Gender.Female);

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.Gender.ShouldNotBeNull();
            updated.Gender.SelectedValue?.Key.ShouldBeEqualTo(_saved.Gender.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_SignatureName_is_changed__should_populate_the_model()
        {
            _saved.SignatureName = "Bob";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.SignatureName.ShouldNotBeNull();
            updated.SignatureName.ShouldBeEqualTo(_saved.SignatureName);
        }

        [Test][Retry(2)]
        public void Given_SignatureFontLetter_is_changed__should_populate_the_model()
        {
            _saved.SignatureFontLetter = "7";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.SignatureFontLetter.ShouldNotBeNull();
            updated.SignatureFontLetter.ShouldBeEqualTo(_saved.SignatureFontLetter);
        }

        [Test][Retry(2)]
        public void Given_IsLitigationAttorney_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.IsLitigationAttorney = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_with_required_attorney_fields_and_SignatureEmail_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.SignatureEmail = "bob@mvba.com";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.SignatureEmail.ShouldNotBeNull();
            updated.SignatureEmail.ShouldBeEqualTo(_saved.SignatureEmail);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactEmail_is_changed_and_NOT_IsAttorney__should_NOT_populate_the_model()
        {
            _saved.EFileTexasServiceContactEmail = "bob@mvba.com";
            _saved.IsAttorney = false;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactEmail.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_with_required_attorney_fields_and_EFileTexasServiceContactEmail_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.EFileTexasServiceContactEmail = "bob@mvba.com";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactEmail.ShouldNotBeNull();
            updated.EFileTexasServiceContactEmail.ShouldBeEqualTo(_saved.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasServiceContactGuid_is_changed_and_NOT_IsAttorney__should_NOT_populate_the_model()
        {
            _saved.EFileTexasServiceContactGuid = "bob@mvba";
            _saved.IsAttorney = false;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactGuid.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_IsAttorney_with_required_attorney_fields_and_EFileTexasServiceContactGuid_is_changed__should_populate_the_model()
        {
            Attorneys_Angular.Common.SetRequiredAttorneyFields(_saved);
            _saved.EFileTexasServiceContactGuid = "bob@mvba";

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.EFileTexasServiceContactGuid.ShouldNotBeNull();
            updated.EFileTexasServiceContactGuid.ShouldBeEqualTo(_saved.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_IsSuitLegalAssistant_is_changed__should_populate_the_model()
        {
            _saved.IsSuitLegalAssistant = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.IsSuitLegalAssistant.ShouldBeEqualTo(true);
        }

        [Test][Retry(2)]
        public void Given_IsLitigationLegalAssistant_is_changed__should_populate_the_model()
        {
            _saved.IsLitigationLegalAssistant = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.IsLitigationLegalAssistant.ShouldBeEqualTo(_saved.IsLitigationLegalAssistant);
        }

        [Test][Retry(2)]
        public void Given_CanChangeBankruptcies_is_changed__should_populate_the_model()
        {
            _saved.CanChangeBankruptcies = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeBankruptcies.ShouldBeEqualTo(_saved.CanChangeBankruptcies);
        }

        [Test][Retry(2)]
        public void Given_CanChangeLookupData_is_changed__should_populate_the_model()
        {
            _saved.CanChangeLookupData = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeLookupData.ShouldBeEqualTo(_saved.CanChangeLookupData);
        }

        [Test][Retry(2)]
        public void Given_CanChangeBankruptcyLookupData_is_changed__should_populate_the_model()
        {
            _saved.CanChangeBankruptcyLookupData = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeBankruptcyLookupData.ShouldBeEqualTo(_saved.CanChangeBankruptcyLookupData);
        }

        [Test][Retry(2)]
        public void Given_CanDeactivateCase_is_changed__should_populate_the_model()
        {
            _saved.CanDeactivateCase = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanDeactivateCase.ShouldBeEqualTo(_saved.CanDeactivateCase);
        }

        [Test][Retry(2)]
        public void Given_CanDeleteFile_is_changed__should_populate_the_model()
        {
            _saved.CanDeleteFile = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanDeleteFile.ShouldBeEqualTo(_saved.CanDeleteFile);
        }

        [Test][Retry(2)]
        public void Given_CanChangeFilingStatus_is_changed__should_populate_the_model()
        {
            _saved.CanChangeFilingStatus = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeFilingStatus.ShouldBeEqualTo(_saved.CanChangeFilingStatus);
        }

        [Test][Retry(2)]
        public void Given_CanChangeTEAData_is_changed__should_populate_the_model()
        {
            _saved.CanChangeTEAData = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeTEAData.ShouldBeEqualTo(_saved.CanChangeTEAData);
        }

        [Test][Retry(2)]
        public void Given_CanRequestMassMail_is_changed__should_populate_the_model()
        {
            _saved.CanRequestMassMail = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanRequestMassMail.ShouldBeEqualTo(_saved.CanRequestMassMail);
        }

        [Test][Retry(2)]
        public void Given_CanManageDataloads_is_changed__should_populate_the_model()
        {
            _saved.CanManageDataloads = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanManageDataloads.ShouldBeEqualTo(_saved.CanManageDataloads);
        }

        [Test][Retry(2)]
        public void Given_CanImportHolds_is_changed__should_populate_the_model()
        {
            _saved.CanImportHolds = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanImportHolds.ShouldBeEqualTo(_saved.CanImportHolds);
        }

        [Test][Retry(2)]
        public void Given_CanChangeOtherUserComments_is_changed__should_populate_the_model()
        {
            _saved.CanChangeOtherUserComments = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanChangeOtherUserComments.ShouldBeEqualTo(_saved.CanChangeOtherUserComments);
        }

        [Test][Retry(2)]
        public void Given_CanSendLastAction_is_changed__should_populate_the_model()
        {
            _saved.CanSendLastAction = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanSendLastAction.ShouldBeEqualTo(_saved.CanSendLastAction);
        }

        [Test][Retry(2)]
        public void Given_CanSeeOthersEFilingsInTheMasterList_is_changed__should_populate_the_model()
        {
            _saved.CanSeeOthersEFilingsInTheMasterList = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(_saved.CanSeeOthersEFilingsInTheMasterList);
        }

        [Test][Retry(2)]
        public void Given_CanEditAccountTaxes_is_changed__should_populate_the_model()
        {
            _saved.CanEditAccountTaxes = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanEditAccountTaxes.ShouldBeEqualTo(_saved.CanEditAccountTaxes);
        }

        [Test][Retry(2)]
        public void Given_CanImpersonatePermissions_is_changed__should_populate_the_model()
        {
            _saved.CanImpersonatePermissions = true;

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.CanImpersonatePermissions.ShouldBeEqualTo(_saved.CanImpersonatePermissions);
        }

        [Test][Retry(2)]
        public void Given_IsAdmin_is_set_and_current_user_IsAdmin__should_populate_the_model()
        {
            _saved.IsAdmin = true;
            var currentUser = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Mediator.CurrentUser();
#pragma warning disable CS0618
            currentUser.IsAdmin = true;
#pragma warning restore CS0618

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.IsAdmin.ShouldBeEqualTo(true);
        }

        [Test][Retry(2)]
        public void Given_DataloadNotificationJurisdictions_is_changed__should_populate_the_model()
        {
            var jurisdiction =TestObjects.AnyJurisdiction;
            _saved.DataloadNotificationJurisdictions = new MultiSelectModel
            {
                SelectedValues = new[]
                {
                    GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
                }
            };

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.DataloadNotificationJurisdictions.SelectedValues.Count.ShouldBeEqualTo(1);
            updated.DataloadNotificationJurisdictions.SelectedValues.Single().Key.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_SummaryReportJurisdictions_is_changed__should_populate_the_model()
        {
            var jurisdiction =TestObjects.AnyJurisdiction;
            _saved.SummaryReportJurisdictions = new MultiSelectModel
            {
                SelectedValues = new[]
                {
                    GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
                }
            };

            var updated = SubcutaneousUsersControllerWrapper.Update(_saved);
            updated.SummaryReportJurisdictions.SelectedValues.Count.ShouldBeEqualTo(1);
            updated.SummaryReportJurisdictions.SelectedValues.Single().Key.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_FirstName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.FirstName = new string('x', UserMap.FirstNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_LastName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.LastName = new string('x', UserMap.LastNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Initials_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.Initials = new string('x', UserMap.InitialsMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_MiddleName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.MiddleName = new string('x', UserMap.MiddleNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_PreferredName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.PreferredName = new string('x', UserMap.PreferredNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasEmail_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.EFileTexasEmail = new string('x', UserMap.EFileTexasEmailMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_NameSuffix_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.NameSuffix = new string('x', UserMap.NameSuffixMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Title_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.Title = new string('x', UserMap.TitleMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_BarNumber_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.BarNumber = new string('x', UserMap.BarNumberMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasPassword_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.EFileTexasPassword = new string('x', UserMap.EFileTexasPasswordMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Email_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.Email = new string('x', UserMap.EmailMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SignatureName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.SignatureName = new string('x', UserMap.SignatureNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SignatureFontLetter_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);

            _saved.SignatureFontLetter = new string('x', UserMap.SignatureFontLetterMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Update(_saved, expectSuccess: false);
        }
    }
}