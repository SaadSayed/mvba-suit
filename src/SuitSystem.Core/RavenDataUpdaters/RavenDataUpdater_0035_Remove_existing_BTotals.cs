using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.BTotalsReport;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0035_Remove_existing_BTotals : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0035_Remove_existing_BTotals(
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

			var count = 0;

			var jurisdictions = _mediator.GetAllJurisdictions();
			List<BTotalsReport> bTotalsReports = new List<BTotalsReport>();
			foreach (var jurisdiction in jurisdictions)
			{
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session
						.Query<BTotalsReport, BTotalsReportSearchIndex>()
						.Where(x=>x.JurisdictionKey == jurisdiction.Key);
					bTotalsReports.AddRange(session
						.GetAllFrom(query)
						.ToList());
				}
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var bTotalsReport in bTotalsReports)
				{
					// ReSharper disable once AssignNullToNotNullAttribute
					count++;

					session.Delete(bTotalsReport);
				}
				session.SaveChanges("remove existing b-totals");
			}

			if (count > 0)
			{
				Console.WriteLine("Removed " + count + " existing b-totals.");
			}
			else
			{
				Console.WriteLine("No existing b-totals.");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}