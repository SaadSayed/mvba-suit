using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0022_ChangeInsolventAccountTaxRecordsToNo : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0022_ChangeInsolventAccountTaxRecordsToNo(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			var jurisdictions = _mediator.GetAllJurisdictions().Where(x => !x.Inactive);
			var numUpdated = 0;
			foreach (var jurisdiction in jurisdictions)
			{
				List<EnterprisePropertyAccount> items;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<EnterprisePropertyAccount, InsolventTaxRecordIndex>() // any index that gets them all
						.Where(x => x.JurisdictionKey == jurisdiction.Key);
					items = session.GetAllFrom(query)
						.ToList();
				}

				using (var session = _ravenDbRepository.OpenSessionForUpdate)
				{
					foreach (var item in items)
					{
						foreach (var taxRecord in item.TaxRecords.Where(x => x.IsInsolvent()))
						{
							taxRecord.CancelIndicator = CancelIndicatorType.No.Key;
						}

						numUpdated++;
						session.Store(item);
					}

					session.SaveChanges("change insolvent account tax records cancel indicator to No");
				}
			}

			Console.WriteLine("Updated "+numUpdated+" accounts.");
			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}