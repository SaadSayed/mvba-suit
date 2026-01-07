using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class BatchPropertyAccountIdsIndex : AbstractIndexCreationTask<RavenBatch, ThisBatchRow>
	{
		public BatchPropertyAccountIdsIndex()
		{
			Map = batches =>
				from batch in batches
				from propertyAccounts in batch.PropertyAccounts	
				select new ThisBatchRow
				{
					BatchId = batch.Id,
					OwnerLoginName = batch.OwnerLoginName,
					Description = batch.Description,
					EnterprisePropertyAccountId = propertyAccounts.EnterprisePropertyAccountId
				};

			StoreAllFields(FieldStorage.Yes);
			Index( x => x.EnterprisePropertyAccountId, FieldIndexing.Search);
		}
	}


	[UsedImplicitly]
	public class ThisBatchRow
	{
		public string BatchId { get; set; }
		public string OwnerLoginName { get; set; }
		public string Description { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
	}
}
