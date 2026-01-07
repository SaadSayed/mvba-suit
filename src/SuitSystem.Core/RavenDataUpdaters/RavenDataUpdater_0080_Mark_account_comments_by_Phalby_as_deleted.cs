using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0080_Mark_account_comments_by_Phalby_as_deleted : IRavenDataUpdater
    {
        private const string _userLogin = "pporter";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0080_Mark_account_comments_by_Phalby_as_deleted(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/900
            Console.WriteLine(GetType().Name + " starts...");

            var jurisdictions = _mediator.GetAllJurisdictions()
                .Where(x => !x.Inactive)
                .ToList();
            var numUpdated = 0;
            var currentDateTime = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            foreach (var jurisdiction in jurisdictions)
            {
                // applies to accounts that have a return date
                List<EnterprisePropertyAccount> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdiction.Key);
                    accounts = session.GetAllFrom(query)
                        .Where(x=>x.History.Any(y=>y.User == _userLogin && 
                                                                     y.TypeCode.Equals("Comment", StringComparison.CurrentCultureIgnoreCase) &&
                                                                     y.DeletedDate is null))
                        .ToList();
                }
                
                if (accounts.Count == 0)
                {
                    continue;
                }

                foreach (var accountGroup in accounts.InSetsOf(1000))
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout:false);
                        foreach (var account in accountGroup)
                        {
                            var byUser = account.History.Where(x => x.User == _userLogin).ToList();
                            if (byUser.Count == 0)
                            {
                                continue;
                            }

                            var comments = byUser.Where(x => x.TypeCode.Equals("Comment", StringComparison.CurrentCultureIgnoreCase)).ToList();
                            if (comments.Count == 0)
                            {
                                continue;
                            }

                            var notDeleted = comments.Where(x => x.DeletedDate is null).ToList();
                            if (notDeleted.Count == 0)
                            {
                                continue;
                            }

                            foreach (var comment in notDeleted)
                            {
                                comment.DeletedDate = currentDateTime;
                                comment.DeletingUser = "aeridy";
                            }

                            numUpdated++;
                            session.Store(account);
                        }

                        session.SaveChanges("mark "+ jurisdiction.Key+" comments by "+_userLogin+" as deleted");
                    }
                }
            }

            Console.WriteLine("Updated "+numUpdated+" accounts.");
            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}