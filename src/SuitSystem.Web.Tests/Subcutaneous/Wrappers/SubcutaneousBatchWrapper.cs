using System;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBatchWrapper
	{
		private RavenBatch _batch;
		private BatchModel _batchModel;

		public SubcutaneousBatchWrapper AddBatchEnterprisePropertyAccount(string accountNumber)
		{
			var court = NewTestObject.StateCourt();
			Subcutaneous.Mediator.SaveToSqlServer(court);

			var county = TestObjects.AnyCounty;
			county.Courts.Add(court);
            Subcutaneous.Mediator.SaveToSqlServer(county);

			var jurisdiction = NewTestObject.Jurisdiction();
			jurisdiction.County = county;
			Subcutaneous.Mediator.SaveToSqlServer(jurisdiction);

			jurisdiction.FilingCounties.Add(county);

			var subjurisdiction = NewTestObject.Subjurisdiction();
			Subcutaneous.SaveService.Save(subjurisdiction);

			jurisdiction.Subjurisdictions.Add(subjurisdiction);
			Subcutaneous.Mediator.SaveToSqlServer(jurisdiction);

			var batchEnterprisePropertyAccount = NewTestObject.BatchEnterprisePropertyAccount();
			var enterprisePropertyAccount = new EnterprisePropertyAccount
			{
				AccountNumber = accountNumber,
				JurisdictionKey = jurisdiction.Key,
				TaxRollOwner = new Owner
				{
					Name = "Bob",
					Address = new Address
					{
						Street = "700 jeffrey way",
						City = "Round Rock",
						State = "TX",
						ZipCode = "78665"
					}
				}
			};
			
			var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
			ravenDbSaveService.Save(enterprisePropertyAccount);

			batchEnterprisePropertyAccount.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
			_batch.PropertyAccounts.Add(batchEnterprisePropertyAccount);
			ravenDbSaveService.Save(_batch);
			_batchModel = SubcutaneousBatchesControllerWrapper.Edit(_batch.Id);

			return this;
		}

		public RavenBatch Batch => _batch;

		public SubcutaneousBatchWrapper AddNewBatch(string name)
		{
			var anyUser =TestObjects.AnyUser;
#pragma warning disable 618
			anyUser.IsAdmin = true;
#pragma warning restore 618
			Subcutaneous.Repository.SaveOrUpdate(anyUser);
			_batch = NewTestObject.Batch(name, anyUser);
			Subcutaneous.Mediator.Send(new SaveBatchInRavenDb.Request(_batch)).Wait();

			_batchModel = SubcutaneousBatchesControllerWrapper.Edit(_batch.Id);
			return this;
		}

		public SubcutaneousBatchWrapper GetModel(Action<BatchModel> action)
		{
			action(_batchModel);
			return this;
		}

		public SubcutaneousBatchPropertyAccountListWrapper GotoBatchDetails()
		{
			return new SubcutaneousBatchPropertyAccountListWrapper(_batchModel).GotoBatchEdit();
		}

		public SubcutaneousBatchListWrapper GotoBatchList()
		{
			return new SubcutaneousBatchListWrapper().GotoBatchList();
		}
	}
}