using System;
using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    public static class Common
    {
        public static void PopulateJurisdictionDefaultFields(Jurisdiction jurisdiction, params Action<RavenJurisdictionMassMailDefault>[] massMailDefaultSetters)
        {
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            jurisdiction.MailingAddress = new Address
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665"
            };
            jurisdiction.BranchOffice = new Office
            {
                Name = "Branch ofc",
                MailingAddress = new Address
                {
                    Street = "710 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665"
                }
            };
            jurisdiction.FieldOffice = new Office
            {
                Name = "Field ofc",
                MailingAddress = new Address
                {
                    Street = "720 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665"
                }
            };
            jurisdiction.AlternateReturnAddress = new Address
            {
                Street = "730 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665"
            };
            jurisdiction.AlternateAddress = new Address
            {
                Street = "740 Jeffrey Way",
                City = "Round Rock",
                State = State.Texas,
                ZipCode = "78665"
            };
            jurisdiction.Phone = new Phone
            {
                Number = "512 400 8786",
                Extension = "42"
            };
            jurisdiction.AlternatePhoneNumber = "512 400 8786 x42";
            jurisdiction.TaxCollectorName = "Bob Jones";
            jurisdiction.SigningAttorney = TestObjects.AnyAttorney;
            jurisdiction.LegalAssistant = TestObjects.AnyLegalAssistant;

            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.LetterName = "letter name";
            ravenJurisdictionMassMailDefault.PayName = "pay name";
            ravenJurisdictionMassMailDefault.PaymentInfo = "payment info";
            ravenJurisdictionMassMailDefault.CreditCardStatement = "electronic payment info";
            ravenJurisdictionMassMailDefault.PayInPersonStatement = "in person payment info";
            ravenJurisdictionMassMailDefault.SpecialStatement1 = "special statement 1";
            ravenJurisdictionMassMailDefault.SpecialStatement2 = "special statement 2";
            ravenJurisdictionMassMailDefault.MinimumTaxAmount = 5.52m;
            ravenJurisdictionMassMailDefault.DefaultReturnAddressType = LetterAddressType.Jurisdiction;
            ravenJurisdictionMassMailDefault.DefaultLetterheadAddressType = LetterAddressType.Alternate;
            ravenJurisdictionMassMailDefault.DefaultLetterPhoneNumberType = LetterPhoneNumberType.Jurisdiction;
            ravenJurisdictionMassMailDefault.NumberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths[new Random().Next(GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Length)];
            ravenJurisdictionMassMailDefault.MassMailContactName = "Mary";
            ravenJurisdictionMassMailDefault.MassMailContactType = "Free text";
            ravenJurisdictionMassMailDefault.MassMailPhoneInfo = "512 555 1212 ext 42";
            ravenJurisdictionMassMailDefault.MassMailFaxInfo ="512 333 1212 ext 24";
            ravenJurisdictionMassMailDefault.MassMailEmail = "a@b.com";

            var hardship = TestObjects.GetOrCreateHold("Hardship");
            ravenJurisdictionMassMailDefault.HoldKeys = new List<string>
            {
                hardship.Key
            };

            foreach (var setter in massMailDefaultSetters)
            {
                setter(ravenJurisdictionMassMailDefault);
            }

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);
        }

        public static void PopulateRequiredFields(CreateJurisdictionLetterDefault.Request request, params Action<CreateLetterTemplate.Request>[] setters)
        {
            if (string.IsNullOrEmpty(request.LetterTemplateId))
            {
                var model = LetterTemplates.Common.NewLetterTemplate();
                foreach (var setter in setters)
                {
                    setter(model);
                }

                var letterTemplate = SubcutaneousLetterTemplatesControllerWrapper.Create(model);
                request.LetterTemplateId = letterTemplate.Id;

            }
        }
    }
}