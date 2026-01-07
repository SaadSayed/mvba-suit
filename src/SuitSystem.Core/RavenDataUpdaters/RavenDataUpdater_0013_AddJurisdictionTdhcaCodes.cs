using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0013_AddJurisdictionTdhcaCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0013_AddJurisdictionTdhcaCodes(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var item in GetMappingCodes())
				{
					session.Store(item);
				}
				
				session.SaveChanges("initialize jurisdiction TDHCA codes");
			}

			Console.WriteLine("ends...");
		}


		private static IEnumerable<TdhcaCodeToJurisdictionsMapping> GetMappingCodes()
		{
			var list = new[]
			{
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L001", Codes = new[]{"CTC-000-28"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L011", Codes = new[]{"CTC-307-00"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L014", Codes = new[]{"014-000-00","014-101-03","014-102-03","014-103-03","014-104-03","014-105-03","014-107-03","014-108-03","014-109-03","014-111-03","014-201-06","014-201-15","014-201-21","014-201-52","014-202-15","014-202-21","014-901-02","014-902-02","014-903-02","014-905-02","014-906-02","014-907-02","014-908-02","014-909-02","014-910-02","161-910-02","246-902-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L019C2", Codes = new[]{"019-000-00","019-101-03","019-102-03","019-103-03","019-104-03","019-105-03","019-106-03","019-107-03","019-108-03","019-109-03","019-110-03","019-201-15","019-201-40","019-202-40","019-203-43","019-901-02","019-902-02","019-903-02","019-905-02","019-906-02","019-907-02","019-908-02","019-909-02","019-910-02","019-911-02","019-912-02","019-913-02","019-914-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L021", Codes = new[]{"021-000-00","021-101-03","021-102-03","021-103-03","021-201-40","021-202-40","021-203-40","021-204-40","021-901-02","021-902-02","093-904-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L027AD", Codes = new[]{"CTC-000-24"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L046", Codes = new[]{"046-000-00","046-101-03","046-104-03","046-201-40","046-202-40","046-203-40","046-204-40","046-205-40","046-206-40","046-207-40","046-901-02","046-902-02","094-201-09"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L094", Codes = new[]{"094-201-09","CTC-147-00"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L100", Codes = new[]{"100-000-00","100-101-03","100-103-03","100-104-03","100-201-04","100-201-40","100-202-40","100-203-40","100-204-40","100-205-40","100-206-40","100-903-02","100-904-02","100-905-02","100-907-02","100-908-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L102", Codes = new[]{"102-000-00","102-201-40","102-202-40","102-203-40","102-205-40"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L102AD", Codes = new[]{"092-106-03","102-101-03","102-102-03","102-103-03","102-901-02","102-902-02","102-903-02","102-904-02","102-905-02","102-906-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L105", Codes = new[]{"094-201-09","CTC-000-01"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L107", Codes = new[]{"107-201-15","107-902-02","CTC-000-04"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L145S4", Codes = new[]{"145-901-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L153AD", Codes = new[]{"153-000-00","153-101-03","153-102-03","153-103-03","153-104-03","153-201-11","153-903-02","153-904-02","153-905-02","153-907-02","191-201-06"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L165AD", Codes = new[]{"165-000-00","165-101-03","165-201-05","165-201-11","165-201-15","165-901-02","165-902-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L176", Codes = new[]{"CTC-275-00"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L176S1", Codes = new[]{"121-902-02","CTC-000-91"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L215", Codes = new[]{"CTC-164-00"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L233AD", Codes = new[]{"223-000-00","223-101-03","223-102-03","223-201-11","223-201-23","223-901-02","223-902-02"}.ToList()},
				new JurisdictionTdhcaMappingCodes { JurisdictionKey = "L241", Codes = new[]{"CTC-273-00"}.ToList()},
			};

			var tdhcaList = list
				.SelectMany(x => x.Codes.Select(y => new { x.JurisdictionKey, TdhcaCode = y }))
				.GroupBy(x => x.TdhcaCode)
				.Select(x => new TdhcaCodeToJurisdictionsMapping { Code = x.Key, JurisdictionKeys = x.Select(y => y.JurisdictionKey).ToList() })
				.ToList();
			return tdhcaList;
		}

		public bool CanBeReRun => false;

		// ReSharper disable once MemberCanBePrivate.Global
		public class JurisdictionTdhcaMappingCodes
		{
            public List<string> Codes { get; set; } = new List<string>();

            public string JurisdictionKey { get; set; }
		}

	}
}