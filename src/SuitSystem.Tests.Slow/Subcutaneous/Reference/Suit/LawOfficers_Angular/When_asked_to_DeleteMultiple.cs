using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_DeleteMultiple : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersController>(c => c.Save(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<LawOfficersController>(c => c.DeleteMultiple(null));
        }

        [Test][Retry(2)]
        public void Given_one_item__should_delete_the_item()
        {
            var item1 = CreateLawOfficer();

            SubcutaneousLawOfficersControllerWrapper.DeleteMultiple(new List<string> { item1.Id }); // implicit
            var listResult = SubcutaneousLawOfficersControllerWrapper.List();
            listResult.Any(x=>x.Id == item1.Id).ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_multiple_items__should_delete_the_items()
        {
            var item1 = CreateLawOfficer(); // get several items in the list
            var item2 = CreateLawOfficer();
            var item3 = CreateLawOfficer();

            SubcutaneousLawOfficersControllerWrapper.DeleteMultiple(new List<string> { item1.Id, item3.Id }); // implicit
            var listResult = SubcutaneousLawOfficersControllerWrapper.List();
            listResult.Any(x=>x.Id == item1.Id).ShouldBeFalse();
            listResult.Any(x=>x.Id == item3.Id).ShouldBeFalse();
            listResult.Any(x=>x.Id == item2.Id).ShouldBeTrue();

        }

        private static LawOfficerAngularModel CreateLawOfficer()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersControllerWrapper.Save(model); // implicit
            return saveResult;
        }
    }
}