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
    public class When_asked_to_get_Setup_model : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_LetterTemplate_has_LetterTemplateName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LetterTemplateName.ShouldNotBeEmpty();
            setupResult.LetterTemplateName.ShouldBeEqualTo(letterTemplateModel.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.JurisdictionName.ShouldNotBeEmpty();
            setupResult.JurisdictionName.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Code__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.JurisdictionCode.ShouldNotBeEmpty();
            setupResult.JurisdictionCode.ShouldBeEqualTo(jurisdiction.JurisdictionCode);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_County__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CountyName.ShouldNotBeEmpty();
            setupResult.CountyName.ShouldBeEqualTo(jurisdiction.County.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_TaxCollectorName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CollectorName.ShouldNotBeEmpty();
            setupResult.CollectorName.ShouldBeEqualTo(jurisdiction.TaxCollectorName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_BranchOffice_Name__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.BranchOfficeName.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.BranchOfficeName.ShouldBeEqualTo(jurisdiction.BranchOffice.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_FieldOffice_Name__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.FieldOfficeName.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.FieldOfficeName.ShouldBeEqualTo(jurisdiction.FieldOffice.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_SigningAttorney_Name__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.SigningAttorneyName.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.SigningAttorneyName.ShouldBeEqualTo(jurisdiction.SigningAttorney.Name);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_LegalAssistant_Name__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LegalAssistantName.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LegalAssistantName.ShouldBeEqualTo(jurisdiction.LegalAssistant.Name);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactName.ShouldNotBeEmpty();
            setupResult.ContactName.ShouldBeEqualTo(jurisdictionDefault.ContactName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactType.ShouldNotBeEmpty();
            setupResult.ContactType.ShouldBeEqualTo(jurisdictionDefault.ContactType);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactPhone__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactPhone.ShouldNotBeNull();
            setupResult.ContactPhone.ShouldBeEqualTo(jurisdictionDefault.ContactPhone);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactFax__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactFax.ShouldNotBeNull();
            setupResult.ContactFax.ShouldBeEqualTo(jurisdictionDefaultModel.ContactFax);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ContactEmail__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactEmail.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ContactEmail.ShouldBeEqualTo(jurisdictionDefault.ContactEmail);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultReturnAddressType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ReturnAddress.ShouldNotBeNull();
            setupResult.ReturnAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.ReturnAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultReturnAddressType.Key);
            setupResult.ReturnAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterheadAddressType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LetterheadAddress.ShouldNotBeNull();
            setupResult.LetterheadAddress.Street.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var address = jurisdictionLetterDefault.LetterheadAddressList.First(x => x.OfficeType == jurisdictionDefault.DefaultLetterheadAddressType.Key);
            setupResult.LetterheadAddress.FormatUsingCommaSeparator().ShouldBeEqualTo(address.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_DefaultLetterPhoneNumberType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LetterPhone.ShouldNotBeNull();
            setupResult.LetterPhone.ShouldNotBeEmpty();
            // ReSharper disable once PossibleNullReferenceException
            var phone = jurisdictionLetterDefault.LetterPhoneNumberList.First(x => x.PhoneType == jurisdictionDefault.DefaultLetterPhoneNumberType.Key);
            setupResult.LetterPhone.ShouldBeEqualTo(phone.Phone);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_Subjurisdictions_marked_IsClient_and_IsSelectForProcessing__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            TestObjects.GetNewSubjurisdiction(jurisdiction: jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.Subjurisdictions.ShouldNotBeNull();
            setupResult.Subjurisdictions.Count.ShouldBeGreaterThan(0);
            setupResult.Subjurisdictions.Count.ShouldBeEqualTo(jurisdiction.Subjurisdictions.Count);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LetterName.ShouldNotBeEmpty();
            setupResult.LetterName.ShouldBeEqualTo(jurisdictionDefaultModel.LetterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayName__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PayName.ShouldNotBeEmpty();
            setupResult.PayName.ShouldBeEqualTo(jurisdictionDefaultModel.PayName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInformation_and_JurisdictionLetterDefault_UsePaymentInformation_is_true__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePaymentInformation = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PaymentInformation.ShouldNotBeEmpty();
            setupResult.PaymentInformation.ShouldBeEqualTo(jurisdictionDefaultModel.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_ElectronicPayment_and_JurisdictionLetterDefault_UseElectronicPayment_is_true__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseElectronicPayment = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefaultModel = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ElectronicPayment.ShouldNotBeEmpty();
            setupResult.ElectronicPayment.ShouldBeEqualTo(jurisdictionDefaultModel.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPerson_and_JurisdictionLetterDefault_UsePayInPerson_is_true__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UsePayInPerson = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PayInPerson.ShouldNotBeEmpty();
            setupResult.PayInPerson.ShouldBeEqualTo(jurisdictionDefault.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph1_and_JurisdictionLetterDefault_UseSpecialParagraph1_is_true__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph1 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.SpecialParagraph1.ShouldNotBeEmpty();
            setupResult.SpecialParagraph1.ShouldBeEqualTo(jurisdictionDefault.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialParagraph2_and_JurisdictionLetterDefault_UseSpecialParagraph2_is_true__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            jurisdictionLetterDefault.UseSpecialParagraph2 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(jurisdictionLetterDefault);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var jurisdictionDefault = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.SpecialParagraph2.ShouldNotBeEmpty();
            setupResult.SpecialParagraph2.ShouldBeEqualTo(jurisdictionDefault.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_TaxYearFilterType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxYearFilterType.ShouldBeEqualTo(letterTemplateModel.TaxYearFilterType.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsStartYear__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxYearBegin.ShouldNotBeEmpty();
            setupResult.TaxYearBegin.ShouldBeEqualTo(letterTemplateModel.TaxYearBegin);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_FilterTaxRecordsEndYear__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxYearEnd.ShouldNotBeEmpty();
            setupResult.TaxYearEnd.ShouldBeEqualTo(letterTemplateModel.TaxYearEnd);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_SpecificYearSelection__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.SpecificYearSelection.ShouldBeEqualTo(letterTemplateModel.SpecificYearSelection);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PriorYearRequirement__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PriorYearRequirement.ShouldBeEqualTo(letterTemplateModel.PriorYearRequirement.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CurrentYearRequirement__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CurrentYearRequirement.ShouldBeEqualTo(letterTemplateModel.CurrentYearRequirement.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CannotHaveTaxesBefore.ShouldNotBeEmpty();
            setupResult.CannotHaveTaxesBefore.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_CannotHaveTaxesAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CannotHaveTaxesAfter.ShouldNotBeEmpty();
            setupResult.CannotHaveTaxesAfter.ShouldBeEqualTo(letterTemplateModel.CannotHaveTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MostRecentTaxesAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.MostRecentTaxesAfter.ShouldNotBeEmpty();
            setupResult.MostRecentTaxesAfter.ShouldBeEqualTo(letterTemplateModel.MostRecentTaxesAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PropertyTypes__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PropertyTypes.ShouldNotBeNull();
            // ReSharper disable once AssignNullToNotNullAttribute
            setupResult.PropertyTypes.Any().ShouldBeTrue();
            setupResult.PropertyTypes.ShouldContainAll(letterTemplateModel.PropertyTypes.Select(x=>x.Key));
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.RealTaxBefore.ShouldNotBeEmpty();
            setupResult.RealTaxBefore.ShouldBeEqualTo(letterTemplateModel.RealTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_RealTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.RealTaxAfter.ShouldNotBeEmpty();
            setupResult.RealTaxAfter.ShouldBeEqualTo(letterTemplateModel.RealTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PersonalTaxBefore.ShouldNotBeEmpty();
            setupResult.PersonalTaxBefore.ShouldBeEqualTo(letterTemplateModel.PersonalTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_PersonalTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.PersonalTaxAfter.ShouldNotBeEmpty();
            setupResult.PersonalTaxAfter.ShouldBeEqualTo(letterTemplateModel.PersonalTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.OilTaxBefore.ShouldNotBeEmpty();
            setupResult.OilTaxBefore.ShouldBeEqualTo(letterTemplateModel.OilTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OilTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.OilTaxAfter.ShouldNotBeEmpty();
            setupResult.OilTaxAfter.ShouldBeEqualTo(letterTemplateModel.OilTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.MobileHomeTaxBefore.ShouldNotBeEmpty();
            setupResult.MobileHomeTaxBefore.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_MobileHomeTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.MobileHomeTaxAfter.ShouldNotBeEmpty();
            setupResult.MobileHomeTaxAfter.ShouldBeEqualTo(letterTemplateModel.MobileHomeTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.OtherTaxBefore.ShouldNotBeEmpty();
            setupResult.OtherTaxBefore.ShouldBeEqualTo(letterTemplateModel.OtherTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_OtherTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.OtherTaxAfter.ShouldNotBeEmpty();
            setupResult.OtherTaxAfter.ShouldBeEqualTo(letterTemplateModel.OtherTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxBefore__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.UnknownTaxBefore.ShouldNotBeEmpty();
            setupResult.UnknownTaxBefore.ShouldBeEqualTo(letterTemplateModel.UnknownTaxBefore);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_UnknownTaxAfter__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.UnknownTaxAfter.ShouldNotBeEmpty();
            setupResult.UnknownTaxAfter.ShouldBeEqualTo(letterTemplateModel.UnknownTaxAfter);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.HalfPayType.ShouldBeEqualTo(letterTemplateModel.HalfPayType.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_HalfPayInclude__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.HalfPayInclude.ShouldBeEqualTo(letterTemplateModel.HalfPayInclude.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayType__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.QuarterPayType.ShouldBeEqualTo(letterTemplateModel.QuarterPayType.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_QuarterPayInclude__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.QuarterPayInclude.ShouldBeEqualTo(letterTemplateModel.QuarterPayInclude.Key);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NonDelinquentTaxRecords__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.NonDelinquentTaxRecords.ShouldBeEqualTo(letterTemplateModel.NonDelinquentTaxRecords);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_NotSubjectToAttorneyFees__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.NotSubjectToAttorneyFees.ShouldBeEqualTo(letterTemplateModel.NotSubjectToAttorneyFees);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_Holds__should_return_the_expected_value_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            Debug.Assert(setupResult.Holds != null, "setupResult.Holds != null");
            setupResult.Holds.Any().ShouldBeTrue();
            setupResult.Holds.ShouldContainAll(letterTemplateModel.Holds);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionLetterDefaultId_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.JurisdictionLetterDefaultId.ShouldBeEqualTo(jurisdictionLetterDefault.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_MinimumTaxAmount_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.MinimumTaxAmount.ShouldBeEqualTo(jurisdictionLetterDefault.MinimumTaxAmount);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RenkimLetterCode_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            letterTemplateModel.RenkimLetterCode.ShouldNotBeNullOrEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.RenkimLetterCode.ShouldBeEqualTo(letterTemplateModel.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_MaxAccounts_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var letterTemplateModel = SubcutaneousLetterTemplatesControllerWrapper.Get(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.MaxAccounts.ShouldBeEqualTo(letterTemplateModel.MaxAccounts.EmptyToNull());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeBankruptcyAccounts_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.IncludeBankruptcyAccounts.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ActiveSuits_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.ActiveSuits.ShouldBeEqualTo(setupResult.ActiveSuits);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Judgments_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.Judgments.ShouldBeEqualTo(IncludeExcludeOnly.Exclude.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CutoffDate_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CutoffDate.ShouldBeNull(); // b/c no dataload
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeadlineDate_from_Setup()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime();
            var letterTemplate = IoCUtility.GetInstance<IMediator>().TryGetLetterTemplate(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            setupResult.DeadlineDate.ShouldBeEqualTo(GetWorkOrderSetupModel.GetDeadlineDate(letterTemplate, GetWorkOrderSetupModel.GetLetterDate(currentDate)));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Returns_from_Setup()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            // ReSharper disable once PossibleNullReferenceException
            setupResult.Returns.ShouldBeEqualTo(IncludeExcludeOnly.Exclude.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationMonth_from_Setup()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime();

            // ReSharper disable once PossibleNullReferenceException
            setupResult.CalculationMonth.ShouldBeEqualTo(currentDate.Month.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CalculationYear_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime();

            // ReSharper disable once PossibleNullReferenceException
            setupResult.CalculationYear.ShouldBeEqualTo(currentDate.Year.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_NumberOfMonths_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            jurisdictionLetterDefault.NumberOfMonths.ShouldNotBeNullOrEmpty();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.NumberOfMonths.ShouldBeEqualTo(jurisdictionLetterDefault.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CurrentYear_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime();

            // ReSharper disable once PossibleNullReferenceException
            setupResult.CurrentYear.ShouldBeEqualTo((currentDate.Year - 1).ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxAmountType_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxAmountType.ShouldBeEqualTo(MassMailTaxType.GetDefault().Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxAmountGreaterThan_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxAmountGreaterThan.ShouldBeEqualTo(5.00m.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxAmountLessThan_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxAmountLessThan.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AggregateTaxDueByOwner_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.AggregateTaxDueByOwner.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterDate_from_Setup()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 12));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.LetterDate.ShouldBeEqualTo(GetWorkOrderSetupModel.GetLetterDate(currentDate).ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FilterBySubjurisdiction_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            var requireExcludeNone = RequireExcludeNone.GetDefault();
            // ReSharper disable once PossibleNullReferenceException
            setupResult.FilterBySubjurisdiction.ShouldBeEqualTo(requireExcludeNone.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CorrectionNotice_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.CorrectionNotice.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeDate_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxCodeDate.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxCodeYear_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.TaxCodeYear.ShouldBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RequireExcludeAccountsSubjurisdictions_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.RequireExcludeAccountsSubjurisdictions.ShouldNotBeNull();
            setupResult.RequireExcludeAccountsSubjurisdictions.ShouldBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IncludeInvalidNames_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.IncludeInvalidNames.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CollectorNameAndTitle_from_Setup()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            var collectorNameAndTitle = jurisdiction.TaxCollectorName is null ? "" : jurisdiction.TaxCollectorName + (!(jurisdiction.TaxCollectorTitle is null) ? ", " + jurisdiction.TaxCollectorTitle : "");
            // ReSharper disable once PossibleNullReferenceException
            setupResult.CollectorNameAndTitle.ShouldBeEqualTo(collectorNameAndTitle);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Instructions_from_Setup()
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

            var setupResult = IoCUtility.GetInstance<IMediator>().Send(new GetWorkOrderSetupModel.Request(jurisdictionLetterDefault.Id)).Result.Item;

            // ReSharper disable once PossibleNullReferenceException
            setupResult.Instructions.ShouldBeEqualTo(jurisdictionDefault.MassMailInstructions);
        }
    }
}
