using System;

using FluentAssert.Exceptions;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.EFile
{
    [UsedImplicitly]
    public class When_asked_to_create_a_new_filing_envelope
    {
        [TestFixture]
        public class Given_a_Case_with_signing_attorney_not_mapped_to_eFileTexas : SubcutaneousIntegrationTestBaseWithEFilingFunctions
        {
            private const string CountyName = "Gregg";

            [Test][Retry(2)]
            public void Should_show_error_message_that_the_attorney_is_not_mapped()
            {
                var attorney = TestObjects.AnyAttorney; // ensure attorney exists

                EnsureAttorneyCannotEFile(attorney);
                EnsureLegalDocumentsExist();
                try
                {
                    EnsureCountyIsConfigured(CountyName);
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Efiletexas error");
                    return;
                }
                catch (ShouldBeFalseAssertionException e)
                {
                    if (e.Message.Contains("Please configure Court Code onwards"))
                    {
                        Console.WriteLine("Efiletexas error");
                        return;
                    }
                    Assert.Fail(e.Message);
                }
                EnsureTestUserCanEFile();

                Start.OnHomePage()
                    .Suits()
                    .CreateNewCase().FillMinimalFieldsWithCounty(CountyName).Save()
                    .ReturnToCaseDetail()
                    .NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
                    .NewDefendant()
                    .FillMinimalFields()
                    .Save()
                    .ReturnToCase()
                    .EFile()
                    .CreateNewFilingEnvelope(SetupEFileTexasCaseFilingEnvelopeAngular.AttorneyNotMappedMessage, expectSuccess:false)
                    ;
            }
        }

        [TestFixture]
        public class Given_a_Case_with_no_defendants : SubcutaneousIntegrationTestBaseWithEFilingFunctions
        {
            private const string CountyName = "Gregg";

            [Test][Retry(2)]
            public void Should_show_error_message_that_the_defendants_do_not_exist()
            {
                var attorney = TestObjects.AnyAttorney; // ensure attorney exists

                EnsureAttorneyCanEfile(attorney);
                EnsureLegalDocumentsExist();
                try
                {
                    EnsureCountyIsConfigured(CountyName);
                }
                catch (InvalidOperationException )
                {
                    Console.WriteLine("Efiletexas error");
                    return;
                }
                catch (ShouldBeFalseAssertionException e)
                {
                    if (e.Message.Contains("Please configure Court Code onwards"))
                    {
                        Console.WriteLine("Efiletexas error");
                        return;
                    }
                    Assert.Fail(e.Message);
                }
                EnsureTestUserCanEFile();

                Start.OnHomePage()
                    .Menu().Reference().Counties()
                    .EditCountyWithName(CountyName)
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .EnableEfilingLink(true)
                    .SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
                    .ReturnToHomePage()
                    .Suits()
                    .CreateNewCase().FillMinimalFieldsWithCounty(CountyName).Save()
                    .ReturnToCaseDetail()
                    .NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
                    .EFile()
                    .CreateNewFilingEnvelope(SetupEFileTexasCaseFilingEnvelopeAngular.NoDefendantsMessage, false);
            }
        }

    }
}
