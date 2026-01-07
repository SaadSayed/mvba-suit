using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_PopulateBankruptcyCaseModel : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_null_PACER_text__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(null, "Pacer Summary is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_empty_PACER_text__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel("", "Pacer Summary is required.", expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text__should_set_Id_to_0()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Id.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_No_Asset__should_set_that_in_Asset()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.AssetType.Key.ShouldBeEqualTo(AssetType.NoAsset.Key); // that's what is in the file
            result.AssetType.Description.ShouldBeEqualTo(AssetType.NoAsset.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Asset__should_set_that_in_Asset()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.AssetType.Key.ShouldBeEqualTo(AssetType.Asset.Key); // that's what is in the file
            result.AssetType.Description.ShouldBeEqualTo(AssetType.Asset.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Case_Number__should_set_CaseNumber()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CaseNumber.ShouldBeEqualTo("11-10241"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Chapter_7__should_set_that_in_ChapterType()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.ChapterType.Key.ShouldBeEqualTo(ChapterType.Chapter7.Key); // that's what is in the file
            result.ChapterType.Description.ShouldBeEqualTo(ChapterType.Chapter7.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Chapter_11__should_set_that_in_ChapterType()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.ChapterType.Key.ShouldBeEqualTo(ChapterType.Chapter11.Key); // that's what is in the file
            result.ChapterType.Description.ShouldBeEqualTo(ChapterType.Chapter11.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_District_Northern__should_set_that_in_CourtDistrict()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtDistrict.ShouldBeEqualTo("Northern"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_District_Southern__should_set_that_in_CourtDistrict()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtDistrict.ShouldBeEqualTo("Southern"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Division_Manhattan__should_set_that_in_CourtDivision()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtDivision.ShouldBeEqualTo("Manhattan"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Division_Amarillo__should_set_that_in_CourtDivision()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtDivision.ShouldBeEqualTo("Amarillo"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Court_State_Texas__should_set_that_in_CourtState()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtState.Key.ShouldBeEqualTo(State.Texas.Key); // that's what is in the file
            result.CourtState.Description.ShouldBeEqualTo(State.Texas.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Court_State_New_York__should_set_that_in_CourtState()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CourtState.Key.ShouldBeEqualTo(State.NewYork.Key); // that's what is in the file
            result.CourtState.Description.ShouldBeEqualTo(State.NewYork.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Date_Filed_11_29_2011__should_set_that_in_DateFiled()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.DateFiled.ShouldBeEqualTo(new DateTime(2011, 11, 29).ToIso8601String()); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Judge_Sean_H_Lane__should_set_that_in_Judge()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Judge.ShouldBeEqualTo("Sean H. Lane");  // that's what is in the file
        }
        
        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Plan_Confirmed__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.Pending.Key); // that's what is in the file
            result.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.Pending.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Plan_Confirmed__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.StatusDate.ShouldBeEqualTo(new DateTime(2010, 8, 2).ToIso8601String()); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Dismissed__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.DavidsonProSe);
            pacerText = pacerText.Replace("Date terminated: 01/06/2006\r\n", "");
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.Pending.Key); // that's what is in the file
            result.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.Pending.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Dismissed__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.DavidsonProSe);
            pacerText = pacerText.Replace("Date terminated: 01/06/2006\r\n", "");
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.StatusDate.ShouldBeEqualTo(new DateTime(2005, 10, 5).ToIso8601String()); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Terminated__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.LostRivers);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.Pending.Key); // that's what is in the file
            result.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.Pending.Description); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Terminated__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.LostRivers);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.StatusDate.ShouldBeEqualTo(""); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_without_Status__should_set_Status_to_Pending()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.Pending.Key);
            result.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.Pending.Description);
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text__should_set_SigningAttorney()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcySigningAttorney = mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result;
            var expected = new KeyAndDescriptionReactModel(bankruptcySigningAttorney);
            result.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            result.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Conversion_date_11_22_2011__should_set_ChapterConversionDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.ChapterConversionDate.ShouldBeEqualTo(new DateTime(2011, 11, 22).ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text__should_set_CaseAlert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);
            result.CaseAlert.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SuitsLastChecked()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            result.SuitsLastChecked.Message.ShouldBeEqualTo("Suits have never been checked");
            result.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxesLastChecked()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            result.TaxesLastChecked.Message.ShouldBeEqualTo("Taxes have never been checked");
            result.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalAmountClaimed()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            result.TotalAmountClaimed.TotalAmountClaimed.ShouldBeEqualTo("");
            result.TotalAmountClaimed.HasEstimatedTaxes.ShouldBeFalse();
        }
    }
}