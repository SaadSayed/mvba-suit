using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousEnterprisePropertySearchModalWrapper
    {
        private readonly BatchModel _batchModel;

        public SubcutaneousEnterprisePropertySearchModalWrapper(BatchModel batchModel)
        {
            _batchModel = batchModel;
        }

        public SubcutaneousBatchEditPageWrapper AddPropertyAccountToBatch(string jurisdictionName, string expectedMessage, string name = null, string accountNumber = null, int count = 1)
        {
            var jurisdiction = Subcutaneous.Repository.GetAll<Jurisdiction>().FirstOrDefault(x => x.ContractSortName == jurisdictionName);
            if (jurisdiction is null)
            {
                Assert.Fail("You need to ensure that jurisdiction "+jurisdictionName+" exists");
            }
            var model = new SearchAccountsAngular.Request
            {
                JurisdictionKey = jurisdiction.Key,
                SearchName = name,
                SearchAccountNumber = accountNumber,
                PageSize = 1000
            };
            var searchResult = SubcutaneousAccountsControllerWrapper.SearchAccountsWithTextToCreateCase(model);
            searchResult.Alert.IsSuccess().ShouldBeTrue(() => searchResult.Alert.Text);
            var accountList = searchResult.List.Take(count).Select(x=>x.EnterprisePropertyAccountId).ToList();
            var addToBatchRequest = new AddToBatchAngular.Request
            {
                BatchKey = _batchModel.Id,
                EnterprisePropertyAccountIds = accountList
            };
            var addResult = SubcutaneousBatchesControllerWrapper.AddToBatch(addToBatchRequest);
            addResult.Alert.IsSuccess().ShouldBeTrue(() => searchResult.Alert.Text);
            addResult.Alert.Text.StartsWith(expectedMessage??$"{AddToBatchAngular.AccountsWereAddedToYourBatchMessage}: {_batchModel.Name}").ShouldBeTrue(addResult.Alert.Text);

            var updatedBatch = SubcutaneousBatchesControllerWrapper.Edit(_batchModel.Id);
            return new SubcutaneousBatchEditPageWrapper(updatedBatch);
        }
    }
}