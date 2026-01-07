using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var jurisdictions = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Jurisdiction>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(jurisdictions);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.Create(null));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractLongName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.ContractLongName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.ContractLongName.ShouldBeEqualTo(model.ContractLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_ContractLongName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.ContractLongName = new string('x', JurisdictionMap.ContractLongNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractSortName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.ContractSortName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.ContractSortName.ShouldBeEqualTo(model.ContractSortName);
        }

        [Test]
        [Retry(2)]
        public void Given_ContractSortName_is_Sorter_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.ContractSortName = new string('x', JurisdictionMap.ContractSortNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionCode()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.JurisdictionCode.ShouldBeEqualTo(model.JurisdictionCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Key.ShouldBeEqualTo(model.JurisdictionCode);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendSummaryReportQuarterly()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SendSummaryReportQuarterly = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SendSummaryReportQuarterly.ShouldBeEqualTo(model.SendSummaryReportQuarterly);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IncludeSuitFeesForMassMail()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IncludeSuitFeesForMassMail = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.IncludeSuitFeesForMassMail.ShouldBeEqualTo(model.IncludeSuitFeesForMassMail);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateReturnAddress()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AlternateReturnAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1222"
            };

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AlternateReturnAddress.ShouldBeEqualToAddress(model.AlternateReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternateAddress()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AlternateAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "125"
            };
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AlternateAddress.ShouldBeEqualToAddress(model.AlternateAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MailingAddress()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "334"
            };
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BankruptcyReturnAddress()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.BankruptcyReturnAddress = new ReactUsAddressModel
            {
                CareOf = "Mary",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "442"
            };
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.BankruptcyReturnAddress.ShouldBeEqualToAddress(model.BankruptcyReturnAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ClientSoftware()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetClientSoftwareTypes();
            model.ClientSoftware = options[new Random().Next(options.Count)];

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.ClientSoftware;
            createResult.ClientSoftware.Key.ShouldBeEqualTo(expected.Key);
            createResult.ClientSoftware.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_County()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var county = TestObjects.NewCounty;
            model.County = new KeyAndDescriptionReactModel(county);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(county);
            createResult.County.Key.ShouldBeEqualTo(expected.Key);
            createResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Id.Length.ShouldBeGreaterThan(0);
            SubcutaneousJurisdictionsReactControllerWrapper.Get(createResult.Id); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerTitle()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerTitle = "Supervisor";
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CollectionOfficerTitle.ShouldBeEqualTo(model.CollectionOfficerTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerTitle = new string('x', JurisdictionMap.TaxCollectorTitleMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerName = "Ben";
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CollectionOfficerName.ShouldBeEqualTo(model.CollectionOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerName = new string('x', JurisdictionMap.TaxCollectorNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerSurname()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerSurname = "Franklin";
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CollectionOfficerSurname.ShouldBeEqualTo(model.CollectionOfficerSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_CollectionOfficerSurname_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectionOfficerSurname = new string('x', JurisdictionMap.TaxCollectorSurnameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectionOfficerCourtesyTitle()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)];
            model.CollectionOfficerCourtesyTitle = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected.Identifier));

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.CollectionOfficerCourtesyTitle;
            createResult.CollectionOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            createResult.CollectionOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerTitle()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerTitle = "Supervisor";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AppraisalOfficerTitle.ShouldBeEqualTo(model.AppraisalOfficerTitle);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerTitle_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerTitle = new string('x', JurisdictionMap.AppraisalOfficerTitleMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerName = "John";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AppraisalOfficerName.ShouldBeEqualTo(model.AppraisalOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerName = new string('x', JurisdictionMap.AppraisalOfficerNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerSurname()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerSurname = "Adams";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AppraisalOfficerSurname.ShouldBeEqualTo(model.AppraisalOfficerSurname);
        }

        [Test]
        [Retry(2)]
        public void Given_AppraisalOfficerSurname_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalOfficerSurname = new string('x', JurisdictionMap.AppraisalOfficerSurnameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalOfficerCourtesyTitle()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetCourtesyTitleTypes();
            var selected = options[new Random().Next(options.Count)];
            model.AppraisalOfficerCourtesyTitle = new KeyAndDescriptionReactModel(CourtesyTitleType.GetFor(selected.Identifier));

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.AppraisalOfficerCourtesyTitle;
            createResult.AppraisalOfficerCourtesyTitle.Key.ShouldBeEqualTo(expected.Key);
            createResult.AppraisalOfficerCourtesyTitle.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BaseTaxType()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetBaseTaxTypes();
            model.BaseTaxType = options[new Random().Next(options.Count)];

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.BaseTaxType;
            createResult.BaseTaxType.Key.ShouldBeEqualTo(expected.Key);
            createResult.BaseTaxType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PaymentAddressType()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetPaymentAddressTypes();
            model.PaymentAddressType = options[new Random().Next(options.Count)];

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.PaymentAddressType;
            createResult.PaymentAddressType.Key.ShouldBeEqualTo(expected.Key);
            createResult.PaymentAddressType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundingType()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var options = SubcutaneousListsControllerWrapper.GetTaxCalculationRoundingTypes();
            model.TaxCalcRoundingType = options[new Random().Next(options.Count)];

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.TaxCalcRoundingType;
            createResult.TaxCalcRoundingType.Key.ShouldBeEqualTo(expected.Key);
            createResult.TaxCalcRoundingType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EntityType()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);

            // --------------------------- 1
            model.EntityType = new KeyAndDescriptionReactModel(JurisdictionEntityType.TaxOffice);
            model.IsTaxCollectionJurisdiction = false;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);

            // source.EntityType == JurisdictionEntityType.TaxOffice && !source.IsTaxCollectionJurisdiction => JurisdictionEntityType.AppraisalDistrict
            var expected = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalDistrict);
            createResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            createResult.EntityType.Description.ShouldBeEqualTo(expected.Description);

            // --------------------------- 2
            Common.SetRequiredFields(model);
            model.EntityType = new KeyAndDescriptionReactModel(JurisdictionEntityType.TaxOffice);
            model.IsTaxCollectionJurisdiction = true;
            var options = SubcutaneousListsControllerWrapper.GetTaxCalculationRoundingTypes();
            model.TaxCalcRoundingType = options[new Random().Next(options.Count)];

            createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);

            // source.EntityType == JurisdictionEntityType.TaxOffice && source.IsTaxCollectionJurisdiction => JurisdictionEntityType.TaxOffice
            expected = new KeyAndDescriptionReactModel(JurisdictionEntityType.TaxOffice);
            createResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            createResult.EntityType.Description.ShouldBeEqualTo(expected.Description);

            // --------------------------- 3
            Common.SetRequiredFields(model);
            model.EntityType = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalReviewBoard);
            model.IsTaxCollectionJurisdiction = false;
            model.IsLitigationJurisdiction = false;

            createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);

            // source.EntityType == JurisdictionEntityType.AppraisalReviewBoard && !source.IsLitigationJurisdiction => JurisdictionEntityType.TaxOffice
            expected = new KeyAndDescriptionReactModel(JurisdictionEntityType.TaxOffice);
            createResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            createResult.EntityType.Description.ShouldBeEqualTo(expected.Description);


            // --------------------------- 4
            Common.SetRequiredFields(model);
            model.EntityType = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalReviewBoard);
            model.IsLitigationJurisdiction = true;

            createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);

            // source.EntityType == JurisdictionEntityType.AppraisalReviewBoard && source.IsLitigationJurisdiction => JurisdictionEntityType.AppraisalReviewBoard
            expected = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalReviewBoard);
            createResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            createResult.EntityType.Description.ShouldBeEqualTo(expected.Description);

            // --------------------------- 5
            Common.SetRequiredFields(model);
            model.EntityType = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalDistrict);
            model.IsLitigationJurisdiction = false;

            createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);

            // source.EntityType == JurisdictionEntityType.AppraisalReviewBoard && source.IsLitigationJurisdiction => JurisdictionEntityType.AppraisalReviewBoard
            expected = new KeyAndDescriptionReactModel(JurisdictionEntityType.AppraisalDistrict);
            createResult.EntityType.Key.ShouldBeEqualTo(expected.Key);
            createResult.EntityType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BranchOffice()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.BranchOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.BranchOffice;
            createResult.BranchOffice.Key.ShouldBeEqualTo(expected.Key);
            createResult.BranchOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FieldOffice()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.FieldOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.FieldOffice;
            createResult.FieldOffice.Key.ShouldBeEqualTo(expected.Key);
            createResult.FieldOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LetterheadOffice()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LetterheadOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.LetterheadOffice;
            createResult.LetterheadOffice.Key.ShouldBeEqualTo(expected.Key);
            createResult.LetterheadOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitContactOffice()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SuitContactOffice = new KeyAndDescriptionReactModel(TestObjects.AnyOffice);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.SuitContactOffice;
            createResult.SuitContactOffice.Key.ShouldBeEqualTo(expected.Key);
            createResult.SuitContactOffice.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SigningAttorney()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SigningAttorney = new KeyAndDescriptionReactModel(TestObjects.AnyAttorney);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.SigningAttorney;
            createResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            createResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SecondaryAttorney()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SecondaryAttorney = new KeyAndDescriptionReactModel(TestObjects.AnyAttorney);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.SecondaryAttorney;
            createResult.SecondaryAttorney.Key.ShouldBeEqualTo(expected.Key);
            createResult.SecondaryAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LegalAssistant()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LegalAssistant = new KeyAndDescriptionReactModel(TestObjects.AnyLegalAssistant);

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            var expected = model.LegalAssistant;
            createResult.LegalAssistant.Key.ShouldBeEqualTo(expected.Key);
            createResult.LegalAssistant.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.Inactive = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeEqualTo(model.Inactive);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CollectsTitleResearchFee()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CollectsTitleResearchFee = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CollectsTitleResearchFee.ShouldBeEqualTo(model.CollectsTitleResearchFee);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CreateTaxSchedule()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CreateTaxSchedule = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CreateTaxSchedule.ShouldBeEqualTo(model.CreateTaxSchedule);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_GenerateLisPendens()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.GenerateLisPendens = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.GenerateLisPendens.ShouldBeEqualTo(model.GenerateLisPendens);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SubjurisdictionsArePlaintiffs()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SubjurisdictionsArePlaintiffs = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SubjurisdictionsArePlaintiffs.ShouldBeEqualTo(model.SubjurisdictionsArePlaintiffs);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcCombinePenaltyAndInterest()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TaxCalcCombinePenaltyAndInterest = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TaxCalcCombinePenaltyAndInterest.ShouldBeEqualTo(model.TaxCalcCombinePenaltyAndInterest);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxCalcRoundMoisFeesSeparately()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TaxCalcRoundMoisFeesSeparately = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TaxCalcRoundMoisFeesSeparately.ShouldBeEqualTo(model.TaxCalcRoundMoisFeesSeparately);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MayNotice()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.MayNotice = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.MayNotice.ShouldBeEqualTo(model.MayNotice);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Client3311()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.Client3311 = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Client3311.ShouldBeEqualTo(model.Client3311);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxLien()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TaxLien = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TaxLien.ShouldBeEqualTo(model.TaxLien);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacLetterCopies()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TacLetterCopies = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TacLetterCopies.ShouldBeEqualTo(model.TacLetterCopies);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CoverLetterToTac()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.CoverLetterToTac = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.CoverLetterToTac.ShouldBeEqualTo(model.CoverLetterToTac);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendIntervenorPetition()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SendIntervenorPetition = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SendIntervenorPetition.ShouldBeEqualTo(model.SendIntervenorPetition);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacPetitionCopy()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TacPetitionCopy = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TacPetitionCopy.ShouldBeEqualTo(model.TacPetitionCopy);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientBankruptcyCodes()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IgnoreClientBankruptcyCodes = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.IgnoreClientBankruptcyCodes.ShouldBeEqualTo(model.IgnoreClientBankruptcyCodes);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IgnoreClientSuitCauseNumber()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IgnoreClientSuitCauseNumber = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.IgnoreClientSuitCauseNumber.ShouldBeEqualTo(model.IgnoreClientSuitCauseNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_IsTaxCollectionJurisdiction_and_no_TaxCalculationRoundingTypeKey__should_return_an_error()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IsTaxCollectionJurisdiction = true;
            // ReSharper disable once AssignNullToNotNullAttribute
            model.TaxCalcRoundingType = null;

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsTaxCollectionJurisdiction()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IsTaxCollectionJurisdiction = true;
            var options = SubcutaneousListsControllerWrapper.GetTaxCalculationRoundingTypes();
            model.TaxCalcRoundingType = options[new Random().Next(options.Count)];

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.IsTaxCollectionJurisdiction.ShouldBeEqualTo(model.IsTaxCollectionJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsLitigationJurisdiction()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.IsLitigationJurisdiction = true;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.IsLitigationJurisdiction.ShouldBeEqualTo(model.IsLitigationJurisdiction);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContractDate()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.ContractDate = "01/01/2023";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.ContractDate.ShouldBeEqualTo(model.ContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AppraisalLitigationContractDate()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AppraisalLitigationContractDate = "01/24/2022";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AppraisalLitigationContractDate.ShouldBeEqualTo(model.AppraisalLitigationContractDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "555"
            };
            var expected = new ReactPhoneModel("5125551212", "555");

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Phone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitAlternatePhone()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.SuitAlternatePhone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "155"
            };
            var expected = new ReactPhoneModel("5125551212", "155");

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SuitAlternatePhone.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaContactPerson()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.MvbaContactPerson = "George";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.MvbaContactPerson.ShouldBeEqualTo(model.MvbaContactPerson);
        }

        [Test]
        [Retry(2)]
        public void Given_MvbaContactPerson_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.MvbaContactPerson = new string('x', JurisdictionMap.MvbaContactPersonMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PlaintiffLongName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.PlaintiffLongName = "Silver";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.PlaintiffLongName.ShouldBeEqualTo(model.PlaintiffLongName);
        }

        [Test]
        [Retry(2)]
        public void Given_PlaintiffLongName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.PlaintiffLongName = new string('x', JurisdictionMap.PlaintiffLongNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationClientName = "Silver LLC";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationClientName.ShouldBeEqualTo(model.LitigationClientName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationClientName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationClientName = new string('x', JurisdictionMap.LitigationClientNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationOfficerName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationOfficerName = "Barbara";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationOfficerName.ShouldBeEqualTo(model.LitigationOfficerName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationOfficerName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationOfficerName = new string('x', JurisdictionMap.LitigationOfficerNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationARBName()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationARBName = "Finch";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationARBName.ShouldBeEqualTo(model.LitigationARBName);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationARBName_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationARBName = new string('x', JurisdictionMap.LitigationARBNameMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationJudgmentVersion()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationJudgmentVersion = 3.ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationJudgmentVersion.ShouldBeEqualTo(model.LitigationJudgmentVersion);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationJudgmentVersion_is_less_than_1__should_return_an_error()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationJudgmentVersion = 0.ToString();

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationJudgmentVersion_is_greater_than_3__should_return_an_error()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationJudgmentVersion = 4.ToString();

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationPropertyTableVersion()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationPropertyTableVersion = 4.ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationPropertyTableVersion.ShouldBeEqualTo(model.LitigationPropertyTableVersion);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationPropertyTableVersion_is_less_than_1__should_return_an_error()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationPropertyTableVersion = 0.ToString();

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess:false);
        }


        [Test]
        [Retry(2)]
        public void Given_LitigationPropertyTableVersion_is_greater_than_4__should_return_an_error()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationPropertyTableVersion = 5.ToString();

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LitigationClientAcronym()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationClientAcronym = "LLC";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.LitigationClientAcronym.ShouldBeEqualTo(model.LitigationClientAcronym);
        }

        [Test]
        [Retry(2)]
        public void Given_LitigationClientAcronym_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.LitigationClientAcronym = new string('x', JurisdictionMap.LitigationClientAcronymMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternatePhone()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AlternatePhone = "7274449921";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.AlternatePhone.ShouldBeEqualTo(model.AlternatePhone);
        }

        [Test]
        [Retry(2)]
        public void Given_AlternatePhone_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.AlternatePhone = new string('3', JurisdictionMap.AlternatePhoneNumberMaxLength + 1);

            SubcutaneousJurisdictionsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TitleResearchFee()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.TitleResearchFee = 121.5m.ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.TitleResearchFee.ShouldBeEqualTo(model.TitleResearchFee);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.DisplayOrderNumber = 12;

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.DisplayOrderNumber.ShouldBeEqualTo(model.DisplayOrderNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NumberOfDaysToPostDateLetters()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            model.NumberOfDaysToPostDateLetters = 2.ToString();

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.NumberOfDaysToPostDateLetters.ShouldBeEqualTo(model.NumberOfDaysToPostDateLetters);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionDataloadComment()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            const string comment = "They have three lights";
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.Send(new SaveJurisdictionDataloadCommentToRavenDb.Request(new JurisdictionDataloadComment
            {
                Comment = comment,
                JurisdictionKey = model.Key
            })).Wait();

            var stored = mediator.Send(new TryGetJurisdictionDataloadCommentByKey.Request(model.Key)).Result?.Comment ?? "";
            stored.ShouldBeEqualTo(comment);

            model.JurisdictionDataloadComment = "There are four lights";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.JurisdictionDataloadComment.ShouldBeEqualTo(model.JurisdictionDataloadComment);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitProcessingInstructions()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            const string instructions = "Make sure they have three lights";
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(new SuitProcessingInstruction
            {
                Instructions = instructions,
                JurisdictionKey = model.Key
            })).Wait();
            var stored = mediator.TryGetSuitProcessingInstruction(model.Key)?.Instructions ?? "";
            stored.ShouldBeEqualTo(instructions);
            model.SuitProcessingInstructions = "Make sure there are four lights.";

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SuitProcessingInstructions.ShouldBeEqualTo(model.SuitProcessingInstructions);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SummaryReportRecipients()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var user = TestObjects.AnyUser;
            model.SummaryReportRecipients.Add(new KeyAndDescriptionReactModel(user));

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.SummaryReportRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = createResult.SummaryReportRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DataloadNotificationRecipients()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var user = TestObjects.AnyUser;
            model.DataloadNotificationRecipients.Add(new KeyAndDescriptionReactModel(user));

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.DataloadNotificationRecipients.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(user);
            var first = createResult.DataloadNotificationRecipients.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SelectedBucketPriorities()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.BTotalsBucketPriorities.Count.ShouldBeGreaterThanOrEqualTo(1);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Subjurisdictions()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.Subjurisdictions.Count.ShouldBeEqualTo(0);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FilingCounties()
        {
            var model = new JurisdictionReactModel();
            Common.SetRequiredFields(model);
            var county = TestObjects.AnyCounty;
            model.FilingCounties.Add(new KeyAndDescriptionReactModel(county));

            var createResult = SubcutaneousJurisdictionsReactControllerWrapper.Create(model);
            createResult.FilingCounties.Count.ShouldBeEqualTo(1);
            var expected = new KeyAndDescriptionReactModel(county);
            var first = createResult.FilingCounties.First();
            first.Key.ShouldBeEqualTo(expected.Key);
            first.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}