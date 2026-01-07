using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.DefendantsControllerTests
{
    [TestFixture]
    public class When_asked_to_Sort : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_case_id_and_sort_order_for_two_defendants_on_that_case__Should_sort_the_defendants_on_the_given_case_and_return_success()
        {
            var @case = Common.CreateCase();
            var defendant1 = Common.CreateDefendant(@case);
            var defendant2 = Common.CreateDefendant(@case, "john");

            var orderedDefendantsBefore = @case.Defendants.OrderBy(x => x.DisplayOrderNumber).ToList();
            orderedDefendantsBefore.First().Id.ShouldBeEqualTo(defendant1.Id);
            orderedDefendantsBefore.Last().Id.ShouldBeEqualTo(defendant2.Id);

            SubcutaneousDefendantsControllerWrapper.Sort(@case, new List<int> { defendant2.Id, defendant1.Id });

            var orderedDefendantsAfter = @case.Defendants.OrderBy(x => x.DisplayOrderNumber).ToList();
            orderedDefendantsAfter.First().Id.ShouldBeEqualTo(defendant2.Id);
            orderedDefendantsAfter.Last().Id.ShouldBeEqualTo(defendant1.Id);
        }
    }
}
