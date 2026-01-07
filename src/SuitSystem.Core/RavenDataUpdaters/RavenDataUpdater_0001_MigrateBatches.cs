using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0001_MigrateBatches : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRavenDbSaveService _ravenDbSaveService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0001_MigrateBatches(
			IRavenDbRepository ravenDbRepository, 
			IRavenDbSaveService ravenDbSaveService,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_ravenDbSaveService = ravenDbSaveService;
			_mediator = mediator;
		}

		public void Update()
		{
			var batchIds = new List<string>();
			Dictionary<string, RavenBatch> convertedBatches;
			Console.WriteLine(GetType().Name+" starts...");
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				RavenDbRepository.WaitForNonStaleIndexes();
				var query = _ravenDbRepository.Query<RavenBatch, BatchSearchIndex>(session);
				var list = new List<RavenBatch>();
				foreach (var batch in session.GetAllFrom(query))
				{
					list.Add(batch);
					batchIds.Add(batch.BatchId);
				}
				
				Console.WriteLine("Number of batches to convert ... "+list.Count);

				convertedBatches = list.ToDictionary(x => x.BatchId, x => x);
				var listWithoutNullWorkOrders = list.Where(x => !string.IsNullOrEmpty(x.WorkOrderNumber)).Where(x => x.WorkOrderNumber.Trim() != "").ToList();
				var groupedBatches = listWithoutNullWorkOrders
                    .GroupBy(x => new {
					    x.CreatedById,
					    x.WorkOrderNumber
				    })
                    .Where(x => x.Count() > 1);
				foreach (var group in groupedBatches)
				{
					var duplicateBatches = group.ToList();
					for (var index = 0; index < duplicateBatches.Count; index++)
					{
						duplicateBatches[index].WorkOrderNumber = duplicateBatches[index].WorkOrderNumber + (index + 1);
					}
				}

                var userCache = _mediator.CreateUserCache();

                foreach (var batch in listWithoutNullWorkOrders)
				{
					if (batch.WorkOrderNumber.Length > 30)
					{
						batch.Name = batch.WorkOrderNumber.Substring(0, 30);
						batch.Description = batch.WorkOrderNumber;
					}
					else
					{
						batch.Name = batch.WorkOrderNumber;
					}

					var createdBy = userCache.Get(batch.CreatedById).ToNonNull();
					batch.CreatedByLoginName = createdBy.LoginName;
					var ownedBy = userCache.Get(batch.OwnerId);
					batch.OwnerLoginName = ownedBy.LoginName;
				}

				foreach (var batch in listWithoutNullWorkOrders)
				{
					_ravenDbSaveService.Save(batch);
				}
			}

			foreach (var batchId in batchIds)
			{
				if (convertedBatches.ContainsKey(batchId))
				{
					_ravenDbSaveService.Delete<RavenBatch>("Batch/" + batchId);
				}
			}
			Console.WriteLine("Migration ends...");
		}

		public bool CanBeReRun => false;
	}
}