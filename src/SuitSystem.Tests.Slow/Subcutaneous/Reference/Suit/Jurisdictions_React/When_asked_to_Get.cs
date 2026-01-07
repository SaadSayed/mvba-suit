using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.Get(null));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractLongName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.ContractLongName.ShouldBeEqualTo(jurisdiction.ContractLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractSortName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.ContractSortName.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionCode()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.JurisdictionCode.ShouldBeEqualTo(jurisdiction.JurisdictionCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Key.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendSummaryReportQuarterly()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SendSummaryReportQuarterly = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SendSummaryReportQuarterly.ShouldBeEqualTo(jurisdiction.SendSummaryReportQuarterly);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IncludeSuitFeesForMassMail()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.IncludeSuitFeesForMassMail = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.IncludeSuitFeesForMassMail.ShouldBeEqualTo(jurisdiction.IncludeSuitFeesForMassMail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateReturnAddress()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AlternateReturnAddress = new Address
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665",
                ZipPlus = "1222"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AlternateReturnAddress.ShouldBeEqualToAddress(jurisdiction.AlternateReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateAddress()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AlternateAddress = new Address
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665",
                ZipPlus = "125"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AlternateAddress.ShouldBeEqualToAddress(jurisdiction.AlternateAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MailingAddress()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.MailingAddress = new Address
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665",
                ZipPlus = "334"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.MailingAddress.ShouldBeEqualToAddress(jurisdiction.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BankruptcyReturnAddress()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.BankruptcyReturnAddress = new Address
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665",
                ZipPlus = "442"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.BankruptcyReturnAddress.ShouldBeEqualToAddress(jurisdiction.BankruptcyReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ClientSoftware()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = ClientSoftwareType.GetAll().ToList();
            jurisdiction.ClientSoftware = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.ClientSoftware);
            getResult.ClientSoftware.Key.ShouldBeEqualTo(expected.Key);
            getResult.ClientSoftware.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_County()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.County);
            getResult.County.Key.ShouldBeEqualTo(expected.Key);
            getResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;

            // get by key
            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Id.ShouldBeEqualTo(jurisdiction.Id.ToString());

            // get by id
            getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Id.ToString());
            getResult.Id.ShouldBeEqualTo(jurisdiction.Id.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerTitle()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxCollectorTitle = "Supervisor";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CollectionOfficerTitle.ShouldBeEqualTo(jurisdiction.TaxCollectorTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxCollectorName = "Ben";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CollectionOfficerName.ShouldBeEqualTo(jurisdiction.TaxCollectorName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerSurname()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxCollectorSurname = "Franklin";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CollectionOfficerSurname.ShouldBeEqualTo(jurisdiction.TaxCollectorSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerCourtesyTitle()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = CourtesyTitleType.GetAll().ToList();
            jurisdiction.TaxCollectorCourtesyTitle = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.TaxCollectorCourtesyTitle);
            getResult.CollectionOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            getResult.CollectionOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerTitle()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AppraisalOfficerTitle = "Supervisor";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AppraisalOfficerTitle.ShouldBeEqualTo(jurisdiction.AppraisalOfficerTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AppraisalOfficerName = "John";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AppraisalOfficerName.ShouldBeEqualTo(jurisdiction.AppraisalOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerSurname()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AppraisalOfficerSurname = "Adams";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AppraisalOfficerSurname.ShouldBeEqualTo(jurisdiction.AppraisalOfficerSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerCourtesyTitle()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = CourtesyTitleType.GetAll().ToList();
            jurisdiction.AppraisalOfficerCourtesyTitle = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.AppraisalOfficerCourtesyTitle);
            getResult.AppraisalOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            getResult.AppraisalOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BaseTaxType()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = BaseTaxType.GetAll().ToList();
            jurisdiction.BaseTaxType = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.BaseTaxType);
            getResult.BaseTaxType.Key.ShouldBeEqualTo(expected.Key);
            getResult.BaseTaxType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PaymentAddressType()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = PaymentAddressType.GetAll().ToList();
            jurisdiction.PaymentAddressType = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.PaymentAddressType);
            getResult.PaymentAddressType.Key.ShouldBeEqualTo(expected.Key);
            getResult.PaymentAddressType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundingType()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = TaxCalcRoundingType.GetAll().ToList();
            jurisdiction.TaxCalcRoundingType = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.TaxCalcRoundingType);
            getResult.TaxCalcRoundingType.Key.ShouldBeEqualTo(expected.Key);
            getResult.TaxCalcRoundingType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EntityType()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = JurisdictionEntityType.GetAll().ToList();
            jurisdiction.EntityType = options[new Random().Next(options.Count)];

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.EntityType);
            getResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            getResult.EntityType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BranchOffice()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.BranchOffice = TestObjects.AnyOffice;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.BranchOffice);
            getResult.BranchOffice.Key.ShouldBeEqualTo(expected.Key);
            getResult.BranchOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FieldOffice()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.FieldOffice = TestObjects.AnyOffice;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.FieldOffice);
            getResult.FieldOffice.Key.ShouldBeEqualTo(expected.Key);
            getResult.FieldOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LetterheadOffice()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LetterheadOffice = TestObjects.AnyOffice;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.LetterheadOffice);
            getResult.LetterheadOffice.Key.ShouldBeEqualTo(expected.Key);
            getResult.LetterheadOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitContactOffice()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SuitContactOffice = TestObjects.AnyOffice;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.SuitContactOffice);
            getResult.SuitContactOffice.Key.ShouldBeEqualTo(expected.Key);
            getResult.SuitContactOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SigningAttorney()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SigningAttorney = TestObjects.AnyAttorney;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.SigningAttorney);
            getResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            getResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SecondaryAttorney()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SecondaryAttorney = TestObjects.AnyAttorney;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.SecondaryAttorney);
            getResult.SecondaryAttorney.Key.ShouldBeEqualTo(expected.Key);
            getResult.SecondaryAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LegalAssistant()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LegalAssistant = TestObjects.AnyLegalAssistant;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.LegalAssistant);
            getResult.LegalAssistant.Key.ShouldBeEqualTo(expected.Key);
            getResult.LegalAssistant.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.Inactive = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Inactive.ShouldBeEqualTo(jurisdiction.Inactive);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectsTitleResearchFee()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.CollectsTitleResearchFee = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CollectsTitleResearchFee.ShouldBeEqualTo(jurisdiction.CollectsTitleResearchFee);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CreateTaxSchedule()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.CreateTaxSchedule = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CreateTaxSchedule.ShouldBeEqualTo(jurisdiction.CreateTaxSchedule);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_GenerateLisPendens()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.GenerateLisPendens = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.GenerateLisPendens.ShouldBeEqualTo(jurisdiction.GenerateLisPendens);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SubjurisdictionsArePlaintiffs()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SubjurisdictionsArePlaintiffs = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SubjurisdictionsArePlaintiffs.ShouldBeEqualTo(jurisdiction.SubjurisdictionsArePlaintiffs);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcCombinePenaltyAndInterest()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxCalcCombinePenaltyAndInterest = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TaxCalcCombinePenaltyAndInterest.ShouldBeEqualTo(jurisdiction.TaxCalcCombinePenaltyAndInterest);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundMoisFeesSeparately()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxCalcRoundMoisFeesSeparately = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TaxCalcRoundMoisFeesSeparately.ShouldBeEqualTo(jurisdiction.TaxCalcRoundMoisFeesSeparately);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MayNotice()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.MayNotice = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.MayNotice.ShouldBeEqualTo(jurisdiction.MayNotice);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Client3311()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.Client3311 = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Client3311.ShouldBeEqualTo(jurisdiction.Client3311);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxLien()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TaxLien = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TaxLien.ShouldBeEqualTo(jurisdiction.TaxLien);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacLetterCopies()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TacLetterCopies = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TacLetterCopies.ShouldBeEqualTo(jurisdiction.TacLetterCopies);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CoverLetterToTac()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.CoverLetterToTac = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.CoverLetterToTac.ShouldBeEqualTo(jurisdiction.CoverLetterToTac);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendIntervenorPetition()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SendIntervenorPetition = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SendIntervenorPetition.ShouldBeEqualTo(jurisdiction.SendIntervenorPetition);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacPetitionCopy()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TacPetitionCopy = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TacPetitionCopy.ShouldBeEqualTo(jurisdiction.TacPetitionCopy);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientBankruptcyCodes()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.IgnoreClientBankruptcyCodes = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.IgnoreClientBankruptcyCodes.ShouldBeEqualTo(jurisdiction.IgnoreClientBankruptcyCodes);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientSuitCauseNumber()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.IgnoreClientSuitCauseNumber = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.IgnoreClientSuitCauseNumber.ShouldBeEqualTo(jurisdiction.IgnoreClientSuitCauseNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsTaxCollectionJurisdiction()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.IsTaxCollectionJurisdiction = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.IsTaxCollectionJurisdiction.ShouldBeEqualTo(jurisdiction.IsTaxCollectionJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationJurisdiction()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.IsLitigationJurisdiction = true;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.IsLitigationJurisdiction.ShouldBeEqualTo(jurisdiction.IsLitigationJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractDate()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.ContractDate = "01/01/2023";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.ContractDate.ShouldBeEqualTo(jurisdiction.ContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalLitigationContractDate()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AppraisalLitigationContractDate = "01/24/2022";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AppraisalLitigationContractDate.ShouldBeEqualTo(jurisdiction.AppraisalLitigationContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.Phone = new Phone
            {
                Number = "512 555 1212",
                Extension = "555"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Phone.ShouldBeEqualToPhone(jurisdiction.Phone);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitAlternatePhone()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.SuitAlternatePhone = new Phone
            {
                Number = "512 555 1212",
                Extension = "155"
            };

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SuitAlternatePhone.ShouldBeEqualToPhone(jurisdiction.SuitAlternatePhone);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaContactPerson()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.MvbaContactPerson = "George";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.MvbaContactPerson.ShouldBeEqualTo(jurisdiction.MvbaContactPerson);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PlaintiffLongName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.PlaintiffLongName = "Silver";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.PlaintiffLongName.ShouldBeEqualTo(jurisdiction.PlaintiffLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationClientName = "Silver LLC";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationClientName.ShouldBeEqualTo(jurisdiction.LitigationClientName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationOfficerName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationOfficerName = "Barbara";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationOfficerName.ShouldBeEqualTo(jurisdiction.LitigationOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationARBName()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationARBName = "Finch";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationARBName.ShouldBeEqualTo(jurisdiction.LitigationARBName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationJudgmentVersion()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationJudgmentVersion = 6;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationJudgmentVersion.ShouldBeEqualTo(jurisdiction.LitigationJudgmentVersion.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationPropertyTableVersion()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationPropertyTableVersion = 6;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationPropertyTableVersion.ShouldBeEqualTo(jurisdiction.LitigationPropertyTableVersion.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientAcronym()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.LitigationClientAcronym = "LLC";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.LitigationClientAcronym.ShouldBeEqualTo(jurisdiction.LitigationClientAcronym);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternatePhone()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.AlternatePhoneNumber = "7274449921";

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.AlternatePhone.ShouldBeEqualTo(jurisdiction.AlternatePhoneNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TitleResearchFee()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.TitleResearchFee = 121.5m;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.TitleResearchFee.ShouldBeEqualTo(jurisdiction.TitleResearchFee.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.DisplayOrderNumber = 12;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.DisplayOrderNumber.ShouldBeEqualTo(jurisdiction.DisplayOrderNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NumberOfDaysToPostDateLetters()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            jurisdiction.NumberOfDaysToPostDateLetters = 2;

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.NumberOfDaysToPostDateLetters.ShouldBeEqualTo(jurisdiction.NumberOfDaysToPostDateLetters.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionDataloadComment()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            const string comment = "The are four lights";
            IoCUtility.GetInstance<IMediator>().Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(new JurisdictionDataloadComment
            {
                Comment = comment,
                JurisdictionKey = jurisdiction.Key
            })).Wait();

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.JurisdictionDataloadComment.ShouldBeEqualTo(comment);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitProcessingInstructions()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            const string instructions = "Make sure there are four lights";
            IoCUtility.GetInstance<IMediator>().Send(new SaveSuitProcessingInstructionToRavenDb.Request(new SuitProcessingInstruction
            {
                Instructions = instructions,
                JurisdictionKey = jurisdiction.Key
            })).Wait();

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SuitProcessingInstructions.ShouldBeEqualTo(instructions);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SummaryReportRecipients()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var user = TestObjects.AnyUser;
            jurisdiction.SummaryReportRecipients.Add(user);

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.SummaryReportRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = getResult.SummaryReportRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DataloadNotificationRecipients()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var user = TestObjects.AnyUser;
            jurisdiction.DataloadNotificationRecipients.Add(user);

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.DataloadNotificationRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = getResult.DataloadNotificationRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SelectedBucketPriorities()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var options = BTotalsBucketType.GetAll().ToList();
            var priority = DropDownListValueService.GetJurisdictionBTotalsBucketPriority(jurisdiction, options[new Random().Next(options.Count)], 1);
            jurisdiction.BTotalPriorities.Add(priority);

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.BTotalsBucketPriorities.Count.ShouldBeGreaterThanOrEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(priority);
            var match = getResult.BTotalsBucketPriorities.First(x=>x.Bucket.Key == expected.Key);
            match.Bucket.Key.ShouldBeEqualTo(expected.Key);
            match.Bucket.Description.ShouldBeEqualTo(expected.Description);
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

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.Subjurisdictions.Count.ShouldBeGreaterThanOrEqualTo(2);

            // should include active subjurisdictions
            var expected = new KeyAndDescriptionReactModel(activeSubjurisdiction);
            var match = getResult.Subjurisdictions.First(x=>x.Key == expected.Key);
            match.Key.ShouldBeEqualTo(expected.Key);
            match.Description.ShouldBeEqualTo(expected.Description);

            // should include inactive subjurisdictions
            expected = new KeyAndDescriptionReactModel(inactiveSubjurisdiction);
            match = getResult.Subjurisdictions.First(x => x.Key == expected.Key);
            match.Key.ShouldBeEqualTo(expected.Key);
            match.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FilingCounties()
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            var county = TestObjects.AnyCounty;
            jurisdiction.FilingCounties.Add(county);

            var getResult = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
            getResult.FilingCounties.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(county);
            var first = getResult.FilingCounties.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}