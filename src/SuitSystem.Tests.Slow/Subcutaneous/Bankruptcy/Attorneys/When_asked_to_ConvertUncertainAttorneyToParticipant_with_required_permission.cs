using System.Linq;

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
    public class When_asked_to_ConvertUncertainAttorneyToParticipant_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.ConvertUncertainAttorneyToParticipant(null));
        }

        [Test][Retry(2)]
        public void Given_invalid_Participant_id__should_return_an_error_alert()
        {
            const string id = "6";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.ConvertUncertainAttorneyToParticipant(id, expectSuccess:false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Given_valid_Participant_id__should_make_the_change()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyAttorney = mediator.GetBankruptcyAttorney(createResult.Id);
            bankruptcyAttorney.ParticipantTypeIsUncertain = true;

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.ConvertUncertainAttorneyToParticipant(createResult.Id);
            var bankruptcyCase = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcyCase.Attorneys.Count.ShouldBeEqualTo(0);
            bankruptcyCase.Participants.Count.ShouldBeEqualTo(1);
            var participant = bankruptcyCase.Participants.First();
            participant.Name.ShouldBeEqualTo(bankruptcyAttorney.Name);
        }
    }
}