using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyPacerNameCorrections
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPacerNameCorrectionsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_PacerName__should_return_an_error_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.PacerName = null;

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_CorrectedName__should_return_an_error_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.CorrectedName = null;

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_PacerName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.PacerName = new string('x', BankruptcyPacerNameCorrectionMap.PacerNameMaxLength + 1);

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_CorrectedName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.CorrectedName = new string('x', BankruptcyPacerNameCorrectionMap.CorrectedNameMaxLength + 1);

            SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_CorrectedName__should_populate_the_result()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.CorrectedName = "foo";

            var createResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model);
            createResult.CorrectedName.ShouldBeEqualTo(model.CorrectedName);
        }

        [Test][Retry(2)]
        public void Given_PacerName__should_populate_the_result()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            model.PacerName = "bar";

            var createResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model);
            createResult.PacerName.ShouldBeEqualTo(model.PacerName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new BankruptcyPacerNameCorrectionModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}