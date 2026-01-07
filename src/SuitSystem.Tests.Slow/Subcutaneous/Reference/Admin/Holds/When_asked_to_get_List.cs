using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_get_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            var result = SubcutaneousHoldsControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Get()
        {
            var result = SubcutaneousHoldsControllerWrapper.List();
            var first = result.First();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<HoldsController>(c => c.Get(null));
            var getResult = SubcutaneousHoldsControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(first.Name);
        }
    }
}
