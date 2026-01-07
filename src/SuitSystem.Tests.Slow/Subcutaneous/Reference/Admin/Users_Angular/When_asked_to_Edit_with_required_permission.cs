using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(model);

            var saved = SubcutaneousUsersControllerWrapper.Edit(saveResult.Id);
            saved.FirstName.ShouldNotBeNull();
            saved.FirstName.ShouldBeEqualTo(model.FirstName);
            saved.LastName.ShouldNotBeNull();
            saved.LastName.ShouldBeEqualTo(model.LastName);
            saved.LoginName.ShouldNotBeNull();
            saved.LoginName.ShouldBeEqualTo(model.LoginName);
            saved.Office.ShouldNotBeNull();
            saved.Office.SelectedValue?.Key.ShouldBeEqualTo(model.Office.SelectedValue?.Key);

            var office =TestObjects.AnyOffice;
            saved.Address.ShouldNotBeNull();
            saved.Address.Street.ShouldBeEqualTo(office.MailingAddress.Street);
            saved.Address.City.ShouldBeEqualTo(office.MailingAddress.City);
            // ReSharper disable once PossibleNullReferenceException
            saved.Address.State.SelectedValue?.Key.ShouldBeEqualTo(office.MailingAddress.State.Key);
            saved.Address.ZipCode.ShouldBeEqualTo(office.MailingAddress.ZipCode);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_PreferredName__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PreferredName = "bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.PreferredName.ShouldNotBeNull();
            saved.PreferredName.ShouldBeEqualTo(model.PreferredName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Title__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Title = "bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.Title.ShouldNotBeNull();
            saved.Title.ShouldBeEqualTo(model.Title);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CourtesyTitle__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CourtesyTitle = new SemanticDropDownListModel
            {
                SelectedValue = GetCourtesyTitleTypesDropDownList.GetItem(CourtesyTitleType.Mrs)
            };

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CourtesyTitle.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            saved.CourtesyTitle.SelectedValue?.Key.ShouldBeEqualTo(model.CourtesyTitle.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_MiddleName__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.MiddleName = "bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.MiddleName.ShouldNotBeNull();
            saved.MiddleName.ShouldBeEqualTo(model.MiddleName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_NameSuffix__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.NameSuffix = "bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.NameSuffix.ShouldNotBeNull();
            saved.NameSuffix.ShouldBeEqualTo(model.NameSuffix);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Initials__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Initials = "bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.Initials.ShouldNotBeNull();
            saved.Initials.ShouldBeEqualTo(model.Initials);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_NotaryExpiration__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.NotaryExpiration = new DateTime(2022, 10, 6);

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.NotaryExpiration.ShouldNotBeNull();
            saved.NotaryExpiration.ShouldBeEqualTo(model.NotaryExpiration);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Phone__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Phone = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.Phone.ShouldNotBeNull();
            saved.Phone.ShouldBeEqualToPhone(model.Phone);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Email__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Email = "a@b.com";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.Email.ShouldNotBeNull();
            saved.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasEmail__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.EFileTexasEmail = "a@b.com";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasEmail.ShouldNotBeNull();
            saved.EFileTexasEmail.ShouldBeEqualTo(model.EFileTexasEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_IsAttorney_without_required_attorney_fields__should_get_error_from_save()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsAttorney = true;

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasPassword__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.EFileTexasPassword = "secret";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasPassword.ShouldNotBeNull();
            saved.EFileTexasPassword.ShouldBeEqualTo(model.EFileTexasPassword);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.IsAttorney.ShouldBeEqualTo(true);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_BarNumber__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.BarNumber = Attorneys_Angular.Common.GetRandomBarNumber();

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.BarNumber.ShouldNotBeNull();
            saved.BarNumber.ShouldBeEqualTo(model.BarNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_Gender__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.Gender = new SemanticDropDownListModel
            {
                SelectedValue = GetGenderDropDownList.GetItem(Gender.Female)
            };

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.Gender.ShouldNotBeNull();
            saved.Gender.SelectedValue?.Key.ShouldBeEqualTo(model.Gender.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_IsLitigationAttorney__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.IsLitigationAttorney = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.IsLitigationAttorney.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_SignatureName__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.SignatureName = "Bob";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.SignatureName.ShouldNotBeNull();
            saved.SignatureName.ShouldBeEqualTo(model.SignatureName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_SignatureFontLetter__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.SignatureFontLetter = "7";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.SignatureFontLetter.ShouldNotBeNull();
            saved.SignatureFontLetter.ShouldBeEqualTo(model.SignatureFontLetter);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_SignatureEmail__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.SignatureEmail = "bob@mvba.com";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.SignatureEmail.ShouldNotBeNull();
            saved.SignatureEmail.ShouldBeEqualTo(model.SignatureEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasServiceContactEmail_and_NOT_IsAttorney__should_NOT_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.EFileTexasServiceContactEmail = "bob@mvba.com";
            model.IsAttorney = false;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasServiceContactEmail.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_EFileTexasServiceContactEmail__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.EFileTexasServiceContactEmail = "bob@mvba.com";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasServiceContactEmail.ShouldNotBeNull();
            saved.EFileTexasServiceContactEmail.ShouldBeEqualTo(model.EFileTexasServiceContactEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasServiceContactGuid_and_NOT_IsAttorney__should_NOT_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.EFileTexasServiceContactGuid = "bob@mvba";
            model.IsAttorney = false;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasServiceContactGuid.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsAttorney_with_required_attorney_fields_and_EFileTexasServiceContactGuid__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            Attorneys_Angular.Common.SetRequiredAttorneyFields(model);
            model.EFileTexasServiceContactGuid = "bob@mvba";

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.EFileTexasServiceContactGuid.ShouldNotBeNull();
            saved.EFileTexasServiceContactGuid.ShouldBeEqualTo(model.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsSuitLegalAssistant__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsSuitLegalAssistant = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.IsSuitLegalAssistant.ShouldBeEqualTo(true);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsLitigationLegalAssistant__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsLitigationLegalAssistant = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.IsLitigationLegalAssistant.ShouldBeEqualTo(model.IsLitigationLegalAssistant);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeBankruptcies__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcies = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeBankruptcies.ShouldBeEqualTo(model.CanChangeBankruptcies);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeLookupData__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeLookupData = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeLookupData.ShouldBeEqualTo(model.CanChangeLookupData);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeBankruptcyLookupData__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeBankruptcyLookupData = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeBankruptcyLookupData.ShouldBeEqualTo(model.CanChangeBankruptcyLookupData);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanDeactivateCase__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanDeactivateCase = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanDeactivateCase.ShouldBeEqualTo(model.CanDeactivateCase);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanDeleteFile__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanDeleteFile = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanDeleteFile.ShouldBeEqualTo(model.CanDeleteFile);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeFilingStatus__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeFilingStatus = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeFilingStatus.ShouldBeEqualTo(model.CanChangeFilingStatus);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeTEAData__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeTEAData = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeTEAData.ShouldBeEqualTo(model.CanChangeTEAData);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanRequestMassMail__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanRequestMassMail = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanRequestMassMail.ShouldBeEqualTo(model.CanRequestMassMail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanManageDataloads__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanManageDataloads = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanManageDataloads.ShouldBeEqualTo(model.CanManageDataloads);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanImportHolds__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanImportHolds = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanImportHolds.ShouldBeEqualTo(model.CanImportHolds);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanChangeOtherUserComments__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanChangeOtherUserComments = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanChangeOtherUserComments.ShouldBeEqualTo(model.CanChangeOtherUserComments);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanSendLastAction__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanSendLastAction = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanSendLastAction.ShouldBeEqualTo(model.CanSendLastAction);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanSeeOthersEFilingsInTheMasterList__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanSeeOthersEFilingsInTheMasterList = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(model.CanSeeOthersEFilingsInTheMasterList);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanEditAccountTaxes__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanEditAccountTaxes = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanEditAccountTaxes.ShouldBeEqualTo(model.CanEditAccountTaxes);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_CanImpersonatePermissions__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.CanImpersonatePermissions = true;

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.CanImpersonatePermissions.ShouldBeEqualTo(model.CanImpersonatePermissions);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_DataloadNotificationJurisdictions__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            var jurisdiction =TestObjects.AnyJurisdiction;
            model.DataloadNotificationJurisdictions = new MultiSelectModel
            {
                SelectedValues = new[]
                {
                    GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
                }
            };

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.DataloadNotificationJurisdictions.SelectedValues.Count.ShouldBeEqualTo(1);
            saved.DataloadNotificationJurisdictions.SelectedValues.Single().Key.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_SummaryReportJurisdictions__should_populate_the_model()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            var jurisdiction =TestObjects.AnyJurisdiction;
            model.SummaryReportJurisdictions = new MultiSelectModel
            {
                SelectedValues = new[]
                {
                    GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
                }
            };

            var saved = SubcutaneousUsersControllerWrapper.Save(model);
            saved.SummaryReportJurisdictions.SelectedValues.Count.ShouldBeEqualTo(1);
            saved.SummaryReportJurisdictions.SelectedValues.Single().Key.ShouldBeEqualTo(jurisdiction.Key);
        }

    }
}