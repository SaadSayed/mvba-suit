using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.MassMail
{
    public static class Common
    {
        public static void FillRequiredFields(GenerateMassMail.Request request)
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L019C2");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            Web.Tests.Controllers.BatchControllerTests.EnterprisePropertyAccountData.Populate();

            var input = new CreateJurisdictionLetterDefault.Request
            {
                JurisdictionDefaultId = jurisdiction.Key
            };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            request.WorkOrderNumber = createWorkOrderResult.Id;

            var dataloads = SubcutaneousListsControllerWrapper.GetDataloadsForJurisdiction(jurisdiction.Key);
            request.Dataload = dataloads.First().Identifier;
            request.RunType = MassMailRunType.Run.Key;
        }
    }
}