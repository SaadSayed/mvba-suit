using System;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0026_Delete_SuitAccountAuditSearchIndex : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0026_Delete_SuitAccountAuditSearchIndex(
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
				session.DeleteIndex("SuitAccountAuditSearchIndex");
				session.SaveChanges("delete suit account audit search index");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}