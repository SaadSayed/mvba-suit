using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0066_Change_JurisdictionDefault_phone_fax_to_string : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0066_Change_JurisdictionDefault_phone_fax_to_string(
            IRavenDbRepository ravenDbRepository,
            IRepository repository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/430
            Console.WriteLine(GetType().Name + " starts...");

            var jurisdictions = _mediator.GetAllJurisdictions();

            var numUpdated = 0;
            {
                IList<RavenJurisdictionMassMailDefault> items = new List<RavenJurisdictionMassMailDefault>();
                foreach (var jurisdiction in jurisdictions)
                {
                    var mmd = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
                    if (!(mmd is null))
                    {
                        items.Add(mmd);
                    }
                }

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var item in items)
                    {
#pragma warning disable CS0618 // Type or member is obsolete
                        item.MassMailPhoneInfo = item.MassMailPhone?.ToString();
                        item.MassMailPhone = null;
                        item.MassMailFaxInfo = item.MassMailFax?.ToString();
                        item.MassMailFax = null;
#pragma warning restore CS0618 // Type or member is obsolete

                        session.Store(item);
                        numUpdated++;
                    }

                    session.SaveChanges(GetType().Name);
                }
            }

            Console.WriteLine("Updated " + numUpdated + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}