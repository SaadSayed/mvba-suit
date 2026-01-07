using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionLetterDefaults;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderEvents
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L221AD");
            Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            // add event
            var workOrderEvent = When_asked_to_Get_when_a_mailing_has_been_generated.AddWorkOrderEvent(createWorkOrderResult);
            var workOrderEventId = workOrderEvent.CreateId(createWorkOrderResult.Id);

            var getResult = SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId);
            getResult.ShouldNotBeNull();

            SubcutaneousWorkOrderEventsControllerWrapper.Delete(workOrderEventId); // implicit

            SubcutaneousWorkOrderEventsControllerWrapper.Get(workOrderEventId, "Work order "+ createWorkOrderResult.Id + " does not have the event you are looking for.", expectSuccess:false, expectedStatusCode:422);
        }
    }
}