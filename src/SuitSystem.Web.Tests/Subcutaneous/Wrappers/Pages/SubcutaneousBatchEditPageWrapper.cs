using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousBatchEditPageWrapper
    {
        private readonly BatchModel _batchModel;

        public SubcutaneousBatchEditPageWrapper(BatchModel batchModel)
        {
            _batchModel = batchModel;
        }

        public SubcutaneousBatchListPageWrapper ReturnToBatches()
        {
            return new SubcutaneousBatchListPageWrapper();
        }

        public SubcutaneousEnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
        {
            return new SubcutaneousEnterprisePropertySearchModalWrapper(_batchModel);
        }

        [NotNull]
        public SubcutaneousSuitCaseEditPageWrapper CreateCase(SuitType suitType, string expectedMessage=null, MessageType resultType = MessageType.Success, int expectedStatusCode = 200)
        {
            SubcutaneousSuitCaseMenuWrapper.EnsureLegalAssistantExists();

            var request = new CreateCaseFromSelectedPropertyAccountsAngular.Request
            {
                SuitType = suitType.Key,
                EnterprisePropertyAccountIds = _batchModel.PropertyAccounts.Select(x=>x.EnterprisePropertyAccountId).ToList()
            };
            request.SuitType.ShouldNotBeNull();
            request.EnterprisePropertyAccountIds.Count.ShouldBeGreaterThan(0);

            var createResult = SubcutaneousBatchesControllerWrapper.CreateCaseFromBatch(request, expectedMessage, resultType != MessageType.Failure, expectedStatusCode);
            if (resultType == MessageType.Failure)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return null; // intentional, will throw if used
            }

            return new SubcutaneousSuitCaseEditPageWrapper(createResult);
        }

        public SubcutaneousMenuWrapper Menu() => new SubcutaneousMenuWrapper();
    }
}