using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonBankruptcyAttorneysController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonBankruptcyAttorneysController>(c => c.Create(null));
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateAttorney();
    
            var result = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            CreateAttorney(); // get several items in the list
            CreateAttorney();
            var model = CreateAttorney();
    
            var result = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.List();
            var first = result.First(x => x.Id == model.Id);
    
            var getResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(model.Name);
        }
    
        private static CommonBankruptcyAttorneyModel CreateAttorney()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
    
            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model); // implicit
            model.Id = saveResult.Id;
            return model;
        }
    }
}