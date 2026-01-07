using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private HoldModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var repositoryFake = (RepositoryFake)RepositoryShim.GetRepository();
            repositoryFake.DeleteAll(repositoryFake.GetAll<Hold>());
            ThreadExtensions.RemoveKey(nameof(HoldCache));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<HoldsController>(c => c.Create(null));
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            _saved = SubcutaneousHoldsControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<HoldsController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousHoldsControllerWrapper.Update(_saved));
        }
    }
}