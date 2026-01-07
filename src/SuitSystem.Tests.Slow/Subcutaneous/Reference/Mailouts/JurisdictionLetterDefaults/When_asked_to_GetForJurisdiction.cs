using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults
{
    [TestFixture]
    public class When_asked_to_GetForJurisdiction : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_populated_list()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Common.PopulateRequiredFields(input);

            SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var listResult = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.GetForJurisdiction(jurisdiction.Key);
            listResult.Count.ShouldBeGreaterThan(0);
            listResult.All(x=>x.JurisdictionDefaultId == jurisdiction.Key).ShouldBeTrue();
            var item = listResult.First();
            var letterTemplate = IoCUtility.GetInstance<IMediator>().TryGetLetterTemplate(item.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            item.LetterTemplateName.ShouldBeEqualTo(letterTemplate.Name);
        }
    }
}