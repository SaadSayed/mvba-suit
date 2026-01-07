using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_exists__should_return_the_expected_Id_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.JurisdictionDefaultId.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformation__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformation = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UsePaymentInformation.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPayment__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPayment = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseElectronicPayment.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPerson__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPerson = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UsePayInPerson.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseSpecialParagraph1.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2 = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseSpecialParagraph2.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePaymentInformationSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePaymentInformationSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UsePaymentInformationSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseElectronicPaymentSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseElectronicPaymentSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseElectronicPaymentSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UsePayInPersonSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UsePayInPersonSpanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UsePayInPersonSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph1Spanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph1Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseSpecialParagraph1Spanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_UseSpecialParagraph2Spanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            createResult.UseSpecialParagraph2Spanish = true;
            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Update(createResult);

            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.UseSpecialParagraph2Spanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_request_has_MinimumTaxAmount__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const decimal minimumTaxAmount = 5.52m;
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.MinimumTaxAmount = minimumTaxAmount);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.MinimumTaxAmount.ShouldBeEqualTo(minimumTaxAmount.ToString());
        }

        [Test][Retry(2)]
        public void Given_request_has_NumberOfMonths__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var numberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths[new Random().Next(GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Length)];
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.NumberOfMonths = numberOfMonths);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.NumberOfMonths.ShouldBeEqualTo(numberOfMonths.ToString());
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedReturnAddress__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SelectedReturnAddress.ShouldBeEqualTo(selectedReturnAddressTypeKey);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterheadAddress__should_return_the_expected_value_from_Get()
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SelectedLetterheadAddress.ShouldBeEqualTo(selectedLetterheadAddressTypeKey);
        }

        [Test][Retry(2)]
        public void Given_request_has_SelectedLetterPhoneNumber__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var initial = IoCUtility.GetInstance<IMediator>().Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdiction.Key)).Result.Item;
            initial.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            var selectedLetterPhoneTypeKey = initial.LetterPhoneNumberList[new Random().Next(initial.LetterPhoneNumberList.Count)].PhoneType;

            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.DefaultLetterPhoneNumberType = LetterPhoneNumberType.GetFor(selectedLetterPhoneTypeKey));
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SelectedLetterPhoneNumber.ShouldBeEqualTo(selectedLetterPhoneTypeKey);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_a_MailingAddress__should_include_it_in_the_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Jurisdiction.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.ReturnAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.AlternateReturn.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.BranchOffice.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.FieldOffice.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
            var address = getResult.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == LetterAddressType.Alternate.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = getResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Jurisdiction.Key);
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
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = getResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
            Debug.Assert(null != phone);
            phone.Phone.ShouldBeEqualTo("(512) 400-8786");
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_has_an_AlternatePhoneNumber_with_extension__should_include_it_in_the_LetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);
        

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);
            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
            var phone = getResult.LetterPhoneNumberList.FirstOrDefault(x=>x.PhoneType == LetterPhoneNumberType.Alternate.Key);
            Debug.Assert(null != phone);
            phone.Phone.ShouldBeEqualTo("512 400 8786 x42");
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_LetterName__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterName = "ln2";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.LetterName = letterName);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterName.ShouldBeEqualTo(letterName);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PaymentInformation__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.PaymentInformation.ShouldBeEqualTo(createResult.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_LetterTemplate_has_IncludeSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input, x=>x.IncludeSpanish = true);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.IncludeSpanish.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PayInPerson__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.PayInPerson.ShouldBeEqualTo(createResult.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph1__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SpecialParagraph1.ShouldBeEqualTo(createResult.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph2__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SpecialParagraph2.ShouldBeEqualTo(createResult.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_LetterNameSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string letterNameSpanish = "ln2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=> x.LetterNameSpanish = letterNameSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterNameSpanish.ShouldBeEqualTo(letterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PaymentInformationSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string paymentInfoSpanish = "li-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PaymentInfoSpanish = paymentInfoSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.PaymentInformationSpanish.ShouldBeEqualTo(paymentInfoSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_ElectronicPayment__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCard = "cc";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatement = creditCard);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ElectronicPayment.ShouldBeEqualTo(creditCard);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_ElectronicPaymentSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string creditCardSpanish = "cc-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.CreditCardStatementSpanish = creditCardSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ElectronicPaymentSpanish.ShouldBeEqualTo(creditCardSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_PayInPersonSpanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string payInPersonSpanish = "pip-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.PayInPersonStatementSpanish = payInPersonSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.PayInPersonSpanish.ShouldBeEqualTo(payInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph1Spanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            const string specialStatementSpanish = "ss1-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement1Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SpecialParagraph1Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_JurisdictionLetterDefault_has_SpecialParagraph2Spanish__should_return_the_expected_value_from_Get()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            const string specialStatementSpanish = "ss2-s";
            Common.PopulateJurisdictionDefaultFields(jurisdiction, x=>x.SpecialStatement2Spanish = specialStatementSpanish);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.SpecialParagraph2Spanish.ShouldBeEqualTo(specialStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ReturnAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.ReturnAddressList.ShouldNotBeNull();
            getResult.ReturnAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterheadAddressList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterheadAddressList.ShouldNotBeNull();
            getResult.LetterheadAddressList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterPhoneNumberList()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterPhoneNumberList.ShouldNotBeNull();
            getResult.LetterPhoneNumberList.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNull();
            getResult.Id.Length.ShouldBeGreaterThan(0);
            getResult.Id.ShouldNotContain("/");  // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplateId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            getResult.LetterTemplateId.ShouldBeEqualTo(input.LetterTemplateId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LetterTemplateName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);
            var getResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Get(createResult.Id);
            var letterTemplate = IoCUtility.GetInstance<IMediator>().TryGetLetterTemplate(input.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            getResult.LetterTemplateName.ShouldBeEqualTo(letterTemplate.Name);
        }
    }
}