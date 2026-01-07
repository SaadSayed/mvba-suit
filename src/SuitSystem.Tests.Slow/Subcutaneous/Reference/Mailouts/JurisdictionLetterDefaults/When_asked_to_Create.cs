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

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Jurisdiction_Letter_Default_exists__should_return_the_expected_Id_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.JurisdictionDefaultId.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformation__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformation.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPayment__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPayment.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPerson__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPerson.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformationSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformationSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPaymentSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPaymentSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPersonSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPersonSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1Spanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1Spanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2Spanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2Spanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const decimal minimumTaxAmount = 5.52m;
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.MinimumTaxAmount = minimumTaxAmount);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.MinimumTaxAmount.ShouldBeEqualTo(minimumTaxAmount.ToString());
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount_with_negative_value__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const decimal minimumTaxAmount = -0.01m;
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x => x.MinimumTaxAmount = minimumTaxAmount);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_has_NumberOfMonths__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var numberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths[new Random().Next(GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Length)];
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.NumberOfMonths = numberOfMonths);
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.NumberOfMonths.ShouldBeEqualTo(numberOfMonths.ToString());
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedReturnAddress__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var initial = IoCUtility.GetInstance<IMediator>().Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdiction.Key)).Result.Item;
            initial.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            var selectedReturnAddressTypeKey = initial.ReturnAddressList[new Random().Next(initial.ReturnAddressList.Count)].OfficeType;

            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.DefaultReturnAddressType = LetterAddressType.GetFor(selectedReturnAddressTypeKey));
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedReturnAddress.ShouldBeEqualTo(selectedReturnAddressTypeKey);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterheadAddress__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var initial = IoCUtility.GetInstance<IMediator>().Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdiction.Key)).Result.Item;
            initial.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            var selectedLetterheadAddressTypeKey = initial.LetterheadAddressList[new Random().Next(initial.LetterheadAddressList.Count)].OfficeType;

            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.DefaultLetterheadAddressType = LetterAddressType.GetFor(selectedLetterheadAddressTypeKey));
       

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedLetterheadAddress.ShouldBeEqualTo(selectedLetterheadAddressTypeKey);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterPhoneNumber__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var initial = IoCUtility.GetInstance<IMediator>().Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdiction.Key)).Result.Item;
            initial.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            var selectedLetterPhoneNumberTypeKey = initial.LetterPhoneNumberList[new Random().Next(initial.LetterPhoneNumberList.Count)].PhoneType;

            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.DefaultLetterPhoneNumberType = LetterPhoneNumberType.GetFor(selectedLetterPhoneNumberTypeKey));
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedLetterPhoneNumber.ShouldBeEqualTo(selectedLetterPhoneNumberTypeKey);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_MailingAddress__should_include_it_in_the_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Jurisdiction.Key);
            Debug.Assert(null != address);
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.MailingAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_BranchOffice_Address__should_include_it_in_the_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
            Debug.Assert(null != address);
            // ReSharper disable once PossibleNullReferenceException
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.BranchOffice.MailingAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_an_AlternateReturnAddress__should_include_it_in_the_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.AlternateReturn.Key);
            Debug.Assert(null != address);
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.AlternateReturnAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_BranchOffice_Address__should_include_it_in_the_LetterheadAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
            Debug.Assert(null != address);
            // ReSharper disable once PossibleNullReferenceException
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.BranchOffice.MailingAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_FieldOffice_Address__should_include_it_in_the_LetterheadAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.FieldOffice.Key);
            Debug.Assert(null != address);
            // ReSharper disable once PossibleNullReferenceException
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.FieldOffice.MailingAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_AlternateAddress__should_include_it_in_the_LetterheadAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = createResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Alternate.Key);
            Debug.Assert(null != address);
            var converted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToReactUsAddressModel.Request(jurisdiction.AlternateAddress)).Result;
            address.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(converted.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_Phone__should_include_it_in_the_LetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = createResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Jurisdiction.Key);
            Debug.Assert(null != phone);
            Debug.Assert(null != jurisdiction.Phone);
            phone.Phone.ShouldBeEqualTo(jurisdiction.Phone.ToString());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_an_AlternatePhoneNumber_without_extension__should_include_it_in_the_LetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.AlternatePhoneNumber = "(512) 400-8786";
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = createResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
            Debug.Assert(null != phone);
            phone.Phone.ShouldBeEqualTo(jurisdiction.AlternatePhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_an_AlternatePhoneNumber_with_extension__should_include_it_in_the_LetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = createResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
            Debug.Assert(null != phone);
            phone.Phone.ShouldBeEqualTo("512 400 8786 x42");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterName__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterName = "ln2";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.LetterName = letterName);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterName.ShouldBeEqualTo(letterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfo__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfo = "p2";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfo = paymentInfo);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PaymentInformation.ShouldBeEqualTo(paymentInfo);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_does_NOT_have_PaymentInfo__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfo = null;
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfo = paymentInfo);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PaymentInformation.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_CreditCardStatement__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardStatement = "e2";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.CreditCardStatement = creditCardStatement);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ElectronicPayment.ShouldBeEqualTo(creditCardStatement);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonStatement__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonStatement = "pip";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatement = payInPersonStatement);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PayInPerson.ShouldBeEqualTo(payInPersonStatement);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialStatement1__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatement1 = "sp1";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1 = specialStatement1);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SpecialParagraph1.ShouldBeEqualTo(specialStatement1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialStatement2__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const string specialStatement2 = "sp1";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x => x.SpecialStatement2 = specialStatement2);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SpecialParagraph2.ShouldBeEqualTo(specialStatement2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_LetterNameSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PaymentInfoSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "p2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_does_NOT_have_PaymentInfoSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = null;
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PaymentInformationSpanish.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_CreditCardStatementSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardStatementSpanish = "e2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.CreditCardStatementSpanish = creditCardStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ElectronicPaymentSpanish.ShouldBeEqualTo(creditCardStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_PayInPersonStatementSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonStatementSpanish = "pip-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialStatement1Spanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatement1Spanish = "sp1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatement1Spanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatement1Spanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionDefault_has_SpecialStatement2Spanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const string specialStatement2Spanish = "sp1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x => x.SpecialStatement2Spanish = specialStatement2Spanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatement2Spanish);
        }

        [Test][Retry(2)]
        public void Given_request_has_LetterTemplateId__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterTemplateId.ShouldBeEqualTo(input.LetterTemplateId);
        }

        [Test][Retry(2)]
        public void Given_request_has_LetterTemplateId_for_LetterTemplate_that_has_a_Name__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var letterTemplate = IoCUtility.GetInstance<IMediator>().TryGetLetterTemplate(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            createResult.LetterTemplateName.ShouldBeEqualTo(letterTemplate.Name);
        }

        [Test][Retry(2)]
        public void Given_request_has_LetterTemplateId_for_LetterTemplate_that_has_IncludeSpanish__should_return_the_expected_value_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_return_Id_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.Id.ShouldNotBeNull();
            createResult.Id.ShouldNotBeEmpty();
            createResult.Id.ShouldNotContain("/"); // not the Ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_return_ReturnAddressList_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.ReturnAddressList.ShouldNotBeNull();
            createResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_return_LetterheadAddressList_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterheadAddressList.ShouldNotBeNull();
            createResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_return_LetterPhoneNumberList_from_Create()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.LetterPhoneNumberList.ShouldNotBeNull();
            createResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
        }
    }
}