using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0037_Add_Court_Specific_Payment_Accounts : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0037_Add_Court_Specific_Payment_Accounts(
			IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

		public bool CanBeReRun => false;

		public void Update()
		{
            var eFileTexasSettings = _mediator.TryGetEFileTexasSettings();
            if (eFileTexasSettings is null)
            {
                Console.WriteLine(GetType().Name + " could not find efiletexas settings");
                return;
            }
            var defaultPaymentAccountGuid = eFileTexasSettings.PaymentAccountGuid;
            if (defaultPaymentAccountGuid is null)
            {
                Console.WriteLine(GetType().Name + " efiletexas settings payment account guid is unexpectedly null");
                return;
            }
            Console.WriteLine(GetType().Name + " starts...");
            var uniqueCourtCodes = new HashSet<string>();
            {
                var counties = _mediator.GetAllCounties();
                foreach (var county in counties)
                {
                    var courtCode = county.EFileTexasCourt.Code;
                    if (courtCode is null)
                    {
                        continue;
                    }

                    uniqueCourtCodes.Add(courtCode);
                }
            }
            {
                var stateCourts = _mediator.GetAllStateCourts();
                foreach (var stateCourt in stateCourts)
                {
                    var courtCodes = stateCourt.EFileTexasConfigurations
                        .Where(x => x.ConfigurationType == EFileTexasConfigurationType.Court)
                        .Select(x => x.Code)
                        .Distinct()
                        .ToList();
                    foreach (var courtCode in courtCodes)
                    {
                        if (courtCode is null)
                        {
                            continue;
                        }

                        uniqueCourtCodes.Add(courtCode);
                    }
                }
            }

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var courtCode in uniqueCourtCodes)
                {
                    var paymentAccount = new EFileTexasPaymentAccount { CourtCode = courtCode, Guid = defaultPaymentAccountGuid };
                    session.Store(paymentAccount);
                }

                session.SaveChanges("initialize efiletexas payment accounts");
            }

			Console.WriteLine(GetType().Name + " ends... stored payment accounts for "+uniqueCourtCodes.Count+" courts");
		}
	}
}