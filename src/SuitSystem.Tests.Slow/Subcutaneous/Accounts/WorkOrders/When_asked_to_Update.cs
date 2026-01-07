using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {

        [Test][Retry(2)]
        public void Given_success__should_populate_Id_on_the_result()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Id.ShouldBeEqualTo(updateWorkOrderRequest.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionLetterDefaultId_on_the_result()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(jurisdictionLetterDefault.Id);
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.LetterTemplateName.ShouldBeEqualTo(setupResult.LetterTemplateName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.ContactName.ShouldBeEqualTo(setupResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactType()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.ContactType.ShouldBeEqualTo(setupResult.ContactType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactEmail()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.ContactEmail.ShouldBeEqualTo(setupResult.ContactEmail);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactPhone()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.ContactPhone.ShouldBeEqualTo(setupResult.ContactPhone);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactFax()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.ContactFax.ShouldBeEqualTo(setupResult.ContactFax);
        }

        [Test][Retry(2)]
        public void Given_ReturnAddress_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.ReturnAddress = new RequestUsAddressModel
            {
                CareOf = "Mary Jones",
                Street = "123 Main St",
                City = "Elkhart",
                StateKey = State.Indiana.Key,
                ZipCode = "54123",
                ZipPlus = "3321"
            };
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(updateWorkOrderRequest.ReturnAddress.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_LetterheadAddress_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.LetterheadAddress = new RequestUsAddressModel
            {
                CareOf = "Bob Jones",
                Street = "331 Main St",
                City = "Elkhart",
                StateKey = State.Indiana.Key,
                ZipCode = "54123",
                ZipPlus = "3321"
            };
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(updateWorkOrderRequest.LetterheadAddress.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_LetterPhone_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.LetterPhone = "512 584 2992 x 21";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.LetterPhone.ShouldBeEqualTo(updateWorkOrderRequest.LetterPhone);
        }

        [Test][Retry(2)]
        public void Given_success_should_populate_PayName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.PayName.ShouldBeEqualTo(setupResult.PayName);
        }

        [Test][Retry(2)]
        public void Given_PaymentInformation_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PaymentInformation = "Bob Crab";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PaymentInformation.ShouldBeEqualTo(updateWorkOrderRequest.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_ElectronicPayment_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.ElectronicPayment = "Visa";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.ElectronicPayment.ShouldBeEqualTo(updateWorkOrderRequest.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_PayInPerson_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PayInPerson = "Round Rock";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PayInPerson.ShouldBeEqualTo(updateWorkOrderRequest.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_SpecialParagraph1_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.SpecialParagraph1 = "woo";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.SpecialParagraph1.ShouldBeEqualTo(updateWorkOrderRequest.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_SpecialParagraph2_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.SpecialParagraph2 = "yep";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.SpecialParagraph2.ShouldBeEqualTo(updateWorkOrderRequest.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_PaymentInformationSpanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PaymentInformationSpanish = "Bob Crab";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PaymentInformationSpanish.ShouldBeEqualTo(updateWorkOrderRequest.PaymentInformationSpanish);
        }

        [Test][Retry(2)]
        public void Given_ElectronicPaymentSpanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.ElectronicPaymentSpanish = "Visa";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.ElectronicPaymentSpanish.ShouldBeEqualTo(updateWorkOrderRequest.ElectronicPaymentSpanish);
        }

        [Test][Retry(2)]
        public void Given_PayInPersonSpanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PayInPersonSpanish = "Round Rock";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PayInPersonSpanish.ShouldBeEqualTo(updateWorkOrderRequest.PayInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_SpecialParagraph1Spanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.SpecialParagraph1Spanish = "woo";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.SpecialParagraph1Spanish.ShouldBeEqualTo(updateWorkOrderRequest.SpecialParagraph1Spanish);
        }

        [Test][Retry(2)]
        public void Given_SpecialParagraph2Spanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.SpecialParagraph2Spanish = "yep";
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.SpecialParagraph2Spanish.ShouldBeEqualTo(updateWorkOrderRequest.SpecialParagraph2Spanish);
        }

        [Test][Retry(2)]
        public void Given_success_should_populate_MinimumTaxAmount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.MinimumTaxAmount.ShouldBeEqualTo(setupResult.MinimumTaxAmount);
        }

        [Test][Retry(2)]
        public void Given_success_should_populate_MaxAccounts()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.MaxAccounts.ShouldBeEqualTo("25");
        }
        
        [Test][Retry(2)]
        public void Given_TaxYearFilterType_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.TaxYearFilterType = Common.GetRandomFrom<TaxYearFilterType>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.TaxYearFilterType.Key.ShouldBeEqualTo(updateWorkOrderRequest.TaxYearFilterType);
            var taxYearFilterType = TaxYearFilterType.GetFor(updateWorkOrderRequest.TaxYearFilterType);
            updateResult.TaxYearFilterType.Description.ShouldBeEqualTo(taxYearFilterType.Description);
        }

        [Test][Retry(2)]
        public void Given_TaxYearBegin_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.TaxYearBegin = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.TaxYearBegin.ShouldBeEqualTo(updateWorkOrderRequest.TaxYearBegin);
        }

        [Test][Retry(2)]
        public void Given_TaxYearEnd_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.TaxYearEnd = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.TaxYearEnd.ShouldBeEqualTo(updateWorkOrderRequest.TaxYearEnd);
        }

        [Test][Retry(2)]
        public void Given_SpecificYearSelection_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.SpecificYearSelection = !createWorkOrderResult.SpecificYearSelection;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.SpecificYearSelection.ShouldBeEqualTo(updateWorkOrderRequest.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_PriorYearRequirement_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PriorYearRequirement = Common.GetRandomFrom<MustMustNotMay>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.PriorYearRequirement.Key.ShouldBeEqualTo(updateWorkOrderRequest.PriorYearRequirement);
            var requirement = MustMustNotMay.GetFor(updateWorkOrderRequest.PriorYearRequirement);
            updateResult.PriorYearRequirement.Description.ShouldBeEqualTo(requirement.Description);
        }

        [Test][Retry(2)]
        public void Given_CurrentYearRequirement_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CurrentYearRequirement = Common.GetRandomFrom<MustMustNotMay>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.CurrentYearRequirement.Key.ShouldBeEqualTo(updateWorkOrderRequest.CurrentYearRequirement);
            var requirement = MustMustNotMay.GetFor(updateWorkOrderRequest.CurrentYearRequirement);
            updateResult.CurrentYearRequirement.Description.ShouldBeEqualTo(requirement.Description);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RenkimLetterCode__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            updateResult.LetterCode.ShouldNotBeEmpty();
            updateResult.LetterCode.ShouldBeEqualTo(letterTemplateModel.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_CannotHaveTaxesBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CannotHaveTaxesBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CannotHaveTaxesBefore.ShouldBeEqualTo(updateWorkOrderRequest.CannotHaveTaxesBefore);
        }

        [Test][Retry(2)]
        public void Given_CannotHaveTaxesAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CannotHaveTaxesAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CannotHaveTaxesAfter.ShouldBeEqualTo(updateWorkOrderRequest.CannotHaveTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_MostRecentTaxesAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.MostRecentTaxesAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.MostRecentTaxesAfter.ShouldBeEqualTo(updateWorkOrderRequest.MostRecentTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_RealTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.RealTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.RealTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.RealTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_RealTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.RealTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.RealTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.RealTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_PersonalTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PersonalTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PersonalTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.PersonalTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_PersonalTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PersonalTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PersonalTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.PersonalTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_OilTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.OilTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.OilTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.OilTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_OilTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.OilTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.OilTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.OilTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_MobileHomeTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.MobileHomeTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.MobileHomeTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.MobileHomeTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_MobileHomeTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.MobileHomeTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.MobileHomeTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.MobileHomeTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_OtherTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.OtherTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.OtherTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.OtherTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_OtherTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.OtherTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.OtherTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.OtherTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_UnknownTaxBefore_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.UnknownTaxBefore = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.UnknownTaxBefore.ShouldBeEqualTo(updateWorkOrderRequest.UnknownTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_UnknownTaxAfter_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.UnknownTaxAfter = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.UnknownTaxAfter.ShouldBeEqualTo(updateWorkOrderRequest.UnknownTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_HalfPayType_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.HalfPayType = Common.GetRandomFrom<AccountsOrTaxRecords>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.HalfPayType.Key.ShouldBeEqualTo(updateWorkOrderRequest.HalfPayType);
            var type = AccountsOrTaxRecords.GetFor(updateWorkOrderRequest.HalfPayType);
            updateResult.HalfPayType.Description.ShouldBeEqualTo(type.Description);
        }

        [Test][Retry(2)]
        public void Given_HalfPayInclude_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.HalfPayInclude = Common.GetRandomFrom<IncludeExcludeOnly>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.HalfPayInclude.Key.ShouldBeEqualTo(updateWorkOrderRequest.HalfPayInclude);
            var include = IncludeExcludeOnly.GetFor(updateWorkOrderRequest.HalfPayInclude);
            updateResult.HalfPayInclude.Description.ShouldBeEqualTo(include.Description);
        }

        [Test][Retry(2)]
        public void Given_QuarterPayType_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.QuarterPayType = Common.GetRandomFrom<AccountsOrTaxRecords>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.QuarterPayType.Key.ShouldBeEqualTo(updateWorkOrderRequest.QuarterPayType);
            var type = AccountsOrTaxRecords.GetFor(updateWorkOrderRequest.QuarterPayType);
            updateResult.QuarterPayType.Description.ShouldBeEqualTo(type.Description);
        }

        [Test][Retry(2)]
        public void Given_QuarterPayInclude_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.QuarterPayInclude = Common.GetRandomFrom<IncludeExcludeOnly>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.QuarterPayInclude.Key.ShouldBeEqualTo(updateWorkOrderRequest.QuarterPayInclude);
            var include = IncludeExcludeOnly.GetFor(updateWorkOrderRequest.QuarterPayInclude);
            updateResult.QuarterPayInclude.Description.ShouldBeEqualTo(include.Description);
        }

        [Test][Retry(2)]
        public void Given_Judgments_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Judgments = Common.GetRandomFrom<IncludeExcludeOnly>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Judgments.Key.ShouldBeEqualTo(updateWorkOrderRequest.Judgments);
            var include = IncludeExcludeOnly.GetFor(updateWorkOrderRequest.Judgments);
            updateResult.Judgments.Description.ShouldBeEqualTo(include.Description);
        }

        [Test][Retry(2)]
        public void Given_NonDelinquentTaxRecords_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.NonDelinquentTaxRecords = !createWorkOrderResult.NonDelinquentTaxRecords;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.NonDelinquentTaxRecords.ShouldBeEqualTo(updateWorkOrderRequest.NonDelinquentTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_NotSubjectToAttorneyFees_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.NotSubjectToAttorneyFees = !createWorkOrderResult.NotSubjectToAttorneyFees;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(updateWorkOrderRequest.NotSubjectToAttorneyFees);
        }

        [Test][Retry(2)]
        public void Given_Holds_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Holds = new[]{TestObjects.GetOrCreateHold("Over65").Key};
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Holds.Count.ShouldBeEqualTo(updateWorkOrderRequest.Holds.Count);
            updateResult.Holds.ShouldContainAll(updateWorkOrderRequest.Holds);
        }

        [Test][Retry(2)]
        public void Given_PropertyTypes_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.PropertyTypes = new[]{ Common.GetRandomFrom<PropertyAccountType>()};
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.PropertyTypes.Count.ShouldBeEqualTo(updateWorkOrderRequest.PropertyTypes.Count);
            updateResult.PropertyTypes.Select(x=>x.Key).ToList().ShouldContainAll(updateWorkOrderRequest.PropertyTypes);
        }

        [Test][Retry(2)]
        public void Given_IncludeBankruptcyAccounts_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.IncludeBankruptcyAccounts = !createWorkOrderResult.IncludeBankruptcyAccounts;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.IncludeBankruptcyAccounts.ShouldBeEqualTo(updateWorkOrderRequest.IncludeBankruptcyAccounts);
        }

        [Test][Retry(2)]
        public void Given_ActiveSuits_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.ActiveSuits = Common.GetRandomFrom<IncludeExcludeOnly>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.ActiveSuits.Key.ShouldBeEqualTo(updateWorkOrderRequest.ActiveSuits);
            var include = IncludeExcludeOnly.GetFor(updateWorkOrderRequest.ActiveSuits);
            updateResult.ActiveSuits.Description.ShouldBeEqualTo(include.Description);
        }

        [Test][Retry(2)]
        public void Given_Subjurisdictions_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear()+"S");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A2", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A3", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Subjurisdictions = new[] { Common.GetRandomFrom(jurisdiction.Subjurisdictions.Select(x=>x.Key).ToList()) };
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Subjurisdictions.Count.ShouldBeEqualTo(updateWorkOrderRequest.Subjurisdictions.Count);
            updateResult.Subjurisdictions.Select(x=>x.Key).ToList().ShouldContainAll(updateWorkOrderRequest.Subjurisdictions);
        }

        [Test][Retry(2)]
        public void Given_CorrectionNotice_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CorrectionNotice = !createWorkOrderResult.CorrectionNotice;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CorrectionNotice.ShouldBeEqualTo(updateWorkOrderRequest.CorrectionNotice);
        }

        [Test][Retry(2)]
        public void Given_CalculationMonth_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CalculationMonth = Common.GetRandomMonth();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CalculationMonth.ShouldBeEqualTo(updateWorkOrderRequest.CalculationMonth);
        }

        [Test][Retry(2)]
        public void Given_CalculationYear_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CalculationYear = Common.GetRandomYear();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CalculationYear.ShouldBeEqualTo(updateWorkOrderRequest.CalculationYear);
        }

        [Test][Retry(2)]
        public void Given_NumberOfMonths_is_changed_and_in_range__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.NumberOfMonths = Common.GetRandomFrom(GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Select(x=>x.ToString()).ToList());
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.NumberOfMonths.ShouldBeEqualTo(updateWorkOrderRequest.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_NumberOfMonths_is_changed_and_not_in_range__should_return_and_error_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.NumberOfMonths = "0";
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_LetterDate_is_changed__should_return_the_expected_value_from_Update()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.LetterDate = Common.GetRandomDate();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.LetterDate.ShouldBeEqualTo(updateWorkOrderRequest.LetterDate.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_LetterNameSpanish_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.LetterNameSpanish = Guid.NewGuid().ToString();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.LetterNameSpanish.ShouldBeEqualTo(updateWorkOrderRequest.LetterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_IncludeSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_CutoffDate_is_changed__should_return_the_expected_value_from_Update()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.CutoffDate = Common.GetRandomDate();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CutoffDate.ShouldBeEqualTo(updateResult.CutoffDate.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_DateMailed_is_set__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.DateMailed = Common.GetRandomDate();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.DateMailed.ShouldBeEqualTo(updateWorkOrderRequest.DateMailed.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_DateMailed_is_cleared__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.DateMailed = Common.GetRandomDate();
            SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest); // set it
            updateWorkOrderRequest.DateMailed = null;
            var updateResult2 = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest); // clear it
            updateResult2.DateMailed.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_DeadlineDate_is_changed__should_return_the_expected_value_from_Update()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.DeadlineDate = Common.GetRandomDate();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.DeadlineDate.ShouldBeEqualTo(updateResult.DeadlineDate.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_TaxCodeDate_is_changed__should_return_the_expected_value_from_Update()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var taxCodeDate = Common.GetRandomDate();
            updateWorkOrderRequest.TaxCodeDate = taxCodeDate;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.TaxCodeDate.ShouldBeEqualTo(taxCodeDate.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_TaxCodeYear_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var taxCodeYear = Common.GetRandomYear();
            updateWorkOrderRequest.TaxCodeYear = taxCodeYear;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.TaxCodeYear.ShouldBeEqualTo(taxCodeYear);
        }

        [Test][Retry(2)]
        public void Given_Returns_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Returns = Common.GetRandomFrom<IncludeExcludeOnly>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Returns.Key.ShouldBeEqualTo(updateWorkOrderRequest.Returns);
            var include = IncludeExcludeOnly.GetFor(updateWorkOrderRequest.Returns);
            updateResult.Returns.Description.ShouldBeEqualTo(include.Description);
        }

        [Test][Retry(2)]
        public void Given_IncludeInvalidNames_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.IncludeInvalidNames = !createWorkOrderResult.IncludeInvalidNames;
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.IncludeInvalidNames.ShouldBeEqualTo(updateWorkOrderRequest.IncludeInvalidNames);
        }

        [Test][Retry(2)]
        public void Given_FilterBySubjurisdiction_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear()+"F");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.FilterBySubjurisdiction = Common.GetRandomFrom<RequireExcludeNone>();
            if (RequireExcludeNone.None.Key != updateWorkOrderRequest.FilterBySubjurisdiction)
            {
                updateWorkOrderRequest.RequireExcludeAccountsSubjurisdictions = new[] { Common.GetRandomFrom(jurisdiction.Subjurisdictions.Select(x => x.Key).ToList()) };
            }
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.FilterBySubjurisdiction.Key.ShouldBeEqualTo(updateWorkOrderRequest.FilterBySubjurisdiction);
            var ren = RequireExcludeNone.GetFor(updateWorkOrderRequest.FilterBySubjurisdiction);
            updateResult.FilterBySubjurisdiction.Description.ShouldBeEqualTo(ren.Description);
        }

        [Test][Retry(2)]
        public void Given_RequireExcludeAccountsSubjurisdictions_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L"+ Common.GetRandomYear()+"R");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A2", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A3", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.RequireExcludeAccountsSubjurisdictions = new[] { Common.GetRandomFrom(jurisdiction.Subjurisdictions.Select(x => x.Key).ToList()) };
            updateWorkOrderRequest.FilterBySubjurisdiction = RequireExcludeNone.Exclude.Key;

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.RequireExcludeAccountsSubjurisdictions.Count.ShouldBeEqualTo(updateWorkOrderRequest.RequireExcludeAccountsSubjurisdictions.Count);
            updateResult.RequireExcludeAccountsSubjurisdictions.Select(x=>x.Key).ToList().ShouldContainAll(updateWorkOrderRequest.RequireExcludeAccountsSubjurisdictions);
        }

        [Test][Retry(2)]
        public void Given_Comments_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            updateWorkOrderRequest.Comments = "go";

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Comments.ShouldBeEqualTo(updateWorkOrderRequest.Comments);
        }

        [Test][Retry(2)]
        public void Given_success_should_populate_TaxAmountGreaterThan()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.TaxAmountGreaterThan.ShouldBeEqualTo(setupResult.TaxAmountGreaterThan);
        }
        
        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            updateResult.LetterName.ShouldNotBeEmpty();
            updateResult.LetterName.ShouldBeEqualTo(jurisdictionDefaultModel.LetterName);
        }

        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Jurisdiction.Key.ShouldBeEqualTo(jurisdiction.Key);
            updateResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_County__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.County.Key.ShouldBeEqualTo(jurisdiction.County.Key);
            updateResult.County.Description.ShouldBeEqualTo(jurisdiction.County.Name);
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.CollectorNameAndTitle.ShouldBeEqualTo(setupResult.CollectorNameAndTitle);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_BranchOffice_Name__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.BranchOffice.Key.ShouldBeEqualTo(jurisdiction.BranchOffice.Key);
            updateResult.BranchOffice.Description.ShouldBeEqualTo(jurisdiction.BranchOffice.Name);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_FieldOffice_Name__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.FieldOffice.Key.ShouldBeEqualTo(jurisdiction.FieldOffice.Key);
            updateResult.FieldOffice.Description.ShouldBeEqualTo(jurisdiction.FieldOffice.Name);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_SigningAttorney_Name__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.SigningAttorney.Key.ShouldBeEqualTo(jurisdiction.SigningAttorney.Key);
            updateResult.SigningAttorney.Description.ShouldBeEqualTo(jurisdiction.SigningAttorney.Name);
        }
        
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_LegalAssistant_Name__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);
        
            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
        

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            // ReSharper disable once PossibleNullReferenceException
            updateResult.LegalAssistant.Key.ShouldBeEqualTo(jurisdiction.LegalAssistant.Key);
            updateResult.LegalAssistant.Description.ShouldBeEqualTo(jurisdiction.LegalAssistant.Name);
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.HasFiles.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Instructions_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var jurisdictionDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            // ReSharper disable once PossibleNullReferenceException
            jurisdictionDefault.MassMailInstructions = "adfg";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(jurisdictionDefault);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);

            updateResult.Instructions.ShouldBeEqualTo(jurisdictionDefault.MassMailInstructions);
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.Events.ShouldNotBeNull();
            updateResult.Events.Count.ShouldBeEqualTo(1);
            var eventModel = updateResult.Events.First();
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.EventComments.ShouldNotBeNull();
            var commentModel = updateResult.EventComments.First();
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
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();
            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest);
            updateResult.CurrentTaxYear.ShouldBeEqualTo((currentDate.Year - 1).ToString());
        }
    }
}