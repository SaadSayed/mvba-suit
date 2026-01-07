using System.Diagnostics;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Tracts
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var @case = Common.CreateCase();
            var model = SubcutaneousTractControllerWrapper.New(@case.Id.ToString());
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousTractControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var ravenSuitCase = IoCUtility.GetInstance<IMediator>().TryGetSuitCaseFromRavenDb(@case.Id.ToString());
            Debug.Assert(ravenSuitCase != null, nameof(ravenSuitCase) + " != null");
            var ravenTractsBefore = ravenSuitCase.GetActiveTracts();
            ravenTractsBefore.Count.ShouldBeEqualTo(1);

            var deleteResult = SubcutaneousTractControllerWrapper.Delete(model.Id);
            deleteResult.IsSuccess().ShouldBeTrue(() => deleteResult.Text);

            var ravenTractsAfter = ravenSuitCase.GetActiveTracts();
            ravenTractsAfter.Count.ShouldBeEqualTo(0);
        }
    }
}