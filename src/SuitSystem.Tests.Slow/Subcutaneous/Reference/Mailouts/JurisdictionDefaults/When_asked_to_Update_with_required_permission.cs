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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionDefaultsController>(c => c.Update(null));
        }

        [Test][Retry(2)]
        public void Given_ContactName_is_changed__should_return_the_updated_value()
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

            result.ContactName = "Bob";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactName.ShouldBeEqualTo(result.ContactName);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactName.ShouldBeEqualTo(updated.ContactName);
        }

        [Test][Retry(2)]
        public void Given_ContactType_is_changed__should_return_the_updated_value()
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

            result.ContactType = "cell";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactType.ShouldBeEqualTo(result.ContactType);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactType.ShouldBeEqualTo(updated.ContactType);
        }

        [Test][Retry(2)]
        public void Given_Phone_Number_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailPhoneInfo = "Mary @ 512 555 1212";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailPhoneInfo);

            result.ContactPhone = "Bob @ 512 444 1111";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactPhone.ShouldBeEqualTo("Bob @ 512 444 1111");

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(updated.ContactPhone);
        }

        [Test][Retry(2)]
        public void Given_Phone_Number_Extension_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailPhoneInfo = "Ext 66 or 67";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailPhoneInfo);

            result.ContactPhone = "Mary @ ext 222";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactPhone.ShouldBeEqualTo(result.ContactPhone);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactPhone.ShouldBeEqualTo(updated.ContactPhone);
        }

        [Test][Retry(2)]
        public void Given_Fax_Number_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailFaxInfo = "512 555 1212 or 512 555 2222";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailFaxInfo);

            result.ContactFax = "512 444 1111 or 737 555 2222";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactFax.ShouldBeEqualTo(result.ContactFax);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(updated.ContactFax);
        }

        [Test][Retry(2)]
        public void Given_Fax_Number_Extension_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailFaxInfo = "Bob or Mary";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MassMailFaxInfo);

            result.ContactFax = "ext 222";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactFax.ShouldBeEqualTo(result.ContactFax);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactFax.ShouldBeEqualTo(updated.ContactFax);
        }

        [Test][Retry(2)]
        public void Given_Email_is_changed__should_return_the_updated_value()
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

            result.ContactEmail = "222";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ContactEmail.ShouldBeEqualTo(result.ContactEmail);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ContactEmail.ShouldBeEqualTo(updated.ContactEmail);
        }

        [Test][Retry(2)]
        public void Given_LetterName_is_changed__should_return_the_updated_value()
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

            result.LetterName = "kk2";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.LetterName.ShouldBeEqualTo(result.LetterName);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.LetterName.ShouldBeEqualTo(updated.LetterName);
        }

        [Test][Retry(2)]
        public void Given_PayName_is_changed__should_return_the_updated_value()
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

            result.PayName = "Bob";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.PayName.ShouldBeEqualTo(result.PayName);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayName.ShouldBeEqualTo(updated.PayName);
        }

        [Test][Retry(2)]
        public void Given_PaymentInfo_is_changed__should_return_the_updated_value()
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

            result.PaymentInformation = "mvba";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.PaymentInformation.ShouldBeEqualTo(result.PaymentInformation);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PaymentInformation.ShouldBeEqualTo(updated.PaymentInformation);
        }

        [Test][Retry(2)]
        public void Given_CreditCardStatement_is_changed__should_return_the_updated_value()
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

            result.ElectronicPayment = "cc info";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ElectronicPayment.ShouldBeEqualTo(result.ElectronicPayment);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ElectronicPayment.ShouldBeEqualTo(updated.ElectronicPayment);
        }

        [Test][Retry(2)]
        public void Given_PayInPersonStatement_is_changed__should_return_the_updated_value()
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

            result.PayInPerson = "700 Jeffrey Way";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.PayInPerson.ShouldBeEqualTo(result.PayInPerson);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayInPerson.ShouldBeEqualTo(updated.PayInPerson);
        }

        [Test][Retry(2)]
        public void Given_SpecialStatement1_is_changed__should_return_the_updated_value()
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

            result.SpecialParagraph1 = "now";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.SpecialParagraph1.ShouldBeEqualTo(result.SpecialParagraph1);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph1.ShouldBeEqualTo(updated.SpecialParagraph1);
        }

        [Test][Retry(2)]
        public void Given_SpecialStatement2_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement2 = "special statement 2";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            result.SpecialParagraph2 = "later";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.SpecialParagraph2.ShouldBeEqualTo(result.SpecialParagraph2);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph2.ShouldBeEqualTo(updated.SpecialParagraph2);
        }

        [Test][Retry(2)]
        public void Given_LetterNameSpanish_is_changed__should_return_the_updated_value()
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

            result.LetterNameSpanish = "kk2 - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.LetterNameSpanish.ShouldBeEqualTo(result.LetterNameSpanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.LetterNameSpanish.ShouldBeEqualTo(updated.LetterNameSpanish);
        }
        
        [Test][Retry(2)]
        public void Given_PaymentInfoSpanish_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.PaymentInfo = "payment info - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PaymentInformationSpanish.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.PaymentInfoSpanish);

            result.PaymentInformationSpanish = "mvba - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.PaymentInformationSpanish.ShouldBeEqualTo(result.PaymentInformationSpanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PaymentInformationSpanish.ShouldBeEqualTo(updated.PaymentInformationSpanish);
        }

        [Test][Retry(2)]
        public void Given_CreditCardStatementSpanish_is_changed__should_return_the_updated_value()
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

            result.ElectronicPaymentSpanish = "cc info - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.ElectronicPaymentSpanish.ShouldBeEqualTo(result.ElectronicPaymentSpanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.ElectronicPaymentSpanish.ShouldBeEqualTo(updated.ElectronicPaymentSpanish);
        }

        [Test][Retry(2)]
        public void Given_PayInPersonStatementSpanish_is_changed__should_return_the_updated_value()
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

            result.PayInPerson = "700 Jeffrey Way - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.PayInPersonSpanish.ShouldBeEqualTo(result.PayInPersonSpanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.PayInPersonSpanish.ShouldBeEqualTo(updated.PayInPersonSpanish);
        }

        [Test][Retry(2)]
        public void Given_SpecialStatement1Spanish_is_changed__should_return_the_updated_value()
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

            result.SpecialParagraph1Spanish = "now - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.SpecialParagraph1Spanish.ShouldBeEqualTo(result.SpecialParagraph1Spanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph1Spanish.ShouldBeEqualTo(updated.SpecialParagraph1Spanish);
        }

        [Test][Retry(2)]
        public void Given_SpecialStatement2Spanish_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.SpecialStatement2Spanish = "special statement 2 - Spanish";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            result.SpecialParagraph2Spanish = "later - Spanish";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.SpecialParagraph2Spanish.ShouldBeEqualTo(result.SpecialParagraph2Spanish);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialParagraph2Spanish.ShouldBeEqualTo(updated.SpecialParagraph2Spanish);
        }

        [Test][Retry(2)]
        public void Given_MassMailInstructions_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailInstructions = "comments";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            result.SpecialInstructions = "Thursdays";
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.SpecialInstructions.ShouldBeEqualTo(result.SpecialInstructions);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            result.SpecialInstructions.ShouldBeEqualTo(updated.SpecialInstructions);
        }

        [Test][Retry(2)]
        public void Given_a_Hold_is_changed__should_return_the_updated_value()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            var hold = TestObjects.GetOrCreateHold("A");

            result.Holds = new[] { hold.Key };
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.Holds.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            updated.Holds.Count.ShouldBeEqualTo(1);
            var item = updated.Holds.First();
            item.ShouldBeEqualTo(hold.Key);

            // make sure it actually stored
            result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            // ReSharper disable once PossibleNullReferenceException
            result.Holds.Count.ShouldBeEqualTo(1);
            item = updated.Holds.First();
            item.ShouldBeEqualTo(hold.Key);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Hold_key__should_return_an_error()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            var hold = TestObjects.GetOrCreateHold("A");

            result.Holds = new[] { hold.Key + "X" };
            SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.Id.ShouldBeEqualTo(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.JurisdictionName.ShouldBeEqualTo(jurisdiction.GetContractSortNameWithOfflineStatus());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JuMinimumTaxAmount()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L022");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);
            var updated = SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result);
            updated.MinimumTaxAmount.ShouldBeEqualTo(ravenJurisdictionMassMailDefault.MinimumTaxAmount.ToString());
        }
    }
}