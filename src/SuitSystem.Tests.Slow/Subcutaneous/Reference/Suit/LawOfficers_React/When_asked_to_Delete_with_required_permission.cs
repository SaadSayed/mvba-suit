using System.Collections.Generic;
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
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersReactController>(c => c.Create(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersReactController>(c => c.Delete(null));
        }

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            var result = SubcutaneousLawOfficersReactControllerWrapper.Delete(new[]{model.Id});
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }


        [Test]
        [Retry(2)]
        public void Given_one_item__should_delete_the_item()
        {
            var item1 = CreateLawOfficer();

            SubcutaneousLawOfficersReactControllerWrapper.Delete(new List<string> { item1.Id }); // implicit
            var listResult = SubcutaneousLawOfficersReactControllerWrapper.List();
            listResult.Any(x => x.Id == item1.Id).ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_multiple_items__should_delete_the_items()
        {
            var item1 = CreateLawOfficer(); // get several items in the list
            var item2 = CreateLawOfficer();
            var item3 = CreateLawOfficer();

            SubcutaneousLawOfficersReactControllerWrapper.Delete(new List<string> { item1.Id, item3.Id }); // implicit
            var listResult = SubcutaneousLawOfficersReactControllerWrapper.List();
            listResult.Any(x => x.Id == item1.Id).ShouldBeFalse();
            listResult.Any(x => x.Id == item3.Id).ShouldBeFalse();
            listResult.Any(x => x.Id == item2.Id).ShouldBeTrue();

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