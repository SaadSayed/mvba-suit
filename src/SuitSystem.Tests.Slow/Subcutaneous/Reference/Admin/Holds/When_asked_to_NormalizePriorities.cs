using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_NormalizePriorities : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.HoldsController>(c => c.NormalizePriorities(null));
        }

        [Test][Retry(2)]
        public void Given_hold_ids_in_desired_order__Should_update_priorities_of_those_holds_to_match_the_requested_order()
        {
            var model1 = new HoldModel();
            HoldsCommon.SetRequiredFields(model1);
            var hold1 = SubcutaneousHoldsControllerWrapper.Create(model1);

            var model2 = new HoldModel();
            HoldsCommon.SetRequiredFields(model2);
            var hold2 = SubcutaneousHoldsControllerWrapper.Create(model2);

            var model3 = new HoldModel();
            HoldsCommon.SetRequiredFields(model3);
            var hold3 = SubcutaneousHoldsControllerWrapper.Create(model3);

            var model4 = new HoldModel();
            HoldsCommon.SetRequiredFields(model4);
            var hold4 = SubcutaneousHoldsControllerWrapper.Create(model4);

            var desiredOrder = new[] { hold4.Id, hold2.Id, hold1.Id, hold3.Id };

            SubcutaneousHoldsControllerWrapper.NormalizePriorities(desiredOrder); // implicit

            var list = SubcutaneousHoldsControllerWrapper.List().OrderBy(x=>x.Priority).Where(x=>desiredOrder.Contains(x.Id)).ToList();
            list[0].Id.ShouldBeEqualTo(hold4.Id); // all in requested order
            list[1].Id.ShouldBeEqualTo(hold2.Id);
            list[2].Id.ShouldBeEqualTo(hold1.Id);
            list[3].Id.ShouldBeEqualTo(hold3.Id);
            list.Select(x => x.Priority).Distinct().Count().ShouldBeEqualTo(4); // all different
        }
    }
}
