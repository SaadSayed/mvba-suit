using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<USAttorney>());
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateUSAttorneyReact();

            var result = SubcutaneousUSAttorneysReactControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Get()
        {
            CreateUSAttorneyReact(); // get several items in the list
            CreateUSAttorneyReact();
            var model = CreateUSAttorneyReact();

            var result = SubcutaneousUSAttorneysReactControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.CourtDivision.ShouldBeEqualTo(model.CourtDivision);
        }

        private static USAttorneyReactModel CreateUSAttorneyReact()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<USAttorneysReactController>(c => c.Create(null));
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model); // implicit
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<USAttorneysReactController>(c => c.Create(null));
            return createResult;
        }
    }
}