using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Plaintiffs
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        private string _caseIdentifier;

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            (_, _caseIdentifier) = Common.CreateCaseAndPlaintiff();
            var model = SubcutaneousPlaintiffsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousPlaintiffsControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var deleteResult = SubcutaneousPlaintiffsControllerWrapper.Delete(model.Id);
            deleteResult.IsSuccess().ShouldBeTrue(() => deleteResult.Text);
        }
    }
}