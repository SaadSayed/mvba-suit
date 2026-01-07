using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_ConvertUncertainAttorneyToParticipant_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            const string id = "6";

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.ConvertUncertainAttorneyToParticipant(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyAttorneysReactControllerWrapper.ConvertUncertainAttorneyToParticipant(id));
        }
    }
}