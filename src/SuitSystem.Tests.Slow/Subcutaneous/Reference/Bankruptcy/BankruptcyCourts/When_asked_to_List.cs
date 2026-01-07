using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyCourts
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyCourtsController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyCourtsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateBankruptcyCourt();

            var result = SubcutaneousBankruptcyCourtsControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            CreateBankruptcyCourt(); // get several items in the list
            CreateBankruptcyCourt();
            var model = CreateBankruptcyCourt();

            var result = SubcutaneousBankruptcyCourtsControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousBankruptcyCourtsControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.District.ShouldBeEqualTo(model.District);
        }

        private static BankruptcyCourtModel CreateBankruptcyCourt()
        {
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model); // implicit
            return saveResult;
        }
    }
}