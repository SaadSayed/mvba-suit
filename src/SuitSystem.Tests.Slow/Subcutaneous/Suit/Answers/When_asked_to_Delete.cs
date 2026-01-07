using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Answers
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        private Defendant _defendant;
        private string _caseIdentifier;

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            (_defendant, _caseIdentifier) = Common.CreateCaseAndDefendant();
            var model = SubcutaneousAnswersControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model, _defendant);

            var saveResult = SubcutaneousAnswersControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var deleteResult = SubcutaneousAnswersControllerWrapper.Delete(model.Id);
            deleteResult.IsSuccess().ShouldBeTrue(() => deleteResult.Text);
        }
    }
}