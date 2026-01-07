using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_exists__should_return_the_expected_Id_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.JurisdictionDefaultId.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformation__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformation = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UsePaymentInformation.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPayment__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPayment = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseElectronicPayment.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPerson__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPerson = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UsePayInPerson.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1 = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseSpecialParagraph1.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2 = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseSpecialParagraph2.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformationSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformationSpanish = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UsePaymentInformationSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPaymentSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPaymentSpanish = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseElectronicPaymentSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPersonSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPersonSpanish = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UsePayInPersonSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1Spanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1Spanish = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseSpecialParagraph1Spanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2Spanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2Spanish = true;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.UseSpecialParagraph2Spanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount_with_dollar_sign__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.MinimumTaxAmount = "$5.52";
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.MinimumTaxAmount.ShouldBeEqualTo("5.52");
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount_without_dollar_sign__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.MinimumTaxAmount = "5.52";
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.MinimumTaxAmount.ShouldBeEqualTo(createResult.MinimumTaxAmount);
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount_with_negative_value__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.MinimumTaxAmount = "-0.01";
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_has_NumberOfMonths__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.NumberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths[new Random().Next(GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Length)].ToString();
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.NumberOfMonths.ShouldBeEqualTo(createResult.NumberOfMonths);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedReturnAddress__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedReturnAddress = createResult.ReturnAddressList[new Random().Next(createResult.ReturnAddressList.Count)].OfficeType;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SelectedReturnAddress.ShouldBeEqualTo(createResult.SelectedReturnAddress);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterheadAddress__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedLetterheadAddress = createResult.LetterheadAddressList[new Random().Next(createResult.LetterheadAddressList.Count)].OfficeType;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SelectedLetterheadAddress.ShouldBeEqualTo(createResult.SelectedLetterheadAddress);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterPhoneNumber__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.SelectedLetterPhoneNumber = createResult.LetterPhoneNumberList[new Random().Next(createResult.LetterPhoneNumberList.Count)].PhoneType;
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SelectedLetterPhoneNumber.ShouldBeEqualTo(createResult.SelectedLetterPhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_MailingAddress__should_include_it_in_the_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Jurisdiction.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.AlternateReturn.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.FieldOffice.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = updateResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Alternate.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = updateResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Jurisdiction.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = updateResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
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
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = updateResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
            Debug.Assert(null != phone);
            phone.Phone.ShouldBeEqualTo("512 400 8786 x42");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_LetterName__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterName = "ln2";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x => x.LetterName = letterName);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterName.ShouldBeEqualTo(letterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PaymentInformation__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.PaymentInformation.ShouldBeEqualTo(createResult.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_ElectronicPayment__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ElectronicPayment.ShouldBeEqualTo(createResult.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_IncludeSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PayInPerson__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.PayInPerson.ShouldBeEqualTo(createResult.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph1__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SpecialParagraph1.ShouldBeEqualTo(createResult.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph2__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SpecialParagraph2.ShouldBeEqualTo(createResult.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_LetterNameSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x => x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PaymentInformationSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "pi-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_ElectronicPaymentSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string electronicPaymentSpanish = "ep-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.CreditCardStatementSpanish = electronicPaymentSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ElectronicPaymentSpanish.ShouldBeEqualTo(electronicPaymentSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PayInPersonSpanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph1Spanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph2Spanish__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const string specialStatementSpanish = "ss2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplateId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterTemplateId.ShouldBeEqualTo(createResult.LetterTemplateId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplateName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterTemplateName.ShouldBeEqualTo(createResult.LetterTemplateName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.ReturnAddressList.ShouldNotBeNull();
            updateResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterheadAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterheadAddressList.ShouldNotBeNull();
            updateResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_RLeLetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var updateResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            updateResult.LetterPhoneNumberList.ShouldNotBeNull();
            updateResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
        }
    }
}