using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonServiceParties_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateCommonServicePartyReact();

            var result = SubcutaneousCommonServicePartiesReactControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Get()
        {
            CreateCommonServicePartyReact(); // get several items in the list
            CreateCommonServicePartyReact();
            var model = CreateCommonServicePartyReact();

            var result = SubcutaneousCommonServicePartiesReactControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Description.ShouldBeEqualTo(model.Description);
        }

        private static CommonServicePartyReactModel CreateCommonServicePartyReact()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonServicePartiesReactController>(c => c.Create(null));
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model); // implicit
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<CommonServicePartiesReactController>(c => c.Create(null));
            return createResult;
        }
    }
}