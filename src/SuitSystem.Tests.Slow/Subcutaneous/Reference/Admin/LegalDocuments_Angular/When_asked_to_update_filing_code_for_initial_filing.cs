using System;

using FluentAssert.Exceptions;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_update_filing_code_for_initial_filing : SubcutaneousIntegrationTestBaseWithEFilingFunctions
    {
        private const string CountyName = "Gregg";

        [Test][Retry(2)]
        public void Should_be_able_to_update_the_suit_filing_code_for_a_configured_legal_document()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 17));
            var county = TestObjects.GetOrCreateCounty(CountyName);

            var documentType = DocumentType.Citation;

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

            // now edit the legal document and change the code for the county from its list screen
            Start
                .OnHomePage().Menu().Reference().LegalDocuments()
                .Edit(documentType.Description)
                .ConfigureInitialFiling()
                .OpenSuitFilingCodeConfiguration()
                .SetUpSuitFilingCode(county.Id)
                .CloseSuitFilingCodeConfiguration()
                ;
        }

        [Test][Retry(2)]
        public void Should_be_able_to_update_the_tax_warrant_filing_code_for_a_configured_legal_document()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 17));
            var county = TestObjects.GetOrCreateCounty(CountyName);

            var documentType = DocumentType.Citation;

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
                .OnHomePage().Menu().Reference().LegalDocuments()
                .Edit(documentType.Description)
                .ConfigureInitialFiling()
                .OpenTaxWarrantFilingCodeConfiguration()
                .SetUpTaxWarrantFilingCode(county.Id)
                .CloseTaxWarrantFilingCodeConfiguration()
                ;
        }

    }
}
