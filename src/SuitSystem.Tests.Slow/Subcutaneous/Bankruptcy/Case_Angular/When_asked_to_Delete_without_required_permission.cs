using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
            base.After_Each_Test();
        }

        private static BankruptcyCaseEditAngularModel CreateBankruptcy()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var editResult = SubcutaneousBankruptcyCaseControllerWrapper.Edit(id);
            return editResult;
        }

        [Test][Retry(2)]
        public void Should_get_permission_error()
        {
            var editResult = CreateBankruptcy();
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCaseControllerWrapper.Delete(editResult.Id, null, false));
        }
    }
}