using System;

using FluentAssert;
using FluentAssert.Exceptions;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Counties
{
    [TestFixture]
    public class When_enable_efiling_link_is_false : SubcutaneousIntegrationTestBaseWithEFilingFunctions
    {
        private const string CountyName = "Gregg";

        [Test][Retry(2)]
        public void Should_hide_the_EFile_button_on_the_case_details_page()
        {
            EnsureLegalDocumentsExist();

            try
            {
                Start.OnHomePage()
                    .Menu().Reference().Counties()
                    .EditCountyWithName(CountyName)
                    .OpenCaseConfiguration()
                    .EnableEfiling(true)
                    .EnableEfilingLink(false)  // <------------
                    .SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2);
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
            Start.OnHomePage()
                .Menu()
                .Case()
                .CreateCase()
                .AddSuit_click_Create_Case()
                .FillMinimalFieldsWithCounty(CountyName)
                .Save()
                .ReturnToCaseDetail()
                .Do(
                    x => x.IsEFilingLinkEnabled.ShouldBeFalse()
                );
        }
    }
}
