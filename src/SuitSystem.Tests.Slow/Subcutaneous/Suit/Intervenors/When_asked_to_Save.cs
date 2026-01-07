using System;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Intervenors
{
    [TestFixture]
    public class When_asked_to_Save : SubcutaneousIntegrationTestBase
    {
        private string _caseIdentifier;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            (_, _caseIdentifier) = Common.CreateCaseAndIntervenor();
        }


        [Test][Retry(2)]
        public void Given_all_required_fields_except_Name__should_NOT_return_an_error_alert()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);

            model.Name = null;

            SubcutaneousIntervenorsControllerWrapper.Save(model, expectSuccess: true);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousIntervenorsControllerWrapper.New(_caseIdentifier);
            Common.SetRequiredFields(model);

            SubcutaneousIntervenorsControllerWrapper.Save(model); // implicit
        }
    }
}