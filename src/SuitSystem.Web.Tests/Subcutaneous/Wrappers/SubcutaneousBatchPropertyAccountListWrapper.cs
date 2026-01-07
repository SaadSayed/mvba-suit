using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBatchPropertyAccountListWrapper : SubcutaneousWrapperBase
	{
		private BatchModel _batchModel;
		private readonly List<string> _selectedBatchPropertyAccounts;

		public SubcutaneousBatchPropertyAccountListWrapper(BatchModel batchModel)
		{
			_batchModel = batchModel;
			_selectedBatchPropertyAccounts = new List<string>();
		}

		private static void CaseSetUp()
		{
			Subcutaneous.Mediator.SaveToSqlServer(NewTestObject.Attorney());
			Subcutaneous.SaveService.Save(NewTestObject.LegalAssistant());
		}

		public SubcutaneousSuitCaseEditPageWrapper CreateCase(string expectedMessage = null, bool expectSuccess = true)
		{
			CaseSetUp();

			var batchPropertyAccountsModel = GetBatchPropertyAccountsData();
            var savedModel = SubcutaneousBatchesControllerWrapper.CreateCaseFromBatch(new CreateCaseFromSelectedPropertyAccountsAngular.Request
            {
                EnterprisePropertyAccountIds = batchPropertyAccountsModel.EnterprisePropertyAccountIds,
                SuitType = batchPropertyAccountsModel.SuitType
            }, expectedMessage, expectSuccess);
            if (!expectSuccess)
            {
                return new SubcutaneousSuitCaseEditPageWrapper(new SuitCaseEditModel(), null);
            }
            _selectedBatchPropertyAccounts.Clear();
            var caseIdentifier = savedModel.Id;
            return new SubcutaneousSuitCaseEditPageWrapper(savedModel, caseIdentifier);
		}

		public List<string> DeleteMultipleBatchPropertyAccounts(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var batchPropertyAccountsData = GetBatchPropertyAccountsData();
			var alert = SubcutaneousBatchesControllerWrapper.DeleteAccounts(new DeleteBatchAccountsAngular.Request
            {
                BatchKey = batchPropertyAccountsData.BatchId,
                EnterprisePropertyAccountIds = batchPropertyAccountsData.EnterprisePropertyAccountIds
            }, expectedMessage, expectSuccess, expectedStatusCode);

			_selectedBatchPropertyAccounts.Clear();
			if (alert.IsError())
            {
                WriteToConsole("result of displaying Batch details: " + alert.Text);
                return _selectedBatchPropertyAccounts;
			}
            WriteToConsole("result of " + nameof(DeleteMultipleBatchPropertyAccounts) + ": " + alert.Text);
			return _selectedBatchPropertyAccounts;
		}

		private BatchPropertyAccountsModel GetBatchPropertyAccountsData()
		{
			var batchPropertyAccountListFormData = new BatchPropertyAccountsModel
				{
					EnterprisePropertyAccountIds = _selectedBatchPropertyAccounts,
					BatchId = _batchModel.Id,
					SuitType = SuitType.Suit.Key
				};
			return batchPropertyAccountListFormData;
		}

		public SubcutaneousBatchPropertyAccountListWrapper GotoBatchEdit()
		{
			_batchModel = SubcutaneousBatchesControllerWrapper.Edit(_batchModel.Id);
			return this;
		}

		public SubcutaneousBatchPropertyAccountListWrapper SelectBatchPropertyAccount(string accountNumber, SubcutaneousBatchWrapper batchWrapper = null)
		{
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForQuery)
			{
				var propertyAccount = TryGetEnterprisePropertyAccount(accountNumber, ravenDbRepository, session);
				if (propertyAccount is null && !(batchWrapper is null))
				{
					batchWrapper.AddBatchEnterprisePropertyAccount(accountNumber);
                    propertyAccount = TryGetEnterprisePropertyAccount(accountNumber, ravenDbRepository, session);
                }
				var batch = ravenDbRepository.Query<RavenBatch>(session).FirstOrDefault(x => x.EnterprisePropertyAccountIds.Any(y => y == propertyAccount.EnterprisePropertyAccountId));
				if (!(batch is null))
                {
                    Debug.Assert(propertyAccount != null, nameof(propertyAccount) + " != null");
                    _selectedBatchPropertyAccounts.Add(propertyAccount.EnterprisePropertyAccountId);
                }
			}
			return this;
		}

		private static EnterprisePropertyAccount TryGetEnterprisePropertyAccount(string accountNumber, IRavenDbRepository ravenDbRepository, DocumentSessionQueryWrapper querySession)
		{
			var enterprisePropertyAccounts = ravenDbRepository.Query<EnterprisePropertyAccount>(querySession).ToList();
			return enterprisePropertyAccounts.FirstOrDefault(x => x.AccountNumber == accountNumber);
		}
    }
}