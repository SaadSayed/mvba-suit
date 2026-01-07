using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_the_id_of_an_existing_JurisdictionLetterDefault__Should_delete_it()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            var createResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var listResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.GetForJurisdiction(jurisdiction.Key);
            listResult.Count.ShouldBeGreaterThan(0);

            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Delete(createResult.Id);

            listResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.GetForJurisdiction(jurisdiction.Key);
            listResult.Count.ShouldBeEqualTo(0);
        }
    }
}