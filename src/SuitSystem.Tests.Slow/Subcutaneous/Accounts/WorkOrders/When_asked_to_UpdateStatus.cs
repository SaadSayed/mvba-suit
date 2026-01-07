using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    [TestFixture]
    public class When_asked_to_UpdateStatus : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_UpdateCompleteDate_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A2", jurisdiction));
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A3", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterTemplate = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterTemplate.Id);

            var updateStatusRequest = new UpdateWorkOrderStatus.Request
            {
                Id = createWorkOrderResult.Id,
                UpdateCompleteDate = Common.GetRandomDate()
            };
            SubcutaneousWorkOrdersControllerWrapper.UpdateStatus(updateStatusRequest); // implicit
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest); // do nothing, just want the response
            updateResult.UpdateCompleteDate.ShouldBeEqualTo(updateStatusRequest.UpdateCompleteDate.TryGetDate().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_JobCompleteDate_is_changed__should_return_the_expected_value_from_Update()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterTemplate = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterTemplate.Id);
            var updateStatusRequest = new UpdateWorkOrderStatus.Request
            {
                Id = createWorkOrderResult.Id,
                JobCompleteDate = Common.GetRandomDate()
            };
            SubcutaneousWorkOrdersControllerWrapper.UpdateStatus(updateStatusRequest); // implicit
            var updateWorkOrderRequest = createWorkOrderResult.MapToRequest<UpdateWorkOrder.Request>();

            var updateResult = SubcutaneousWorkOrdersControllerWrapper.Update(updateWorkOrderRequest); // do nothing, just want the response
            updateResult.JobCompleteDate.ShouldBeEqualTo(updateStatusRequest.JobCompleteDate.TryGetDate().ToIso8601String());
        }
    }
}