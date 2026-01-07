using System.Collections.Generic;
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
    public class When_asked_to_Delete_multiple : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyPacerNameCorrectionsController>(c => c.List());
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyPacerNameCorrectionsController>(c => c.Create(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<BankruptcyPacerNameCorrectionsController>(c => c.Delete(null));
        }

        [Test][Retry(2)]
        public void Given_one_item__should_delete_the_item()
        {
            var item1 = CreateBankruptcyPacerNameCorrection();

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Delete(new List<string> { item1.Id }); // implicit
            var listResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.List();
            listResult.Any(x=>x.Id == item1.Id).ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_multiple_items__should_delete_the_items()
        {
            var item1 = CreateBankruptcyPacerNameCorrection(); // get several items in the list
            var item2 = CreateBankruptcyPacerNameCorrection();
            var item3 = CreateBankruptcyPacerNameCorrection();

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Delete(new List<string> { item1.Id, item3.Id }); // implicit
            var listResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.List();
            listResult.Any(x=>x.Id == item1.Id).ShouldBeFalse();
            listResult.Any(x=>x.Id == item3.Id).ShouldBeFalse();
            listResult.Any(x=>x.Id == item2.Id).ShouldBeTrue();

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