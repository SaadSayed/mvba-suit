using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_PopulateBankruptcyCase_from_PACER : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_null_PACER_text__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(null, "Pacer Summary is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_empty_PACER_text__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase("", "Pacer Summary is required.", expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text__should_set_Id_to_null()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            result.Id.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_No_Asset__should_set_that_in_Asset()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.AssetTypeShouldBe(result, AssetType.NoAsset); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Asset__should_set_that_in_Asset()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.AssetTypeShouldBe(result, AssetType.Asset); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Case_Number__should_set_CaseNumber()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            result.CaseNumber.ShouldBeEqualTo("11-10241"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Chapter_7__should_set_that_in_ChapterType()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.ChapterTypeShouldBe(result, ChapterType.Chapter7); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Chapter_11__should_set_that_in_ChapterType()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.ChapterTypeShouldBe(result, ChapterType.Chapter11); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_District_Northern__should_set_that_in_CourtDistrict()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.Adkins);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtDistrictShouldBe(result, "Northern"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_District_Southern__should_set_that_in_CourtDistrict()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtDistrictShouldBe(result, "Southern"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Division_Manhattan__should_set_that_in_CourtDivision()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtDivisionShouldBe(result, "Manhattan"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Division_Amarillo__should_set_that_in_CourtDivision()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtDivisionShouldBe(result, "Amarillo"); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Court_State_Texas__should_set_that_in_CourtState()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtStateShouldBe(result, State.Texas); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Court_State_New_York__should_set_that_in_CourtState()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.CourtStateShouldBe(result, State.NewYork); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Date_Filed_11_29_2011__should_set_that_in_DateFiled()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.DateFiledShouldBe(result, new DateTime(2011, 11, 29)); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Judge_Sean_H_Lane__should_set_that_in_Judge()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            result.Judge.ShouldBeEqualTo("Sean H. Lane");  // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text__should_set_that_in_PacerSummary()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            result.PacerSummary.ShouldBeEqualTo(pacerText);  // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Plan_Confirmed__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusShouldBe(result, BankruptcyStatusType.Pending); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Plan_Confirmed__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusDateShouldBe(result, new DateTime(2010, 8, 2)); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Dismissed__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.DavidsonProSe);
            pacerText = pacerText.Replace("Date terminated: 01/06/2006\r\n", "");
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusShouldBe(result, BankruptcyStatusType.Pending); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Dismissed__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.DavidsonProSe);
            pacerText = pacerText.Replace("Date terminated: 01/06/2006\r\n", "");
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusDateShouldBe(result, new DateTime(2005, 10, 5)); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Terminated__should_set_Pending_in_Status()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.LostRivers);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusShouldBe(result, BankruptcyStatusType.Pending); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_with_Status_Terminated__should_set_the_Pending_StatusDate()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.LostRivers);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            result.StatusDate.ShouldBeNull(); // that's what is in the file
        }

        [Test][Retry(2)]
        public void Given_valid_PACER_text_without_Status__should_set_Status_to_Pending()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
            var result = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);
            Common.StatusShouldBe(result, BankruptcyStatusType.Pending);
        }
    }
}