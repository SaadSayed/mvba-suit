using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            var model = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyCase.Id.ToString());
            Common.SetRequiredFields(model, bankruptcyCase);

            var saveResult = SubcutaneousBankruptcyTractControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var deleteResult = SubcutaneousBankruptcyTractControllerWrapper.Delete(model.Id);
            deleteResult.IsSuccess().ShouldBeTrue(() => deleteResult.Text);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_delete_a_BankruptcyTract()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Save()
                .Delete();

            Repository.GetAll<BankruptcyTract>().Count.ShouldBeEqualTo(0);
        }
    }
}