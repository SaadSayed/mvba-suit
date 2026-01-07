using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_MarkUncertainAttorneyAsValid_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.MarkUncertainAttorneyAsValid(null));
        }

        [Test][Retry(2)]
        public void Given_invalid_Attorney_id__should_return_an_error_alert()
        {
            const string id = "6";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.MarkUncertainAttorneyAsValid(id, expectSuccess:false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Given_valid_Attorney_id__should_make_the_change()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model); 

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyAttorney = mediator.GetBankruptcyAttorney(createResult.Id);
            bankruptcyAttorney.ParticipantTypeIsUncertain = true;

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.MarkUncertainAttorneyAsValid(createResult.Id);
            bankruptcyAttorney = mediator.GetBankruptcyAttorney(createResult.Id);
            bankruptcyAttorney.ParticipantTypeIsUncertain.ShouldBeFalse();
        }
    }
}