using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyTrustees
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonBankruptcyTrusteesController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonBankruptcyTrusteesController>(c => c.Create(null));
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateTrustee();
    
            var result = SubcutaneousCommonBankruptcyTrusteesControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            CreateTrustee(); // get several items in the list
            CreateTrustee();
            var model = CreateTrustee();
    
            var result = SubcutaneousCommonBankruptcyTrusteesControllerWrapper.List();
            var first = result.First(x => x.Id == model.Id);
    
            var getResult = SubcutaneousCommonBankruptcyTrusteesControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(model.Name);
        }
    
        private static CommonBankruptcyTrusteeModel CreateTrustee()
        {
            var model = new CommonBankruptcyTrusteeModel();
            Common.SetRequiredFields(model);
    
            var saveResult = SubcutaneousCommonBankruptcyTrusteesControllerWrapper.Create(model); // implicit
            model.Id = saveResult.Id;
            return model;
        }
    }
}