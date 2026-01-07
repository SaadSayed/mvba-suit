using System;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0025_Delete_MobileHomeLienSearchIndex : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0025_Delete_MobileHomeLienSearchIndex(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				session.DeleteIndex("MobileHomeLienSearchIndex");
				session.SaveChanges("delete mobile home lien search index");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}