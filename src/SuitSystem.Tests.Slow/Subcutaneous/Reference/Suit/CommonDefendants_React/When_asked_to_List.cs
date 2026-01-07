using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_populate_the_list()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.Create(null));
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.Create(null));

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.List());
            var listResult = SubcutaneousCommonDefendantsReactControllerWrapper.List();
            listResult.Count.ShouldBeEqualTo(1);
            listResult.First().Id.ShouldBeEqualTo(createResult.Id);

        }
    }
}
