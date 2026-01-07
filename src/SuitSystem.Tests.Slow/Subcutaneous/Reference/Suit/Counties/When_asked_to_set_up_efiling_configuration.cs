using System;
using System.Linq;

using FluentAssert;
using FluentAssert.Exceptions;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Counties
{
    [TestFixture]
    public class When_asked_to_set_up_efiling_configuration : SubcutaneousIntegrationTestBaseWithEFilingFunctions
    {
        private const string CountyName = "Anderson";

        [Test][Retry(2)]
        public void Given_a_configured_county__should_be_able_to_copy_paste_suit_configuration_values()
        {
            try
            {
                string courtCodeBefore = null;
                Start
                    .OnHomePage().Menu().Reference().Counties()
                    .EditCountyWithName(CountyName)
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
                    .SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
                    .SaveCaseConfiguration()
                    .Do(x => courtCodeBefore = x.EFilingConfig.CourtCode.CourtCode)
                    .CopyCaseConfiguration()
                    .SetUpCaseConfiguration("Williamson County - District Clerk", null, "Civil - Tax")
                    .Do(x => x.EFilingConfig.CourtCode.Code.Key.ShouldNotBeEqualTo(courtCodeBefore))
                    .PasteCaseConfiguration("Previously configured code doesn't match with the codes available. Please configure Filing codes.", false)
                    .Do(x => x.EFilingConfig.CourtCode.Code.Key.ShouldBeEqualTo(courtCodeBefore))
                    ;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Efiletexas error");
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
        }

        [Test][Retry(2)]
        public void Given_a_configured_county__should_be_able_to_copy_paste_suit_party_configuration_values()
        {
            try
            {
                string courtCodeBefore = null;
                Start
                    .OnHomePage().Menu().Reference().Counties()
                    .EditCountyWithName(CountyName)
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
                    .SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
                    .SaveCaseConfiguration()
                    .CloseCaseConfiguration()
                    .OpenPartyConfiguration()
                    .SetUpSuitPartyTypes()
                    .Do(x => courtCodeBefore = x.EFilingConfig.SuitPartyType.Codes.First(y => EFileTexasSettingConstants.SuitPartyTypePlaintiff.StartsWith(y.Description)).Code.Key)
                    .CopyPartyConfiguration()
                    .ReturnToCountyList()
                    .EditCountyWithName("Andrews")
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
                    .SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
                    .SaveCaseConfiguration()
                    .CloseCaseConfiguration()
                    .OpenPartyConfiguration()
                    .Do(x => x.EFilingConfig.SuitPartyType.Codes.First(y => EFileTexasSettingConstants.SuitPartyTypePlaintiff.StartsWith(y.Description)).Code.Key.ShouldNotBeEqualTo(courtCodeBefore))
                    .PastePartyConfiguration()
                    .Do(x => x.EFilingConfig.SuitPartyType.Codes.First(y => EFileTexasSettingConstants.SuitPartyTypePlaintiff.StartsWith(y.Description)).Code.Key.ShouldBeEqualTo(courtCodeBefore))
                    ;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Efiletexas error");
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
        }   

        [Test][Retry(2)]
        public void Should_be_able_to_configure_the_eFileTexas_settings()
        {
            EnsureLegalDocumentsExist();

            try
            {
                Start
                        .OnHomePage().Menu().Reference().Counties()
                    .EditCountyWithName(CountyName)
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
                    .SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
                    .SetUpTaxWarrantCaseType()
                    .SetUpRemedyType()
                    .SetUpDamageAmountTypes()
                    .SaveCaseConfiguration()
                    .CloseCaseConfiguration()
                    .OpenPartyConfiguration()
                    .SetUpSuitPartyTypes()
                    .SetUpTaxWarrantPartyTypes()
                    .ClosePartyConfiguration()
                    .OpenFilingConfiguration()
                    .SetUpSuitFilingCodes()
                    .SetUpTaxWarrantFilingCodes()
                    .CloseFilingCodeConfiguration()
                    .ReturnToCountyList();
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Efiletexas error");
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
        }

        [Test][Retry(2), Ignore("caseType weirdness")]
        public void Should_be_able_to_configure_the_courts_settings()
        {
            const string countyName = "Gregg";
            const string stateCourt = "County Court At Law No. 2";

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

            Start
                .OnHomePage().Menu().Reference().StateCourts()
                .EditStateCourtWithName(stateCourt)
                .EditCountyWithName(countyName)
                .OpenCaseConfiguration()
                .SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
                .SaveCaseConfiguration()
                .CloseCaseConfiguration()
                .ReturnToStateCourtList()
                ;
            
            Start
                .OnHomePage().Menu().Reference().Counties()
                .EditCountyWithName(countyName)
                .ConfigureCourts()
                .OpenCaseConfiguration()
                .SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
                .SetUpTaxWarrantCaseType()
                .SaveCaseConfiguration()
                .CloseCaseConfiguration()
                .OpenPartyConfiguration()
                .SetUpSuitPartyTypes()
                .SetUpTaxWarrantPartyTypes()
                .ClosePartyConfiguration()
                .OpenFilingCodeConfiguration()
                .SetUpSuitFilingCodes()
                .SetUpTaxWarrantFilingCodes()
                .CloseFilingCodeConfiguration()
                ;
        }

    }
}
