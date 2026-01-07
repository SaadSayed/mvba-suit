using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0002_MigrateDataloads : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0002_MigrateDataloads(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");
			RavenDbRepository.WaitForNonStaleIndexes();
			List<Dataload> list;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = _ravenDbRepository.Query<Dataload, DataloadSearchIndex>(session);
				list = session.GetAllFrom(query).ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				Console.WriteLine("Number of dataloads to convert ... " + list.Count);

				foreach (var dataload in list.Where(x => !string.IsNullOrEmpty(x.JurisdictionKey)))
				{
#pragma warning disable 618
					if (!(dataload.DisplayName is null))
					{
						dataload.FileName = dataload.DisplayName;
						dataload.DisplayName = null;
					}

					var oldId = dataload.JurisdictionKey.ToLower() + "_" + dataload.FileName.ToLower() + "_" + dataload.FileDate.ToString("yyyyMMdd");
#pragma warning restore 618
					session.Delete<Dataload>(oldId);
				}
				session.SaveChanges("delete old dataloads in "+nameof(RavenDataUpdater_0002_MigrateDataloads));
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var dataload in list.Where(x => !string.IsNullOrEmpty(x.JurisdictionKey)).Where(x => !string.IsNullOrEmpty(x.FileName)))
				{
					session.Store(dataload);
				}
				session.SaveChanges("save new dataloads in "+nameof(RavenDataUpdater_0002_MigrateDataloads));
			}

			Console.WriteLine("Migration ends...");
		}
		public bool CanBeReRun => false;
	}
}