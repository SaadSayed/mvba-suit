using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_List_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_populate_the_list()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.List());
            var listResult = SubcutaneousCoPlaintiffsControllerWrapper.List();
            listResult.Count.ShouldBeEqualTo(1);
            listResult.First().Id.ShouldBeEqualTo(createResult.Id);

        }
    }

    [TestFixture]
    public class When_asked_to_List_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_populate_the_list()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.List());
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCoPlaintiffsControllerWrapper.List());
        }
    }
}
