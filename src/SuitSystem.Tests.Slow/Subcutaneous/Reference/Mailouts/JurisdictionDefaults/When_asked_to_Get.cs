using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionDefaults
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_Jurisdiction_has_ContractSortName__should_return_correct_JurisdictionName_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011", "Foo");

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.JurisdictionName.ShouldBeEqualTo(jurisdiction.GetContractSortNameWithOfflineStatus());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_exists__should_return_the_correct_Id_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.Id.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_does_not_exist__should_return_an_error_alert()
        {
            SubcutaneousJurisdictionDefaultsControllerWrapper.Get(9999, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_ContactName__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailContactName = "Mary";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactName.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailContactName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_ContactType__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailContactType = "Free text";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactType.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailContactType);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_Phone_Number__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailPhoneInfo = "Bob @ 512 555 1212";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailPhoneInfo);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_Phone_Number_Extension__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailPhoneInfo = "Mary @ ext 66";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailPhoneInfo);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_Fax_Number__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailFaxInfo = "Bob or Mary @ 512 555 1212";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailFaxInfo);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_Fax_Number_Extension__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailFaxInfo = "Bob or Mary @ ext 66";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailFaxInfo);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_Email__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailEmail = "a@b.com";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactEmail.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailEmail);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_LetterName__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.LetterName = "letter name";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.LetterName.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.LetterName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_PayName__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PayName = "pay name";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayName.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PayName);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_PaymentInfo__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PaymentInfo = "payment info";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PaymentInformation.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PaymentInfo);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_CreditCardStatement__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.CreditCardStatement = "electronic payment info";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ElectronicPayment.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.CreditCardStatement);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_PayInPersonStatement__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PayInPersonStatement = "in person payment info";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayInPerson.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PayInPersonStatement);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_SpecialStatement1__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement1 = "special statement 1";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph1.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.SpecialStatement1);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_SpecialStatement2__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement2 = "special statement 2";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph2.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.SpecialStatement2);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_LetterNameSpanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.LetterNameSpanish = "letter name - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.LetterNameSpanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.LetterNameSpanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_PaymentInfoSpanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PaymentInfoSpanish = "payment info - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PaymentInformationSpanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PaymentInfoSpanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_CreditCardStatementSpanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.CreditCardStatementSpanish = "electronic payment info - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ElectronicPaymentSpanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.CreditCardStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_PayInPersonStatementSpanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PayInPersonStatementSpanish = "in person payment info - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayInPersonSpanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PayInPersonStatementSpanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_SpecialStatement1Spanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement1Spanish = "special statement 1 - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph1Spanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.SpecialStatement1Spanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_SpecialStatement2Spanish__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement2Spanish = "special statement 2 - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph2Spanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.SpecialStatement2Spanish);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_MassMailInstructions__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailInstructions = "comments";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialInstructions.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailInstructions);
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_MinimumTaxAmount__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MinimumTaxAmount = 5.11m;
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.MinimumTaxAmount.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MinimumTaxAmount.ToString());
        }

        [Test][Retry(2)]
        public void Given_Jurisdiction_Default_has_a_Hold__should_return_the_expected_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var hold = TestObjects.GetOrCreateHold("A");
            ravenJurisdictionMassMailDefault.HoldKeys = new List<string>
            {
                hold.Key
            };
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.Holds.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            result.Holds.Count.ShouldBeEqualTo(1);
            var item = result.Holds.First();
            item.ShouldBeEqualTo(hold.Key);
        }
    }
}
