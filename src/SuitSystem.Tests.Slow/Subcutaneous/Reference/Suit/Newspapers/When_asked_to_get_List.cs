using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Newspapers
{
    [TestFixture]
    public class When_asked_to_get_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateNewspaper();

            var result = SubcutaneousNewspapersControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Get()
        {
            CreateNewspaper(); // get several items in the list
            CreateNewspaper();
            var model = CreateNewspaper();

            var result = SubcutaneousNewspapersControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousNewspapersControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        private static NewspaperModel CreateNewspaper()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<NewspapersController>(c => c.Create(null));
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model); // implicit
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<NewspapersController>(c => c.Create(null));
            return createResult;
        }
    }
}