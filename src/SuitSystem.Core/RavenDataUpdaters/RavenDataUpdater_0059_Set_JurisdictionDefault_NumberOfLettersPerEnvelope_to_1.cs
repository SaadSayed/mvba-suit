using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0059_Set_JurisdictionDefault_NumberOfLettersPerEnvelope_to_1 : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0059_Set_JurisdictionDefault_NumberOfLettersPerEnvelope_to_1(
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

			var jurisdictionDefaults = _mediator.GetAllJurisdictions()
                .Where(x => !x.Inactive)
                .Select(x=> _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(x.Key))
                .Where(x=> null != x)
                .ToList();
			var numUpdated = 0;
            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var jurisdictionDefault in jurisdictionDefaults)
                {
                    if (jurisdictionDefault.NumberOfLettersPerEnvelope == 1)
                    {
                        continue;
                    }

                    jurisdictionDefault.NumberOfLettersPerEnvelope = 1;

                    numUpdated++;
                    session.Store(jurisdictionDefault);
				}
                session.SaveChanges("set number of letters per envelope to 1");
			}

            Console.WriteLine("Updated "+numUpdated+" jurisdiction defaults.");
			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}