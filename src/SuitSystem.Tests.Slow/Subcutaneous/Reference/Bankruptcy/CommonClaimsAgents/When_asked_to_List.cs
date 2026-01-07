using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonClaimsAgents
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonClaimsAgentsReactController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonClaimsAgentsReactController>(c => c.Create(null));
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            Create();
    
            var result = SubcutaneousCommonClaimsAgentsReactControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }
    
        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            Create(); // get several items in the list
            Create();
            var model = Create();
    
            var result = SubcutaneousCommonClaimsAgentsReactControllerWrapper.List();
            var first = result.First(x => x.Id == model.Id);
    
            var getResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.AgentName.ShouldBeEqualTo(model.AgentName);
        }
    
        private static CommonClaimsAgentReactModel Create()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
    
            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model); // implicit
            model.Id = saveResult.Id;
            return model;
        }
    }
}