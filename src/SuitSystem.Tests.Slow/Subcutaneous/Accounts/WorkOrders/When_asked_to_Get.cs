using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Jurisdiction.Key.ShouldBeEqualTo(jurisdiction.Key);
            getResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_County__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.County.Key.ShouldBeEqualTo(jurisdiction.County.Key);
            getResult.County.Description.ShouldBeEqualTo(jurisdiction.County.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_BranchOffice_Name__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            // ReSharper disable once PossibleNullReferenceException
            getResult.BranchOffice.Key.ShouldBeEqualTo(jurisdiction.BranchOffice.Key);
            getResult.BranchOffice.Description.ShouldBeEqualTo(jurisdiction.BranchOffice.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_FieldOffice_Name__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            // ReSharper disable once PossibleNullReferenceException
            getResult.FieldOffice.Key.ShouldBeEqualTo(jurisdiction.FieldOffice.Key);
            getResult.FieldOffice.Description.ShouldBeEqualTo(jurisdiction.FieldOffice.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_SigningAttorney_Name__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            // ReSharper disable once PossibleNullReferenceException
            getResult.SigningAttorney.Key.ShouldBeEqualTo(jurisdiction.SigningAttorney.Key);
            getResult.SigningAttorney.Description.ShouldBeEqualTo(jurisdiction.SigningAttorney.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_LegalAssistant_Name__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            // ReSharper disable once PossibleNullReferenceException
            getResult.LegalAssistant.Key.ShouldBeEqualTo(jurisdiction.LegalAssistant.Key);
            getResult.LegalAssistant.Description.ShouldBeEqualTo(jurisdiction.LegalAssistant.Name);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultReturnAddressType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            getResult.ReturnAddress.ShouldNotBeNull();
            getResult.ReturnAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.ReturnAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultReturnAddressType.Key);
            getResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterheadAddressType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            getResult.LetterheadAddress.ShouldNotBeNull();
            getResult.LetterheadAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.LetterheadAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultLetterheadAddressType.Key);
            getResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterPhoneNumberType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.LetterPhone.ShouldNotBeNull();
            getResult.LetterPhone.ShouldNotBeEmpty();
            getResult.LetterPhone.ShouldBeEqualTo(createWorkOrderResult.LetterPhone);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Subjurisdictions_marked_IsClient_and_IsSelectForProcessing__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            TestObjects.GetNewSubjurisdiction(jurisdiction: jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);

            getResult.Subjurisdictions.ShouldNotBeNull();
            getResult.Subjurisdictions.Count.ShouldBeGreaterThan(0);
            getResult.Subjurisdictions.Count.ShouldBeEqualTo(jurisdiction.Subjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.LetterName.ShouldNotBeEmpty();
            getResult.LetterName.ShouldBeEqualTo(jurisdictionDefaultModel.LetterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.PayName.ShouldNotBeEmpty();
            getResult.PayName.ShouldBeEqualTo(jurisdictionDefaultModel.PayName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfo__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id); 
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.PaymentInformation.ShouldBeEqualTo(setupResult.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPayment__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ElectronicPayment.ShouldBeEqualTo(setupResult.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPerson__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.PayInPerson.ShouldBeEqualTo(setupResult.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.SpecialParagraph1.ShouldBeEqualTo(setupResult.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.SpecialParagraph2.ShouldBeEqualTo(setupResult.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterNameSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }
        
        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id); 
            getResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }
        
        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id); 
            getResult.PaymentInformationSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_true__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.ElectronicPaymentSpanish.ShouldBeEqualTo(creditCardSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_false__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.ElectronicPaymentSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_true__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_false__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.PayInPersonSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_true__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_false__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.SpecialParagraph1Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_true__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_false__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.SpecialParagraph2Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactName.ShouldBeEqualTo(setupResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactType.ShouldBeEqualTo(setupResult.ContactType);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactEmail__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactEmail.ShouldBeEqualTo(setupResult.ContactEmail);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactPhone__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactPhone.ShouldBeEqualTo(setupResult.ContactPhone);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactFax__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactFax.ShouldBeEqualTo(setupResult.ContactFax);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxYearFilterType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.TaxYearFilterType.Key.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Key);
            getResult.TaxYearFilterType.Description.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsStartYear__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.TaxYearBegin.ShouldNotBeEmpty();
            getResult.TaxYearBegin.ShouldBeEqualTo(letterTemplateModel.TaxYearBegin);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsEndYear__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.TaxYearEnd.ShouldNotBeEmpty();
            getResult.TaxYearEnd.ShouldBeEqualTo(letterTemplateModel.TaxYearEnd);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_SpecificYearSelection__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.SpecificYearSelection.ShouldBeEqualTo(letterTemplateModel.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PriorYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.PriorYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Key);
            getResult.PriorYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CurrentYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.CurrentYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Key);
            getResult.CurrentYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RenkimLetterCode__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.LetterCode.ShouldNotBeEmpty();
            getResult.LetterCode.ShouldBeEqualTo(letterTemplateModel.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.CannotHaveTaxesBefore.ShouldNotBeEmpty();
            getResult.CannotHaveTaxesBefore.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.CannotHaveTaxesAfter.ShouldNotBeEmpty();
            getResult.CannotHaveTaxesAfter.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MostRecentTaxesAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MostRecentTaxesAfter.ShouldNotBeEmpty();
            getResult.MostRecentTaxesAfter.ShouldBeEqualTo(letterTemplateModel.MostRecentTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PropertyTypes__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PropertyTypes.ShouldNotBeNull();
            getResult.PropertyTypes.Any().ShouldBeTrue();
            getResult.PropertyTypes.ShouldContainAll(letterTemplateModel.PropertyTypes);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.RealTaxBefore.ShouldNotBeEmpty();
            getResult.RealTaxBefore.ShouldBeEqualTo(letterTemplateModel.RealTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.RealTaxAfter.ShouldNotBeEmpty();
            getResult.RealTaxAfter.ShouldBeEqualTo(letterTemplateModel.RealTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PersonalTaxBefore.ShouldNotBeEmpty();
            getResult.PersonalTaxBefore.ShouldBeEqualTo(letterTemplateModel.PersonalTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PersonalTaxAfter.ShouldNotBeEmpty();
            getResult.PersonalTaxAfter.ShouldBeEqualTo(letterTemplateModel.PersonalTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OilTaxBefore.ShouldNotBeEmpty();
            getResult.OilTaxBefore.ShouldBeEqualTo(letterTemplateModel.OilTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OilTaxAfter.ShouldNotBeEmpty();
            getResult.OilTaxAfter.ShouldBeEqualTo(letterTemplateModel.OilTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MobileHomeTaxBefore.ShouldNotBeEmpty();
            getResult.MobileHomeTaxBefore.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MobileHomeTaxAfter.ShouldNotBeEmpty();
            getResult.MobileHomeTaxAfter.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OtherTaxBefore.ShouldNotBeEmpty();
            getResult.OtherTaxBefore.ShouldBeEqualTo(letterTemplateModel.OtherTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OtherTaxAfter.ShouldNotBeEmpty();
            getResult.OtherTaxAfter.ShouldBeEqualTo(letterTemplateModel.OtherTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.UnknownTaxBefore.ShouldNotBeEmpty();
            getResult.UnknownTaxBefore.ShouldBeEqualTo(letterTemplateModel.UnknownTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.UnknownTaxAfter.ShouldNotBeEmpty();
            getResult.UnknownTaxAfter.ShouldBeEqualTo(letterTemplateModel.UnknownTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.HalfPayType.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Key);
            getResult.HalfPayType.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayInclude__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.HalfPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Key);
            getResult.HalfPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_IncludeSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.QuarterPayType.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Key);
            getResult.QuarterPayType.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayInclude__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.QuarterPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Key);
            getResult.QuarterPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NonDelinquentTaxRecords__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.NonDelinquentTaxRecords.ShouldBeEqualTo(letterTemplateModel.NonDelinquentTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NotSubjectToAttorneyFees__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(letterTemplateModel.NotSubjectToAttorneyFees);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_Holds__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Holds.ShouldNotBeNull();
            getResult.Holds.Any().ShouldBeTrue();

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.Holds.ShouldContainAll(letterTemplateModel.Holds);

            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.Holds.ShouldContainAll(jurisdictionDefaultModel.Holds);
        }

        [Test][Retry(2)]
        public void Given_WorkOrder_has_MailedDate__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.DateMailed.ShouldBeEqualTo("");

            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.DateMailed = Common.GetRandomDate();
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.DateMailed.ShouldBeEqualTo(updateWorkOrderRequest.DateMailed.TryGetDate().ToIso8601String());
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Id.ShouldBeEqualTo(createWorkOrderResult.Id);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(createWorkOrderResult.JurisdictionLetterDefaultId);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.MinimumTaxAmount.ShouldBeEqualTo(createWorkOrderResult.MinimumTaxAmount);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.MaxAccounts.ShouldBeEqualTo(createWorkOrderResult.MaxAccounts);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Judgments.Key.ShouldBeEqualTo(createWorkOrderResult.Judgments.Key);
            getResult.Judgments.Description.ShouldBeEqualTo(createWorkOrderResult.Judgments.Description);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.IncludeBankruptcyAccounts.ShouldBeEqualTo(createWorkOrderResult.IncludeBankruptcyAccounts);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.ActiveSuits.Key.ShouldBeEqualTo(createWorkOrderResult.ActiveSuits.Key);
            getResult.ActiveSuits.Description.ShouldBeEqualTo(createWorkOrderResult.ActiveSuits.Description);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CorrectionNotice.ShouldBeEqualTo(createWorkOrderResult.CorrectionNotice);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationMonth()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CalculationMonth.ShouldBeEqualTo(createWorkOrderResult.CalculationMonth);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CalculationYear.ShouldBeEqualTo(createWorkOrderResult.CalculationYear);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.NumberOfMonths.ShouldBeEqualTo(createWorkOrderResult.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.LetterDate.ShouldBeEqualTo(createWorkOrderResult.LetterDate);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CutoffDate.ShouldBeEqualTo(createWorkOrderResult.CutoffDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeadlineDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.DeadlineDate.ShouldBeEqualTo(createWorkOrderResult.DeadlineDate);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.TaxCodeDate.ShouldBeEqualTo(createWorkOrderResult.TaxCodeDate);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.TaxCodeYear.ShouldBeEqualTo(createWorkOrderResult.TaxCodeYear);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Returns.Key.ShouldBeEqualTo(createWorkOrderResult.Returns.Key);
            getResult.Returns.Description.ShouldBeEqualTo(createWorkOrderResult.Returns.Description);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.IncludeInvalidNames.ShouldBeEqualTo(createWorkOrderResult.IncludeInvalidNames);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            getResult.LetterTemplateName.ShouldBeEqualTo(setupResult.LetterTemplateName);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.FilterBySubjurisdiction.Key.ShouldBeEqualTo(createWorkOrderResult.FilterBySubjurisdiction.Key);
            getResult.FilterBySubjurisdiction.Description.ShouldBeEqualTo(createWorkOrderResult.FilterBySubjurisdiction.Description);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.RequireExcludeAccountsSubjurisdictions.ShouldNotBeNull();
            getResult.RequireExcludeAccountsSubjurisdictions.Count.ShouldBeEqualTo(createWorkOrderResult.RequireExcludeAccountsSubjurisdictions.Count);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.UpdateCompleteDate.ShouldBeEqualTo(createWorkOrderResult.UpdateCompleteDate);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.JobCompleteDate.ShouldBeEqualTo(createWorkOrderResult.JobCompleteDate);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CollectorNameAndTitle.ShouldBeEqualTo(createWorkOrderResult.CollectorNameAndTitle);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Instructions.ShouldBeEqualTo(createWorkOrderResult.Instructions);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Comments.ShouldBeEqualTo(createWorkOrderResult.Comments);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.TaxAmountGreaterThan.ShouldBeEqualTo(createWorkOrderResult.TaxAmountGreaterThan);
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.HasFiles.ShouldBeEqualTo(createWorkOrderResult.HasFiles);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Events()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var mediator = IoCUtility.GetInstance<IMediator>();
            var workOrder = mediator.GetWorkOrderByWorkOrderNumber(createWorkOrderResult.Id);
            workOrder.ShouldNotBeNull();
            workOrder.Events = new List<WorkOrderEvent>();
            workOrder.Events.Add(new WorkOrderEvent
            {
                TransactionDate = new DateTime(2024, 6, 24)
            });
            IoCUtility.GetInstance<IRavenDbSaveService>().Save(workOrder);

            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.Events.ShouldNotBeNull();
            getResult.Events.Count.ShouldBeEqualTo(1);
            var eventModel = getResult.Events.First();
            var workOrderEvent = workOrder.Events.First();
            eventModel.Id.ShouldBeEqualTo(workOrderEvent.CreateId(createWorkOrderResult.Id));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EventComments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event comment
            var mediator = IoCUtility.GetInstance<IMediator>();
            var workOrder = mediator.GetWorkOrderByWorkOrderNumber(createWorkOrderResult.Id);
            workOrder.ShouldNotBeNull();
            workOrder.Events = new List<WorkOrderEvent>();
            workOrder.Events.Add(new WorkOrderEvent
            {
                Comments = "Boo",
                TransactionDate = new DateTime(2024, 6, 24)
            });
            IoCUtility.GetInstance<IRavenDbSaveService>().Save(workOrder);

            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.EventComments.ShouldNotBeNull();
            var commentModel = getResult.EventComments.First();
            var workOrderEvent = workOrder.Events.First();
            commentModel.Comment.ShouldBeEqualTo(workOrderEvent.Comments);
            commentModel.TransactionDate.ShouldBeEqualTo(workOrderEvent.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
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
            var getResult = SubcutaneousWorkOrdersControllerWrapper.Get(createWorkOrderResult.Id);
            getResult.CurrentTaxYear.ShouldBeEqualTo((currentDate.Year - 1).ToString());
        }
    }
}