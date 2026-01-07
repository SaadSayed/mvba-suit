using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyPacerNameCorrections
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyPacerNameCorrectionsController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyPacerNameCorrectionsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_return_items()
        {
            CreateBankruptcyPacerNameCorrection();

            var result = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.List();
            result.ShouldNotBeNull();
            result.Count.ShouldBeGreaterThan(0);
        }

        [Test][Retry(2)]
        public void Given_items_exist__should_be_able_to_use_a_returned_id_to_call_Edit()
        {
            CreateBankruptcyPacerNameCorrection(); // get several items in the list
            CreateBankruptcyPacerNameCorrection();
            var model = CreateBankruptcyPacerNameCorrection();

            var result = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.List();
            var first = result.First(x=>x.Id == model.Id);

            var getResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Get(first.Id);
            getResult.ShouldNotBeNull();
            getResult.PacerName.ShouldBeEqualTo(model.PacerName);
        }

        private static BankruptcyPacerNameCorrectionModel CreateBankruptcyPacerNameCorrection()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model); // implicit
            return saveResult;
        }
    }
}