using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0008_UpdateDataloadKeys : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRavenDbSaveService _ravenDbSaveService;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0008_UpdateDataloadKeys(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator,
			IRavenDbSaveService ravenDbSaveService)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
			_ravenDbSaveService = ravenDbSaveService;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var dataLoadKeys = new Dictionary<string, string>();
				var query = _ravenDbRepository.Query<Dataload, DataloadSearchIndex>(session);
				foreach (var dataload in session.GetAllFrom(query))
				{
					var existingId = dataload.Id;
					if (!char.IsLetter(existingId[existingId.Length - 1]))
					{
						continue;
					}

					var dataLoadDateTime = dataload.DateLoaded ?? dataload.FileDate;
					var dataloadKey = _mediator.GetDataloadKey(dataload.JurisdictionKey, dataLoadDateTime);
					while(dataLoadKeys.ContainsKey(dataloadKey))
					{
						dataLoadDateTime = dataLoadDateTime.AddSeconds(1);
						dataloadKey = _mediator.GetDataloadKey(dataload.JurisdictionKey, dataLoadDateTime);
					}
					dataLoadKeys.Add(dataloadKey, dataloadKey);
					dataload.Key = dataloadKey;
					_ravenDbSaveService.Save(dataload);
					_ravenDbSaveService.Delete<Dataload>(existingId);
				}
			}

			Console.WriteLine("ends...");
		}
		public bool CanBeReRun => false;
	}
}