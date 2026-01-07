using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyPacerNameCorrections
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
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
        public void Given_all_required_fields_except_PacerName__should_return_an_error_alert()
        {
            _saved.PacerName = null;

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_CorrectedName__should_return_an_error_alert()
        {
            _saved.CorrectedName = null;

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            _saved.PacerName += "x";
            _saved.CorrectedName += "x";

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved); // implicit
        }

        [Test][Retry(2)]
        public void Given_CorrectedName__should_populate_the_result()
        {
            _saved.CorrectedName = "foo";

            var updateResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved);
            updateResult.CorrectedName.ShouldBeEqualTo(_saved.CorrectedName);
        }

        [Test][Retry(2)]
        public void Given_PacerName__should_populate_the_result()
        {
            _saved.PacerName = "bar";

            var updateResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved);
            updateResult.PacerName.ShouldBeEqualTo(_saved.PacerName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var updateResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Update(_saved);
            updateResult.PacerName.ShouldBeEqualTo(_saved.PacerName);
            updateResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}