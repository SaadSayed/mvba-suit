using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersReactController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateLawOfficer();

            var result = SubcutaneousLawOfficersReactControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            CreateLawOfficer(); // get several items in the list
            CreateLawOfficer();
            var model = CreateLawOfficer();

            var result = SubcutaneousLawOfficersReactControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        private static LawOfficerReactModel CreateLawOfficer()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model); // implicit
            return saveResult;
        }
    }
}