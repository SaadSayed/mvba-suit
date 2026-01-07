using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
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
        public void Should_delete_the_case()
        {
            var editResult = CreateBankruptcy();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCaseController>(c => c.Delete(null));
            SubcutaneousBankruptcyCaseControllerWrapper.Delete(editResult.Id);
        }
    }
}