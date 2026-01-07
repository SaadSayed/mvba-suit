using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.DocumentGeneration
{
    [TestFixture]
    public class When_asked_to_GetSetup : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_populate_DocumentCategories()
        {
            var setup = SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.GetSetup();
            setup.DocumentCategories.Count.ShouldBeEqualTo(DocumentSelectionType.BankruptcyCase.DisplayDocumentCategories.Length);
            setup.DocumentCategories.Any(x=>x.Key == DocumentCategory.BankruptcyClaims.Key).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Should_populate_DocumentTypes()
        {
            var setup = SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.GetSetup();
            setup.DocumentTypes.Count.ShouldBeEqualTo(DocumentSelectionType.BankruptcyCase.DisplayDocumentCategories.SelectMany(x=>x.GetDocumentTypes(DocumentSelectionType.BankruptcyCase)).Count());
        }
    }
}