using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var jurisdictions = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Jurisdiction>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(jurisdictions);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.Update(null));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractLongName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.ContractLongName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.ContractLongName.ShouldBeEqualTo(getResult.ContractLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_ContractLongName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.ContractLongName = new string('x', JurisdictionMap.ContractLongNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractSortName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.ContractSortName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.ContractSortName.ShouldBeEqualTo(getResult.ContractSortName);
        }

        [Test]
        [Retry(2)]
        public void Given_ContractSortName_is_Sorter_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.ContractSortName = new string('x', JurisdictionMap.ContractSortNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionCode()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.JurisdictionCode.ShouldBeEqualTo(getResult.JurisdictionCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Key.ShouldBeEqualTo(getResult.JurisdictionCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendSummaryReportQuarterly()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SendSummaryReportQuarterly = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SendSummaryReportQuarterly.ShouldBeEqualTo(getResult.SendSummaryReportQuarterly);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IncludeSuitFeesForMassMail()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.IncludeSuitFeesForMassMail = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.IncludeSuitFeesForMassMail.ShouldBeEqualTo(getResult.IncludeSuitFeesForMassMail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateReturnAddress()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AlternateReturnAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1222"
            };

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AlternateReturnAddress.ShouldBeEqualToAddress(getResult.AlternateReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateAddress()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AlternateAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "125"
            };
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AlternateAddress.ShouldBeEqualToAddress(getResult.AlternateAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MailingAddress()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "334"
            };
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.MailingAddress.ShouldBeEqualToAddress(getResult.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BankruptcyReturnAddress()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.BankruptcyReturnAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "442"
            };
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.BankruptcyReturnAddress.ShouldBeEqualToAddress(getResult.BankruptcyReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ClientSoftware()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = ClientSoftwareType.GetAll().ToList();
            getResult.ClientSoftware = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.ClientSoftware;
            updateResult.ClientSoftware.Key.ShouldBeEqualTo(expected.Key);
            updateResult.ClientSoftware.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_County()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var county = TestObjects.NewCounty;
            getResult.County = new KeyAndDescriptionReactModel(county);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = new KeyAndDescriptionReactModel(county);
            updateResult.County.Key.ShouldBeEqualTo(expected.Key);
            updateResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Id.ShouldBeEqualTo(getResult.Id);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerTitle()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerTitle = "Supervisor";
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CollectionOfficerTitle.ShouldBeEqualTo(getResult.CollectionOfficerTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerTitle = new string('x', JurisdictionMap.TaxCollectorTitleMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerName = "Ben";
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CollectionOfficerName.ShouldBeEqualTo(getResult.CollectionOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerName = new string('x', JurisdictionMap.TaxCollectorNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerSurname()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerSurname = "Franklin";
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CollectionOfficerSurname.ShouldBeEqualTo(getResult.CollectionOfficerSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerSurname_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectionOfficerSurname = new string('x', JurisdictionMap.TaxCollectorSurnameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerCourtesyTitle()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = CourtesyTitleType.GetAll().ToList();
            getResult.CollectionOfficerCourtesyTitle = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.CollectionOfficerCourtesyTitle;
            updateResult.CollectionOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            updateResult.CollectionOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerTitle()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerTitle = "Supervisor";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AppraisalOfficerTitle.ShouldBeEqualTo(getResult.AppraisalOfficerTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerTitle = new string('x', JurisdictionMap.AppraisalOfficerTitleMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerName = "John";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AppraisalOfficerName.ShouldBeEqualTo(getResult.AppraisalOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerName = new string('x', JurisdictionMap.AppraisalOfficerNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerSurname()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerSurname = "Adams";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AppraisalOfficerSurname.ShouldBeEqualTo(getResult.AppraisalOfficerSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerSurname_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalOfficerSurname = new string('x', JurisdictionMap.AppraisalOfficerSurnameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerCourtesyTitle()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = CourtesyTitleType.GetAll().ToList();
            getResult.AppraisalOfficerCourtesyTitle = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.AppraisalOfficerCourtesyTitle;
            updateResult.AppraisalOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            updateResult.AppraisalOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BaseTaxType()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = BaseTaxType.GetAll().ToList();
            getResult.BaseTaxType = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.BaseTaxType;
            updateResult.BaseTaxType.Key.ShouldBeEqualTo(expected.Key);
            updateResult.BaseTaxType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PaymentAddressType()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = PaymentAddressType.GetAll().ToList();
            getResult.PaymentAddressType = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.PaymentAddressType;
            updateResult.PaymentAddressType.Key.ShouldBeEqualTo(expected.Key);
            updateResult.PaymentAddressType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundingType()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = TaxCalcRoundingType.GetAll().ToList();
            getResult.TaxCalcRoundingType = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.TaxCalcRoundingType;
            updateResult.TaxCalcRoundingType.Key.ShouldBeEqualTo(expected.Key);
            updateResult.TaxCalcRoundingType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EntityType()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var options = JurisdictionEntityType.GetAll().ToList();
            getResult.EntityType = new KeyAndDescriptionReactModel(options[new Random().Next(options.Count)]);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.EntityType;
            updateResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            updateResult.EntityType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BranchOffice()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.BranchOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.BranchOffice;
            updateResult.BranchOffice.Key.ShouldBeEqualTo(expected.Key);
            updateResult.BranchOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FieldOffice()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.FieldOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.FieldOffice;
            updateResult.FieldOffice.Key.ShouldBeEqualTo(expected.Key);
            updateResult.FieldOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LetterheadOffice()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LetterheadOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.LetterheadOffice;
            updateResult.LetterheadOffice.Key.ShouldBeEqualTo(expected.Key);
            updateResult.LetterheadOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitContactOffice()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SuitContactOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.SuitContactOffice;
            updateResult.SuitContactOffice.Key.ShouldBeEqualTo(expected.Key);
            updateResult.SuitContactOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SigningAttorney()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SigningAttorney = new KeyAndDescriptionReactModel(TestObjects.AnyAttorney);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.SigningAttorney;
            updateResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            updateResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SecondaryAttorney()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SecondaryAttorney = new KeyAndDescriptionReactModel(TestObjects.AnyAttorney);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.SecondaryAttorney;
            updateResult.SecondaryAttorney.Key.ShouldBeEqualTo(expected.Key);
            updateResult.SecondaryAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LegalAssistant()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LegalAssistant = new KeyAndDescriptionReactModel(TestObjects.AnyLegalAssistant);

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            var expected = getResult.LegalAssistant;
            updateResult.LegalAssistant.Key.ShouldBeEqualTo(expected.Key);
            updateResult.LegalAssistant.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.Inactive = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Inactive.ShouldBeEqualTo(getResult.Inactive);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectsTitleResearchFee()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CollectsTitleResearchFee = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CollectsTitleResearchFee.ShouldBeEqualTo(getResult.CollectsTitleResearchFee);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CreateTaxSchedule()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CreateTaxSchedule = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CreateTaxSchedule.ShouldBeEqualTo(getResult.CreateTaxSchedule);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_GenerateLisPendens()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.GenerateLisPendens = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.GenerateLisPendens.ShouldBeEqualTo(getResult.GenerateLisPendens);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SubjurisdictionsArePlaintiffs()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SubjurisdictionsArePlaintiffs = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SubjurisdictionsArePlaintiffs.ShouldBeEqualTo(getResult.SubjurisdictionsArePlaintiffs);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcCombinePenaltyAndInterest()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TaxCalcCombinePenaltyAndInterest = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TaxCalcCombinePenaltyAndInterest.ShouldBeEqualTo(getResult.TaxCalcCombinePenaltyAndInterest);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundMoisFeesSeparately()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TaxCalcRoundMoisFeesSeparately = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TaxCalcRoundMoisFeesSeparately.ShouldBeEqualTo(getResult.TaxCalcRoundMoisFeesSeparately);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MayNotice()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.MayNotice = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.MayNotice.ShouldBeEqualTo(getResult.MayNotice);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Client3311()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.Client3311 = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Client3311.ShouldBeEqualTo(getResult.Client3311);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxLien()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TaxLien = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TaxLien.ShouldBeEqualTo(getResult.TaxLien);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacLetterCopies()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TacLetterCopies = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TacLetterCopies.ShouldBeEqualTo(getResult.TacLetterCopies);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CoverLetterToTac()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.CoverLetterToTac = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.CoverLetterToTac.ShouldBeEqualTo(getResult.CoverLetterToTac);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendIntervenorPetition()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SendIntervenorPetition = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SendIntervenorPetition.ShouldBeEqualTo(getResult.SendIntervenorPetition);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacPetitionCopy()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TacPetitionCopy = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TacPetitionCopy.ShouldBeEqualTo(getResult.TacPetitionCopy);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientBankruptcyCodes()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.IgnoreClientBankruptcyCodes = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.IgnoreClientBankruptcyCodes.ShouldBeEqualTo(getResult.IgnoreClientBankruptcyCodes);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientSuitCauseNumber()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.IgnoreClientSuitCauseNumber = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.IgnoreClientSuitCauseNumber.ShouldBeEqualTo(getResult.IgnoreClientSuitCauseNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsTaxCollectionJurisdiction()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.IsTaxCollectionJurisdiction = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.IsTaxCollectionJurisdiction.ShouldBeEqualTo(getResult.IsTaxCollectionJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationJurisdiction()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.IsLitigationJurisdiction = true;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.IsLitigationJurisdiction.ShouldBeEqualTo(getResult.IsLitigationJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractDate()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.ContractDate = "01/01/2023";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.ContractDate.ShouldBeEqualTo(getResult.ContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalLitigationContractDate()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AppraisalLitigationContractDate = "01/24/2022";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AppraisalLitigationContractDate.ShouldBeEqualTo(getResult.AppraisalLitigationContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "555"
            };
            var expected = new ReactPhoneModel("5125551212", "555");

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitAlternatePhone()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.SuitAlternatePhone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "155"
            };
            var expected = new ReactPhoneModel("5125551212", "155");

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SuitAlternatePhone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaContactPerson()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.MvbaContactPerson = "George";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.MvbaContactPerson.ShouldBeEqualTo(getResult.MvbaContactPerson);
        }

        [Test]
        [Retry(2)]
        public void Given_MvbaContactPerson_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.MvbaContactPerson = new string('x', JurisdictionMap.MvbaContactPersonMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PlaintiffLongName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.PlaintiffLongName = "Silver";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.PlaintiffLongName.ShouldBeEqualTo(getResult.PlaintiffLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_PlaintiffLongName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.PlaintiffLongName = new string('x', JurisdictionMap.PlaintiffLongNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationClientName = "Silver LLC";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationClientName.ShouldBeEqualTo(getResult.LitigationClientName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationClientName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationClientName = new string('x', JurisdictionMap.LitigationClientNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationOfficerName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationOfficerName = "Barbara";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationOfficerName.ShouldBeEqualTo(getResult.LitigationOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationOfficerName = new string('x', JurisdictionMap.LitigationOfficerNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationARBName()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationARBName = "Finch";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationARBName.ShouldBeEqualTo(getResult.LitigationARBName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationARBName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationARBName = new string('x', JurisdictionMap.LitigationARBNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationJudgmentVersion()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationJudgmentVersion = 3.ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationJudgmentVersion.ShouldBeEqualTo(getResult.LitigationJudgmentVersion);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationPropertyTableVersion()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationPropertyTableVersion = 4.ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationPropertyTableVersion.ShouldBeEqualTo(getResult.LitigationPropertyTableVersion);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientAcronym()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationClientAcronym = "LLC";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.LitigationClientAcronym.ShouldBeEqualTo(getResult.LitigationClientAcronym);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationClientAcronym_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.LitigationClientAcronym = new string('x', JurisdictionMap.LitigationClientAcronymMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternatePhone()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AlternatePhone = "7274449921";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.AlternatePhone.ShouldBeEqualTo(getResult.AlternatePhone);
        }

        [Test]
        [Retry(2)]
        public void Given_AlternatePhone_is_longer_than_maximum__should_return_an_error_alert()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.AlternatePhone = new string('3', JurisdictionMap.AlternatePhoneNumberMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TitleResearchFee()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.TitleResearchFee = 121.5m.ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.TitleResearchFee.ShouldBeEqualTo(getResult.TitleResearchFee);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.DisplayOrderNumber = 12;

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.DisplayOrderNumber.ShouldBeEqualTo(getResult.DisplayOrderNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NumberOfDaysToPostDateLetters()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            getResult.NumberOfDaysToPostDateLetters = 2.ToString();

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.NumberOfDaysToPostDateLetters.ShouldBeEqualTo(getResult.NumberOfDaysToPostDateLetters);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionDataloadComment()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.GetOrCreateJurisdiction("L312").Key);
            const string comment = "They have three lights";
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(new JurisdictionDataloadComment
            {
                Comment = comment,
                JurisdictionKey = getResult.Key
            })).Wait();

            var stored = mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(getResult.Key)).Result?.Comment ?? "";
            stored.ShouldBeEqualTo(comment);

            getResult.JurisdictionDataloadComment = "There are four lights";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.JurisdictionDataloadComment.ShouldBeEqualTo(getResult.JurisdictionDataloadComment);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitProcessingInstructions()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            const string instructions = "Make sure they have three lights";
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(new SuitProcessingInstruction
            {
                Instructions = instructions,
                JurisdictionKey = getResult.Key
            })).Wait();
            var stored = mediator.TryGetSuitProcessingInstruction(getResult.Key)?.Instructions ?? "";
            stored.ShouldBeEqualTo(instructions);
            getResult.SuitProcessingInstructions = "Make sure there are four lights.";

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SuitProcessingInstructions.ShouldBeEqualTo(getResult.SuitProcessingInstructions);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SummaryReportRecipients()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var user = TestObjects.AnyUser;
            getResult.SummaryReportRecipients.Add(new KeyAndDescriptionReactModel(user));

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.SummaryReportRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = updateResult.SummaryReportRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DataloadNotificationRecipients()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var user = TestObjects.AnyUser;
            getResult.DataloadNotificationRecipients.Add(new KeyAndDescriptionReactModel(user));

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.DataloadNotificationRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = updateResult.DataloadNotificationRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SelectedBucketPriorities()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.BTotalsBucketPriorities.Count.ShouldBeGreaterThanOrEqualTo(1);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Subjurisdictions()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var activeSubjurisdiction = TestObjects.GetNewSubjurisdiction("ACTIVE" + new Random().Next(1000), jurisdiction);
            jurisdiction.Subjurisdictions.Add(activeSubjurisdiction);
            var inactiveSubjurisdiction = TestObjects.GetNewSubjurisdiction("I" + new Random().Next(1000), jurisdiction);
            jurisdiction.Subjurisdictions.Add(inactiveSubjurisdiction);

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.Subjurisdictions.Count.ShouldBeGreaterThanOrEqualTo(2);

            // should include active subjurisdictions
            var expected = new KeyAndDescriptionReactModel(activeSubjurisdiction);
            var match = updateResult.Subjurisdictions.First(x => x.Key == expected.Key);
            match.Key.ShouldBeEqualTo(expected.Key);
            match.Description.ShouldBeEqualTo(expected.Description);

            // should include inactive subjurisdictions
            expected = new KeyAndDescriptionReactModel(inactiveSubjurisdiction);
            match = updateResult.Subjurisdictions.First(x => x.Key == expected.Key);
            match.Key.ShouldBeEqualTo(expected.Key);
            match.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FilingCounties()
        {
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(TestObjects.AnyJurisdiction.Key);
            var county = TestObjects.AnyCounty;
            getResult.FilingCounties.Add(new KeyAndDescriptionReactModel(county));

            var updateResult = SubcutaneousJurisdictionsReactControllerWrapper.Update(getResult);
            updateResult.FilingCounties.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(county);
            var first = updateResult.FilingCounties.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}