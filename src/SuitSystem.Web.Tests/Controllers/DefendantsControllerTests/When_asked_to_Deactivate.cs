using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.DefendantsControllerTests
{
    [TestFixture]
    public class When_asked_to_Deactivate : SubcutaneousIntegrationTestBase
    {
        private Alert _alert;
        private Case _case;
        private Defendant _defendantToBeDeactivated;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _case = Common.CreateCase();
        }

        [Test][Retry(2)]
        public void Given_a_valid_Defendant__should_deactivate_the_defendant_and_return_a_success_message()
        {
            Given_a_valid_defendant();
            When_Deactivate_is_called();
            Should_return_a_success_message();
        }

        private void Given_a_valid_defendant()
        {
            _defendantToBeDeactivated = Common.CreateDefendant(_case);
        }

        private void When_Deactivate_is_called()
        {
            _alert = SubcutaneousDefendantsControllerWrapper.Deactivate(_defendantToBeDeactivated.Id);
        }

        private void Should_return_a_success_message()
        {
            _alert.Text.ShouldBeEqualTo("Defendant was successfully deactivated");
        }
    }
}