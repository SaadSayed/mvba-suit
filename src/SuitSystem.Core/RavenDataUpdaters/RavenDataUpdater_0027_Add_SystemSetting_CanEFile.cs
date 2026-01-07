using System;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0027_Add_SystemSetting_CanEFile : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0027_Add_SystemSetting_CanEFile(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun {
			get
			{
				var setting = _ravenDbRepository.Get<SystemSetting>(SystemSettings.Keys.CanEFile);
				return setting is null;
			}
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				var setting = new SystemSetting
				{
					Name = SystemSettings.Keys.CanEFile,
					Value = true.ToString()
				};
				session.Store(setting);
				session.SaveChanges("initialize global can-efile setting");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}