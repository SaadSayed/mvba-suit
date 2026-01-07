using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0033_UpdateBatchId : IRavenDataUpdater
	{
		private readonly IControlNumberService _controlNumberService;
		private readonly IRavenDbRepository _ravenDbRepository;

		[DebuggerStepThrough]
		public RavenDataUpdater_0033_UpdateBatchId(
			IRavenDbRepository ravenDbRepository,
			IControlNumberService controlNumberService)
		{
			_ravenDbRepository = ravenDbRepository;
			_controlNumberService = controlNumberService;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			UpdateRavenDbBatchIds();

			Console.WriteLine(GetType().Name + " ends...");
		}

		private void UpdateRavenDbBatchIds()
		{
			List<RavenBatch> batches;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				RavenDbRepository.WaitForNonStaleIndexes();
				var query = _ravenDbRepository.Query<RavenBatch, BatchSearchIndex>(session);
				batches = session.GetAllFrom(query).ToList();
			}

			List<BatchSearchIndex.BatchSearchFields> batchesForDeletion;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				RavenDbRepository.WaitForNonStaleIndexes();
				var query = _ravenDbRepository.Query<BatchSearchIndex.BatchSearchFields, BatchSearchIndex>(session);
				batchesForDeletion = session.GetAllFrom(query).ToList();
			}

			batches.ForEach(x =>
			{
				if (string.IsNullOrEmpty(x.ControlNumber))
				{
					x.ControlNumber = _controlNumberService.GetUniqueControlNumber<RavenBatch, BatchSearchIndex>();
				}
			});

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var batch in batchesForDeletion)
				{
					session.Delete<RavenBatch>(batch.Id);
				}
				session.SaveChanges("delete old batches in " + nameof(RavenDataUpdater_0033_UpdateBatchId));
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var batch in batches)
				{
					session.Store(batch);
				}
				session.SaveChanges("save newly renamed batches in " + nameof(RavenDataUpdater_0033_UpdateBatchId));
			}
		}
	}
}