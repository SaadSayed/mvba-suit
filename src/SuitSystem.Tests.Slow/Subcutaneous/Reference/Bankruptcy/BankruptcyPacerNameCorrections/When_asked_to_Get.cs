using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyPacerNameCorrections
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private BankruptcyPacerNameCorrectionModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPacerNameCorrectionsController>(c => c.Create(null));
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model);
        }

        
        [Test][Retry(2)]
        public void Given_exists__should_populate_Id()
        {
            var editResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Get(_saved.Id);
            editResult.Id.ShouldBeEqualTo(_saved.Id);
        }

        [Test][Retry(2)]
        public void Given_exists__should_populate_CorrectedName()
        {
            var editResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Get(_saved.Id);
            editResult.Id.ShouldBeEqualTo(_saved.Id);
            editResult.CorrectedName.ShouldBeEqualTo(_saved.CorrectedName);
        }

        [Test][Retry(2)]
        public void Given_exists__should_populate_PacerName()
        {
            var editResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Get(_saved.Id);
            editResult.Id.ShouldBeEqualTo(_saved.Id);
            editResult.PacerName.ShouldBeEqualTo(_saved.PacerName);
        }
    }
}