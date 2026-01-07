using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            
            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.Jurisdiction.Key.ShouldBeEqualTo(jurisdiction.Key);
            createWorkOrderResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_County__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.County.Key.ShouldBeEqualTo(jurisdiction.County.Key);
            createWorkOrderResult.County.Description.ShouldBeEqualTo(jurisdiction.County.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_BranchOffice_Name__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.BranchOffice.Key.ShouldBeEqualTo(jurisdiction.BranchOffice?.Key ?? "");
            createWorkOrderResult.BranchOffice.Description.ShouldBeEqualTo(jurisdiction.BranchOffice?.Name ?? "");
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_FieldOffice_Name__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.FieldOffice.Key.ShouldBeEqualTo(jurisdiction.FieldOffice?.Key ?? "");
            createWorkOrderResult.FieldOffice.Description.ShouldBeEqualTo(jurisdiction.FieldOffice?.Name ?? "");
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_SigningAttorney_Name__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SigningAttorney.Key.ShouldBeEqualTo(jurisdiction.SigningAttorney?.Key ?? "");
            createWorkOrderResult.SigningAttorney.Description.ShouldBeEqualTo(jurisdiction.SigningAttorney?.Name ?? "");
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_LegalAssistant_Name__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            Debug.Assert(null != jurisdiction.LegalAssistant);
            createWorkOrderResult.LegalAssistant.Key.ShouldBeEqualTo(jurisdiction.LegalAssistant.Key);
            createWorkOrderResult.LegalAssistant.Description.ShouldBeEqualTo(jurisdiction.LegalAssistant.Name);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultReturnAddressType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            createWorkOrderResult.ReturnAddress.ShouldNotBeNull();
            createWorkOrderResult.ReturnAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.ReturnAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultReturnAddressType.Key);
            createWorkOrderResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterheadAddressType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            createWorkOrderResult.LetterheadAddress.ShouldNotBeNull();
            createWorkOrderResult.LetterheadAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.LetterheadAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultLetterheadAddressType.Key);
            createWorkOrderResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterPhoneNumberType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.LetterPhone.ShouldNotBeNull();
            createWorkOrderResult.LetterPhone.ShouldNotBeEmpty();
            createWorkOrderResult.LetterPhone.ShouldBeEqualTo(jurisdictionLetterDefault.LetterPhoneNumberList.First(x=>x.PhoneType == jurisdictionLetterDefault.SelectedLetterPhoneNumber).Phone);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Subjurisdictions_marked_IsClient_and_IsSelectForProcessing__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            TestObjects.GetNewSubjurisdiction(jurisdiction: jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            createWorkOrderResult.Subjurisdictions.ShouldNotBeNull();
            createWorkOrderResult.Subjurisdictions.Count.ShouldBeGreaterThan(0);
            createWorkOrderResult.Subjurisdictions.Count.ShouldBeEqualTo(jurisdiction.Subjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            createWorkOrderResult.LetterName.ShouldNotBeEmpty();
            createWorkOrderResult.LetterName.ShouldBeEqualTo(jurisdictionDefaultModel.LetterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayName__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            createWorkOrderResult.PayName.ShouldNotBeEmpty();
            createWorkOrderResult.PayName.ShouldBeEqualTo(jurisdictionDefaultModel.PayName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_MinimumTaxAmount__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const decimal minimumTaxAmount = 121.5m;
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.MinimumTaxAmount = minimumTaxAmount);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.MinimumTaxAmount.ShouldNotBeEmpty();
            createWorkOrderResult.MinimumTaxAmount.ShouldBeEqualTo(minimumTaxAmount.ToString());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfo_and_UsePaymentInformation_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformation = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PaymentInformation.ShouldBeEqualTo(jurisdictionLetterDefault.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfo_and_UsePaymentInformation_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformation = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PaymentInformation.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPayment_and_UseElectronicPayment_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPayment = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.ElectronicPayment.ShouldBeEqualTo(jurisdictionLetterDefault.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPayment_and_UseElectronicPayment_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPayment = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.ElectronicPayment.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPerson_and_UsePayInPerson_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPerson = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PayInPerson.ShouldBeEqualTo(jurisdictionLetterDefault.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPerson_and_UsePayInPerson_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPerson = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PayInPerson.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1_and_UseSpecialParagraph1_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph1.ShouldBeEqualTo(jurisdictionLetterDefault.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1_and_UseSpecialParagraph1_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1 = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph1.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2_and_UseSpecialParagraph2_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph2.ShouldBeEqualTo(jurisdictionLetterDefault.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2_and_UseSpecialParagraph2_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2 = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph2.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PaymentInformationSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardSpanish = "cc-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatementSpanish = creditCardSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPaymentSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.ElectronicPaymentSpanish.ShouldBeEqualTo(creditCardSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardSpanish = "cc-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatementSpanish = creditCardSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPaymentSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.ElectronicPaymentSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPersonSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPersonSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.PayInPersonSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1Spanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph1Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss2-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_false__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss2-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2Spanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.SpecialParagraph2Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactName__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ContactName.ShouldBeEqualTo(jurisdictionDefault.MassMailContactName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ContactType.ShouldBeEqualTo(jurisdictionDefault.MassMailContactType);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactEmail__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ContactEmail.ShouldBeEqualTo(jurisdictionDefault.MassMailEmail);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactPhone__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ContactPhone.ShouldBeEqualTo(jurisdictionDefault.MassMailPhoneInfo);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactFax__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ContactFax.ShouldBeEqualTo(jurisdictionDefault.MassMailFaxInfo);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxYearFilterType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.TaxYearFilterType.Key.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Key);
            createWorkOrderResult.TaxYearFilterType.Description.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsStartYear__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.TaxYearBegin.ShouldNotBeEmpty();
            createWorkOrderResult.TaxYearBegin.ShouldBeEqualTo(letterTemplateModel.TaxYearBegin);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsEndYear__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.TaxYearEnd.ShouldNotBeEmpty();
            createWorkOrderResult.TaxYearEnd.ShouldBeEqualTo(letterTemplateModel.TaxYearEnd);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_SpecificYearSelection__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.SpecificYearSelection.ShouldBeEqualTo(letterTemplateModel.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PriorYearRequirement__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.PriorYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Key);
            createWorkOrderResult.PriorYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CurrentYearRequirement__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CurrentYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Key);
            createWorkOrderResult.CurrentYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RenkimLetterCode__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.LetterCode.ShouldNotBeEmpty();
            createWorkOrderResult.LetterCode.ShouldBeEqualTo(letterTemplateModel.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.CannotHaveTaxesBefore.ShouldNotBeEmpty();
            createWorkOrderResult.CannotHaveTaxesBefore.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.CannotHaveTaxesAfter.ShouldNotBeEmpty();
            createWorkOrderResult.CannotHaveTaxesAfter.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MostRecentTaxesAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.MostRecentTaxesAfter.ShouldNotBeEmpty();
            createWorkOrderResult.MostRecentTaxesAfter.ShouldBeEqualTo(letterTemplateModel.MostRecentTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PropertyTypes__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.PropertyTypes.ShouldNotBeNull();
            createWorkOrderResult.PropertyTypes.Any().ShouldBeTrue();
            createWorkOrderResult.PropertyTypes.ShouldContainAll(letterTemplateModel.PropertyTypes);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.RealTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.RealTaxBefore.ShouldBeEqualTo(letterTemplateModel.RealTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.RealTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.RealTaxAfter.ShouldBeEqualTo(letterTemplateModel.RealTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.PersonalTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.PersonalTaxBefore.ShouldBeEqualTo(letterTemplateModel.PersonalTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.PersonalTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.PersonalTaxAfter.ShouldBeEqualTo(letterTemplateModel.PersonalTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.OilTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.OilTaxBefore.ShouldBeEqualTo(letterTemplateModel.OilTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.OilTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.OilTaxAfter.ShouldBeEqualTo(letterTemplateModel.OilTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.MobileHomeTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.MobileHomeTaxBefore.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.MobileHomeTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.MobileHomeTaxAfter.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.OtherTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.OtherTaxBefore.ShouldBeEqualTo(letterTemplateModel.OtherTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.OtherTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.OtherTaxAfter.ShouldBeEqualTo(letterTemplateModel.OtherTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxBefore__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.UnknownTaxBefore.ShouldNotBeEmpty();
            createWorkOrderResult.UnknownTaxBefore.ShouldBeEqualTo(letterTemplateModel.UnknownTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxAfter__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.UnknownTaxAfter.ShouldNotBeEmpty();
            createWorkOrderResult.UnknownTaxAfter.ShouldBeEqualTo(letterTemplateModel.UnknownTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.HalfPayType.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Key);
            createWorkOrderResult.HalfPayType.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayInclude__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.HalfPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Key);
            createWorkOrderResult.HalfPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayType__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.QuarterPayType.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Key);
            createWorkOrderResult.QuarterPayType.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayInclude__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.QuarterPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Key);
            createWorkOrderResult.QuarterPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NonDelinquentTaxRecords__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.NonDelinquentTaxRecords.ShouldBeEqualTo(letterTemplateModel.NonDelinquentTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NotSubjectToAttorneyFees__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(letterTemplateModel.NotSubjectToAttorneyFees);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_Holds__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.Holds.ShouldNotBeNull();
            createWorkOrderResult.Holds.Any().ShouldBeTrue();

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            createWorkOrderResult.Holds.ShouldContainAll(letterTemplateModel.Holds);

            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            createWorkOrderResult.Holds.ShouldContainAll(jurisdictionDefaultModel.Holds);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxCodeYear__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.TaxCodeYear = "2024";
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.TaxCodeYear.ShouldBeEqualTo(letterTemplateModel.TaxCodeYear);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxCodeDate__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.TaxCodeDate = new DateTime(2024, 12, 2).ToIso8601String();
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.TaxCodeDate.ShouldBeEqualTo(letterTemplateModel.TaxCodeDate);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_DeadlineDate__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.DeadlineDate = new DateTime(2024, 12, 2).ToIso8601String();
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.DeadlineDate.ShouldBeEqualTo(letterTemplateModel.DeadlineDate);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CalculateDeadlineDate_set_to_true__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.CalculateDeadlineDate = true;
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.DeadlineDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_LetterNameSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_IncludeSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.Id.ShouldNotBeNull();
            createWorkOrderResult.Id.ShouldNotBeEmpty();
            createWorkOrderResult.Id.ShouldNotContain("/"); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionLetterDefaultId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(jurisdictionLetterDefault.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_MinimumTaxAmount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.MinimumTaxAmount.ShouldBeEqualTo(jurisdictionLetterDefault.MinimumTaxAmount);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_MaxAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.MaxAccounts.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Judgments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.Judgments.Key.ShouldBeEqualTo(setupResult.Judgments);
            var setupResultJudgments = IncludeExcludeOnly.GetFor(setupResult.Judgments);
            createWorkOrderResult.Judgments.Description.ShouldBeEqualTo(setupResultJudgments.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeBankruptcyAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.IncludeBankruptcyAccounts.ShouldBeEqualTo(setupResult.IncludeBankruptcyAccounts);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ActiveSuits()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.ActiveSuits.Key.ShouldBeEqualTo(setupResult.ActiveSuits);
            var setupResultActiveSuits = IncludeExcludeOnly.GetFor(setupResult.ActiveSuits);
            createWorkOrderResult.ActiveSuits.Description.ShouldBeEqualTo(setupResultActiveSuits.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CorrectionNotice()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CorrectionNotice.ShouldBeEqualTo(setupResult.CorrectionNotice);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationMonth()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 8, 21));
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CalculationMonth.ShouldBeEqualTo(setupResult.CalculationMonth);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationYear()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 8, 21));
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CalculationYear.ShouldBeEqualTo(setupResult.CalculationYear);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_NumberOfMonths()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.NumberOfMonths.ShouldBeEqualTo(setupResult.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 18));
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.LetterDate.ShouldBeEqualTo(setupResult.LetterDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CutoffDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CutoffDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeadlineDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 18));
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.DeadlineDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.TaxCodeDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.TaxCodeYear.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Returns()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.Returns.Key.ShouldBeEqualTo(setupResult.Returns);
            var setupResultReturns = IncludeExcludeOnly.GetFor(setupResult.Returns);
            createWorkOrderResult.Returns.Description.ShouldBeEqualTo(setupResultReturns.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeInvalidNames()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.IncludeInvalidNames.ShouldBeEqualTo(setupResult.IncludeInvalidNames);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplateName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.LetterTemplateName.ShouldBeEqualTo(setupResult.LetterTemplateName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FilterBySubjurisdiction()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.FilterBySubjurisdiction.Key.ShouldBeEqualTo(setupResult.FilterBySubjurisdiction);
            var setupResultFilterBySubjurisdiction = RequireExcludeNone.GetFor(setupResult.FilterBySubjurisdiction);
            createWorkOrderResult.FilterBySubjurisdiction.Description.ShouldBeEqualTo(setupResultFilterBySubjurisdiction.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RequireExcludeAccountsSubjurisdictions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.RequireExcludeAccountsSubjurisdictions.ShouldNotBeNull();
            createWorkOrderResult.RequireExcludeAccountsSubjurisdictions.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_UpdateCompleteDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.UpdateCompleteDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JobCompleteDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.JobCompleteDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CollectorNameAndTitle()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.CollectorNameAndTitle.ShouldBeEqualTo(setupResult.CollectorNameAndTitle);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Instructions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.Instructions.ShouldBeEqualTo(setupResult.Instructions??"");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.Comments.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxAmountGreaterThan()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            createWorkOrderResult.TaxAmountGreaterThan.ShouldBeEqualTo(setupResult.TaxAmountGreaterThan);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_HasFiles()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.HasFiles.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_return_empty_Events()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.Events.ShouldNotBeNull();
            createWorkOrderResult.Events.ShouldBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_return_empty_EventComments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.EventComments.ShouldNotBeNull();
            createWorkOrderResult.EventComments.ShouldBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CurrentTaxYear()
        {
            var currentDate = new DateTime(2024, 6, 26);
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(currentDate);

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.CurrentTaxYear.ShouldBeEqualTo((currentDate.Year - 1).ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_return_default_DateMailed()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            createWorkOrderResult.DateMailed.ShouldBeNull();
        }
    }
}