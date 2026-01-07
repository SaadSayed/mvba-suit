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
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderEvents
{
    [TestFixture]
    public class When_asked_to_Get_when_no_mailing_has_been_generated : SubcutaneousIntegrationTestBase
    {
        private static string AddWorkOrderEvent(WorkOrderModel createWorkOrderResult)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var workOrder = mediator.GetWorkOrderByWorkOrderNumber(createWorkOrderResult.Id);
            workOrder.ShouldNotBeNull();
            workOrder.Events = new List<WorkOrderEvent>();
            var workOrderEvent = new WorkOrderEvent
            {
                TransactionDate = new DateTime(2024, 6, 24)
            };
            workOrder.Events.Add(workOrderEvent);
            IoCUtility.GetInstance<IRavenDbSaveService>().Save(workOrder);
            return workOrderEvent.CreateId(workOrder.Number);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.JurisdictionName.ShouldNotBeEmpty();
            getResult.JurisdictionName.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Code__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            
            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.JurisdictionCode.ShouldNotBeEmpty();
            getResult.JurisdictionCode.ShouldBeEqualTo(jurisdiction.JurisdictionCode);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultReturnAddressType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            getResult.ReturnAddress.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            getResult.ReturnAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.ReturnAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultReturnAddressType.Key);
            getResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterheadAddressType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            getResult.LetterheadAddress.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            getResult.LetterheadAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.LetterheadAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultLetterheadAddressType.Key);
            getResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterPhoneNumberType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterPhone.ShouldNotBeNull();
            getResult.LetterPhone.ShouldNotBeEmpty();
            getResult.LetterPhone.ShouldBeEqualTo(createWorkOrderResult.LetterPhone);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Subjurisdictions_marked_IsClient_and_IsSelectForProcessing__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
            TestObjects.GetNewSubjurisdiction(jurisdiction: jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);

            getResult.Subjurisdictions.ShouldNotBeNull();
            getResult.Subjurisdictions.Count.ShouldBeGreaterThan(0);
            getResult.Subjurisdictions.Count.ShouldBeEqualTo(jurisdiction.Subjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.LetterName.ShouldNotBeEmpty();
            getResult.LetterName.ShouldBeEqualTo(jurisdictionDefaultModel.LetterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.PayName.ShouldNotBeEmpty();
            getResult.PayName.ShouldBeEqualTo(jurisdictionDefaultModel.PayName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfo__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformation = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PaymentInformation.ShouldBeEqualTo(jurisdictionLetterDefault.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPayment__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPayment = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ElectronicPayment.ShouldBeEqualTo(jurisdictionLetterDefault.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPerson__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPerson = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PayInPerson.ShouldBeEqualTo(jurisdictionLetterDefault.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph1.ShouldBeEqualTo(jurisdictionLetterDefault.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph2.ShouldBeEqualTo(jurisdictionLetterDefault.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterNameSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }
        
        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }
        
        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish_and_UsePaymentInformationSpanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformationSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PaymentInformationSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardSpanish = "cc-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatementSpanish = creditCardSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPaymentSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ElectronicPaymentSpanish.ShouldBeEqualTo(creditCardSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPaymentSpanish_and_UseElectronicPaymentSpanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardSpanish = "cc-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatementSpanish = creditCardSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPaymentSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ElectronicPaymentSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPersonSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonSpanish_and_UsePayInPersonSpanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPersonSpanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PayInPersonSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1Spanish_and_UseSpecialParagraph1Spanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1Spanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph1Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_true__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2Spanish_and_UseSpecialParagraph2Spanish_is_false__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2Spanish = false;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.SpecialParagraph2Spanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);

            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactName.ShouldBeEqualTo(jurisdictionDefault.MassMailContactName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactType.ShouldBeEqualTo(jurisdictionDefault.MassMailContactType);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactEmail__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);

            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactEmail.ShouldBeEqualTo(jurisdictionDefault.MassMailEmail);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactPhone__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactPhone.ShouldBeEqualTo(jurisdictionDefault.MassMailPhoneInfo);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactFax__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            // ReSharper disable once PossibleNullReferenceException
            getResult.ContactFax.ShouldBeEqualTo(jurisdictionDefault.MassMailFaxInfo);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxYearFilterType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.TaxYearFilterType.Key.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Key);
            getResult.TaxYearFilterType.Description.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsStartYear__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.TaxYearBegin.ShouldNotBeEmpty();
            getResult.TaxYearBegin.ShouldBeEqualTo(letterTemplateModel.TaxYearBegin);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsEndYear__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.TaxYearEnd.ShouldNotBeEmpty();
            getResult.TaxYearEnd.ShouldBeEqualTo(letterTemplateModel.TaxYearEnd);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_SpecificYearSelection__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.SpecificYearSelection.ShouldBeEqualTo(letterTemplateModel.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PriorYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.PriorYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Key);
            getResult.PriorYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CurrentYearRequirement__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.CurrentYearRequirement.Key.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Key);
            getResult.CurrentYearRequirement.Description.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.CannotHaveTaxesBefore.ShouldNotBeEmpty();
            getResult.CannotHaveTaxesBefore.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.CannotHaveTaxesAfter.ShouldNotBeEmpty();
            getResult.CannotHaveTaxesAfter.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MostRecentTaxesAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MostRecentTaxesAfter.ShouldNotBeEmpty();
            getResult.MostRecentTaxesAfter.ShouldBeEqualTo(letterTemplateModel.MostRecentTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PropertyTypes__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PropertyTypes.ShouldNotBeNull();
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.PropertyTypes.Any().ShouldBeTrue();
            getResult.PropertyTypes.ShouldContainAll(letterTemplateModel.PropertyTypes);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.RealTaxBefore.ShouldNotBeEmpty();
            getResult.RealTaxBefore.ShouldBeEqualTo(letterTemplateModel.RealTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.RealTaxAfter.ShouldNotBeEmpty();
            getResult.RealTaxAfter.ShouldBeEqualTo(letterTemplateModel.RealTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PersonalTaxBefore.ShouldNotBeEmpty();
            getResult.PersonalTaxBefore.ShouldBeEqualTo(letterTemplateModel.PersonalTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.PersonalTaxAfter.ShouldNotBeEmpty();
            getResult.PersonalTaxAfter.ShouldBeEqualTo(letterTemplateModel.PersonalTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OilTaxBefore.ShouldNotBeEmpty();
            getResult.OilTaxBefore.ShouldBeEqualTo(letterTemplateModel.OilTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OilTaxAfter.ShouldNotBeEmpty();
            getResult.OilTaxAfter.ShouldBeEqualTo(letterTemplateModel.OilTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MobileHomeTaxBefore.ShouldNotBeEmpty();
            getResult.MobileHomeTaxBefore.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.MobileHomeTaxAfter.ShouldNotBeEmpty();
            getResult.MobileHomeTaxAfter.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OtherTaxBefore.ShouldNotBeEmpty();
            getResult.OtherTaxBefore.ShouldBeEqualTo(letterTemplateModel.OtherTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.OtherTaxAfter.ShouldNotBeEmpty();
            getResult.OtherTaxAfter.ShouldBeEqualTo(letterTemplateModel.OtherTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxBefore__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.UnknownTaxBefore.ShouldNotBeEmpty();
            getResult.UnknownTaxBefore.ShouldBeEqualTo(letterTemplateModel.UnknownTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxAfter__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.UnknownTaxAfter.ShouldNotBeEmpty();
            getResult.UnknownTaxAfter.ShouldBeEqualTo(letterTemplateModel.UnknownTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.HalfPayType.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Key);
            getResult.HalfPayType.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayInclude__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.HalfPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Key);
            getResult.HalfPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayType__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.QuarterPayType.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Key);
            getResult.QuarterPayType.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayInclude__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.QuarterPayInclude.Key.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Key);
            getResult.QuarterPayInclude.Description.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NonDelinquentTaxRecords__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.NonDelinquentTaxRecords.ShouldBeEqualTo(letterTemplateModel.NonDelinquentTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NotSubjectToAttorneyFees__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(letterTemplateModel.NotSubjectToAttorneyFees);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_Holds__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Holds.ShouldNotBeNull();
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.Holds.Any().ShouldBeTrue();

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            getResult.Holds.ShouldContainAll(letterTemplateModel.Holds);

            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            getResult.Holds.ShouldContainAll(jurisdictionDefaultModel.Holds);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionLetterDefaultId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(createWorkOrderResult.JurisdictionLetterDefaultId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_MaxAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.MaxAccounts.ShouldBeEqualTo(createWorkOrderResult.MaxAccounts);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Judgments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Judgments.Key.ShouldBeEqualTo(createWorkOrderResult.Judgments.Key);
            getResult.Judgments.Description.ShouldBeEqualTo(createWorkOrderResult.Judgments.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeBankruptcyAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.IncludeBankruptcyAccounts.ShouldBeEqualTo(createWorkOrderResult.IncludeBankruptcyAccounts);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ActiveSuits()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ActiveSuits.Key.ShouldBeEqualTo(createWorkOrderResult.ActiveSuits.Key);
            getResult.ActiveSuits.Description.ShouldBeEqualTo(createWorkOrderResult.ActiveSuits.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CorrectionNotice()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CorrectionNotice.ShouldBeEqualTo(createWorkOrderResult.CorrectionNotice);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationMonth()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CalculationMonth.ShouldBeEqualTo(createWorkOrderResult.CalculationMonth);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CalculationYear.ShouldBeEqualTo(createWorkOrderResult.CalculationYear);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_NumberOfMonths()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.NumberOfMonths.ShouldBeEqualTo(createWorkOrderResult.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterDate.ShouldBeEqualTo(createWorkOrderResult.LetterDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxCodeDate.ShouldBeEqualTo(createWorkOrderResult.TaxCodeDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxCodeYear.ShouldBeEqualTo(createWorkOrderResult.TaxCodeYear);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Returns()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Returns.Key.ShouldBeEqualTo(createWorkOrderResult.Returns.Key);
            getResult.Returns.Description.ShouldBeEqualTo(createWorkOrderResult.Returns.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeInvalidNames()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.IncludeInvalidNames.ShouldBeEqualTo(createWorkOrderResult.IncludeInvalidNames);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FilterBySubjurisdiction()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.FilterBySubjurisdiction.Key.ShouldBeEqualTo(createWorkOrderResult.FilterBySubjurisdiction.Key);
            getResult.FilterBySubjurisdiction.Description.ShouldBeEqualTo(createWorkOrderResult.FilterBySubjurisdiction.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RequireExcludeAccountsSubjurisdictions()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.RequireExcludeAccountsSubjurisdictions.ShouldNotBeNull();
            getResult.RequireExcludeAccountsSubjurisdictions.Count.ShouldBeEqualTo(createWorkOrderResult.RequireExcludeAccountsSubjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comments()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Comments = "foo";
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Comments.ShouldBeEqualTo(updateWorkOrderRequest.Comments);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxAmountGreaterThan()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TaxAmountGreaterThan.ShouldBeEqualTo(createWorkOrderResult.TaxAmountGreaterThan);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterTemplate.ShouldBeEqualTo(input.LetterTemplateId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Insolvent()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Insolvent.ShouldBeEqualTo("exclude");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Canceled()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Canceled.ShouldBeEqualTo("exclude");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Paid()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Paid.ShouldBeEqualTo("exclude");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RunType()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.RunType.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_WorkOrderNumber()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.WorkOrderNumber.ShouldBeEqualTo(createWorkOrderResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Operator()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Operator.ShouldBeEqualTo(IoCUtility.GetInstance<IMediator>().CurrentUser().Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TransactionDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 25));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            var workOrder = IoCUtility.GetInstance<IMediator>().GetWorkOrderByWorkOrderNumber(createWorkOrderResult.Id);
            // ReSharper disable once AssignNullToNotNullAttribute
            var @event = workOrder.Events.Single();
            var eventTransactionDate = @event.TransactionDate;

            getResult.TransactionDate.ShouldBeEqualTo(eventTransactionDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EventTotals()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.EventTotals.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PropertyCount.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.LetterCount.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalBaseTax()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TotalBaseTax.ShouldBeEqualTo(0.0m.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalCalculatedTax()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.TotalCalculatedTax.ShouldBeEqualTo(0.0m.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DataloadEventName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.DataloadEventName.ShouldBeEqualTo("n/a");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnvelopeCount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.EnvelopeCount.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BatchLabel()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.BatchKey.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.PropertyAccounts.ShouldNotBeNull();
            getResult.PropertyAccounts.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CurrentYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CurrentYear.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.Id.ShouldBeEqualTo(workOrderEventId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CutoffDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CutoffDate = new DateTime(2024, 12, 2).ToIso8601String();
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CutoffDate.ShouldBeEqualTo(updateWorkOrderRequest.CutoffDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeadlineDate()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.DeadlineDate = new DateTime(2024, 12, 2).ToIso8601String();
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.DeadlineDate.ShouldBeEqualTo(letterTemplateModel.DeadlineDate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CurrentTaxYear()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.DeadlineDate = new DateTime(2024, 12, 2).ToIso8601String();
            SubcutaneousLetterTemplatesControllerWrapper.Update(letterTemplateModel);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEventId = AddWorkOrderEvent(createWorkOrderResult);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.CurrentTaxYear.ShouldBeEqualTo(createWorkOrderResult.CurrentTaxYear);
        }
    }
}