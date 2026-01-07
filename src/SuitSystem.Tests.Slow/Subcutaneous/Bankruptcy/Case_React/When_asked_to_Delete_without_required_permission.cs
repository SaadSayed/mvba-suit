using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        private static BankruptcyCaseReactModel CreateBankruptcy()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model).Id;
            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(id);
            return getResult;
        }

        [Test][Retry(2)]
        public void Should_get_permission_error()
        {
            var getResult = CreateBankruptcy();
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCaseReactControllerWrapper.Delete(getResult.Id, null, false));
        }
    }
}