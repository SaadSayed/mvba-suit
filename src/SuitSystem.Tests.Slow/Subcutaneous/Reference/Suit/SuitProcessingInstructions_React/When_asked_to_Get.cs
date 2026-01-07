using System;
using System.Diagnostics;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.SuitProcessingInstructions_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var repository = IoCUtility.GetInstance<IRepository>();
            var jurisdictions = repository.GetAll<Jurisdiction>();
            repository.DeleteAll(jurisdictions);
        }

        private static void PopulateRequiredFields(GetSuitProcessingInstructionReact.Request request)
        {
            var jurisdiction = TestObjects.AnyJurisdiction;
            request.JurisdictionKey = jurisdiction.Key;
            request.CountyKey = jurisdiction.County.Key;

            var mediator = IoCUtility.GetInstance<IMediator>();
            var countyInstructions = mediator.TryGetSuitProcessingInstruction(request.CountyKey);
            if (countyInstructions is null)
            {
                countyInstructions = new SuitProcessingInstruction
                {
                    CountyKey = jurisdiction.County.Key,
                    Instructions = "Knock once."
                };
                mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(countyInstructions)).Wait();
            }
            var jurisdictionInstructions = mediator.TryGetSuitProcessingInstruction(request.JurisdictionKey);
            if (jurisdictionInstructions is null)
            {
                jurisdictionInstructions = new SuitProcessingInstruction
                {
                    JurisdictionKey = jurisdiction.Key,
                    Instructions = "Check it twice."
                };
                mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(jurisdictionInstructions)).Wait();
            }
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_return_a_success_alert()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);

            SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_an_invalid_JurisdictionKey__should_return_an_error_alert()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            request.JurisdictionKey += "Q";

            SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test]
        [Retry(2)]
        public void Given_an_invalid_CountyKey__should_return_an_error_alert()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            request.CountyKey += "Q";

            SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request, expectSuccess: false, expectedStatusCode:404);
        }

        [Test]
        [Retry(2)]
        public void Given_an_valid_CountyKey_that_is_not_linked_to_the_Jurisdiction__should_return_an_error_alert()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            request.CountyKey = TestObjects.GetOrCreateCounty("Bazaar").Key;

            SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_County()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey));
            getResult.County.Key.ShouldBeEqualTo(expected.Key);
            getResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ServiceOfficer()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var options = SubcutaneousListsControllerWrapper.GetServiceOfficers();
            var identifier = options[new Random().Next(options.Count)].Identifier;
            county.ServiceOfficer = ServiceOfficer.GetFor(identifier);

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(county.ServiceOfficer);
            getResult.ServiceOfficer.Key.ShouldBeEqualTo(expected.Key);
            getResult.ServiceOfficer.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SalesOfficer()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var options = SubcutaneousListsControllerWrapper.GetServiceOfficers();
            var identifier = options[new Random().Next(options.Count)].Identifier;
            county.SalesOfficer = ServiceOfficer.GetFor(identifier);

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(county.SalesOfficer);
            getResult.SalesOfficer.Key.ShouldBeEqualTo(expected.Key);
            getResult.SalesOfficer.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NumberOfDaysToPostDateLetters()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 10);
            jurisdiction.NumberOfDaysToPostDateLetters = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.NumberOfDaysToPostDateLetters.ShouldBeEqualTo(expected.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NumberOfCitations()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = new Random().Next(1, 10);
            county.NumberOfCitations = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.NumberOfCitations.ShouldBeEqualTo(expected.ToString());
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacLetterCopies()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.TacLetterCopies = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.TacLetterCopies.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SendIntervenorPetition()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.SendIntervenorPetition = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.SendIntervenorPetition.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TacPetitionCopy()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.TacPetitionCopy = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.TacPetitionCopy.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CoverLetterToTac()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.CoverLetterToTac = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.CoverLetterToTac.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LisPendensOnAllCases()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.GenerateLisPendens = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.LisPendensOnAllCases.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = new Random().Next(1, 2) > 1;
            county.OutOfCountyPostage = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = new Random().Next(1, 2) > 1;
            county.CertifiedMailInStatePostage = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = new Random().Next(1, 2) > 1;
            county.CertifiedMailOutOfStatePostage = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CtaTaxSchedule()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Random().Next(1, 2) > 1;
            jurisdiction.CreateTaxSchedule = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.CtaTaxSchedule.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ContactPhoneForSuitLetters()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Phone
            {
                Number = "5125551212",
                Extension = "1234"
            };
            jurisdiction.SuitAlternatePhone = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.ContactPhoneForSuitLetters.ShouldBeEqualToPhone(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Jurisdiction()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new KeyAndDescriptionReactModel(jurisdiction);
            getResult.Jurisdiction.Key.ShouldBeEqualTo(expected.Key);
            getResult.Jurisdiction.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SigningAttorney()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            jurisdiction.SigningAttorney = new Attorney
            {
                Id = 1,
                BarNumber = "B1234",
                Name = "Mvba Attorney",
                Active = true
            };

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.SigningAttorney);
            getResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            getResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SecondaryAttorney()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            jurisdiction.SecondaryAttorney = new Attorney
            {
                Id = 2,
                BarNumber = "B12345",
                Name = "Mvba Attorney",
                Active = true
            };

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.SecondaryAttorney);
            getResult.SecondaryAttorney.Key.ShouldBeEqualTo(expected.Key);
            getResult.SecondaryAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_LegalAssistant()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            jurisdiction.LegalAssistant = new LegalAssistant
            {
                Id = 3,
                Name = "Mvba Legal Asst",
                Active = true
            };

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            var expected = new KeyAndDescriptionReactModel(jurisdiction.LegalAssistant);
            getResult.LegalAssistant.Key.ShouldBeEqualTo(expected.Key);
            getResult.LegalAssistant.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CountyInstructions()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var countyInstructions = IoCUtility.GetInstance<IMediator>().TryGetSuitProcessingInstruction(request.CountyKey);
            Debug.Assert(countyInstructions != null, nameof(countyInstructions) + " != null");

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.CountyInstructions.ShouldBeEqualTo(countyInstructions.Instructions);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_JurisdictionInstructions()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdictionInstructions = IoCUtility.GetInstance<IMediator>().TryGetSuitProcessingInstruction(request.JurisdictionKey);
            Debug.Assert(jurisdictionInstructions != null, nameof(jurisdictionInstructions) + " != null");

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.JurisdictionInstructions.ShouldBeEqualTo(jurisdictionInstructions.Instructions);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CountySeat()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = Guid.NewGuid().ToString();
            county.CountySeat = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.CountySeat.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxMasterName()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = Guid.NewGuid().ToString();
            county.TaxMasterName = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.TaxMasterName.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_TaxMasterTitle()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = Guid.NewGuid().ToString();
            county.TaxMasterTitle = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.TaxMasterTitle.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FilingCounties()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            jurisdiction.FilingCounties.Add(TestObjects.NewCounty);

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.FilingCounties.Count.ShouldBeEqualTo(1);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DisplayCountyNumber()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(request.CountyKey);
            var expected = new Random().Next(1,100);
            county.CountyNumber = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.DisplayCountyNumber.ShouldBeEqualTo(county.DisplayCountyNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaContactForSuitLetters()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = "Bob";
            jurisdiction.MvbaContactPerson = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.MvbaContactForSuitLetters.ShouldBeEqualTo(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_SuitContactOffice()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Office
            {
                Name = Guid.NewGuid().ToString(),
                OfficeType = OfficeType.Branch,
                MailingAddress = new Address
                {
                    CareOf = "MVBA",
                    Street = "700 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665",
                    ZipPlus = "0700"
                },
                PhoneNumber = new Phone { Number = "(940) 387-7475", Extension = "12"},
                FaxPhoneNumber = new Phone { Number = "(940) 380-1311", Extension = "32"},
                AlternatePhoneNumber = new Phone { Number = "(940) 387-2212", Extension = "22" },
                OfficeComment = "moo",
                ShippingAddress = new Address
                {
                    CareOf = "MVBA",
                    Street = "P.O. Box 1269",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78680",
                    ZipPlus = "1269"
                }
            };
            jurisdiction.SuitContactOffice = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.SuitContactOffice.ShouldBeEqualToOffice(expected);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MvbaOfficeForSuitLetters()
        {
            var request = new GetSuitProcessingInstructionReact.Request();
            PopulateRequiredFields(request);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(request.JurisdictionKey);
            var expected = new Office
            {
                Name = Guid.NewGuid().ToString(),
                OfficeType = OfficeType.Branch,
                MailingAddress = new Address
                {
                    CareOf = "MVBA",
                    Street = "700 Jeffrey Way",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78665",
                    ZipPlus = "0700"
                },
                PhoneNumber = new Phone { Number = "(940) 387-7475", Extension = "12"},
                FaxPhoneNumber = new Phone { Number = "(940) 380-1311", Extension = "32"},
                AlternatePhoneNumber = new Phone { Number = "(940) 387-2212", Extension = "22" },
                OfficeComment = "moo",
                ShippingAddress = new Address
                {
                    CareOf = "MVBA",
                    Street = "P.O. Box 1269",
                    City = "Round Rock",
                    State = State.Texas,
                    ZipCode = "78680",
                    ZipPlus = "1269"
                }
            };
            jurisdiction.LetterheadOffice = expected;

            var getResult = SubcutaneousSuitProcessingInstructionsReactControllerWrapper.Get(request);
            getResult.MvbaOfficeForSuitLetters.ShouldBeEqualToOffice(expected);
        }
        
    }
}