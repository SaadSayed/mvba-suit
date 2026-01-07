using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0010_UpdateJurisdictionDataloadKey : IRavenDataUpdater
	{
		private readonly IRepository _repository;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0010_UpdateJurisdictionDataloadKey(
			IRepository repository,
			IRavenDbRepository ravenDbRepository)
		{
			_repository = repository;
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");
			List<Dataload> dataloads;

			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<Dataload, DataloadSearchIndex>();
				dataloads = session.GetAllFrom(query).ToList();
			}

			var updateCount = 0;

			var jurisdictions = _repository.GetAll<Jurisdiction>();
			foreach (var jurisdiction in jurisdictions)
			{
				var dataload = dataloads
					.Where(x => string.Equals(x.JurisdictionKey.Trim(), jurisdiction.Key.Trim(), StringComparison.CurrentCultureIgnoreCase))
					.OrderByDescending(x => x.FileDate)
					.ThenByDescending(x => x.DateLoaded)
					.FirstOrDefault();
				if (!(dataload is null))
				{
					if (dataload.IsOneOff)
					{
						if (jurisdiction.OneOffDataLoadKey != dataload.Key)
						{
							jurisdiction.OneOffDataLoadKey = dataload.Key;
							updateCount++;

							_repository.Save(jurisdiction);
						}
					}
					else
					{
						if (!jurisdiction.HasDataloadKey || jurisdiction.DataLoadKey != dataload.Key)
						{
							jurisdiction.DataLoadKey = dataload.Key;
							updateCount++;

							_repository.Save(jurisdiction);
						}
					}
				}
			}

			Console.WriteLine("Updated "+updateCount+" jurisdiction dataloads.");
			Console.WriteLine("ends...");
		}
		public bool CanBeReRun => false;
	}
}