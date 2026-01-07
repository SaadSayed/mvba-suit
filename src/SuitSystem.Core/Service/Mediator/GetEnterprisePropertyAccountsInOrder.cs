using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetEnterprisePropertyAccountsInOrder : RequestHandler<GetEnterprisePropertyAccountsInOrder.Request, IEnumerable<EnterprisePropertyAccount>>
    {
        private static readonly ILog developerErrorLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEnterprisePropertyAccountsInOrder(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<EnterprisePropertyAccount> SearchEnterprisePropertyAccounts(IEnumerable<string> missingEnterprisePropertyAccountIds)
        {
            var searchable = missingEnterprisePropertyAccountIds
                .Select(x => new EnterprisePropertyAccountId(x))
                .Where(x => null != x.JurisdictionKey)
                .ToList();

            var grouped = searchable.GroupBy(x => x.JurisdictionKey).ToList();
            foreach (var jurisdictionGroup in grouped)
            {
                var jurisdictionKey = jurisdictionGroup.Key;
                Dictionary<string, List<EnterprisePropertyAccount>> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session
                        .Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey);
                    accounts = session
                        .GetAllFrom(query)
                        .GroupBy(x=>x.AccountNumber)
                        .ToDictionary(x => x.First().AccountNumber, x=> x.ToList());
                }

                foreach (var group in jurisdictionGroup)
                {
                    if (!accounts.TryGetValue(group.AccountNumber, out var lst))
                    {
                        continue;
                    }

                    if (lst.Count == 1)
                    {
                        yield return lst[0];
                        continue;
                    }

                    foreach (var item in lst)
                    {
                        yield return item;
                    }
                }
            }
        }

        private IEnumerable<EnterprisePropertyAccount> LoadEnterprisePropertyAccounts(IEnumerable<string> distinctEnterprisePropertyAccountIds)
        {
            foreach (var group in distinctEnterprisePropertyAccountIds.InSetsOf(512)) // bugz: 49959
            {
                Dictionary<string, EnterprisePropertyAccount> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    accounts = session.Load<EnterprisePropertyAccount>(group.Select(x => x));
                }

                foreach (var account in accounts.Where(x => !(x.Value is null)))
                {
                    yield return account.Value;
                }
            }
        }

        protected override IEnumerable<EnterprisePropertyAccount> Handle(Request request)
        {
            var distinctEnterprisePropertyAccountIds = request.EnterprisePropertyAccountIds.Distinct().ToList(); // keeps order
            var indexLookup = distinctEnterprisePropertyAccountIds
                .Select((x, i) => new
                {
                    Index = i,
                    Item = x
                })
                .ToDictionary(x => x.Item, x => x.Index);

            // try to load them by ControlNumber
            var propertyAccounts = LoadEnterprisePropertyAccounts(distinctEnterprisePropertyAccountIds)
                .Select(x=>new {ControlNumber = x.EnterprisePropertyAccountId, Item = x})
                .ToList();
            if (propertyAccounts.Count != distinctEnterprisePropertyAccountIds.Count && request.SearchIfLoadFails)
            {
                var found = propertyAccounts.Select(x => x.ControlNumber).ToHashSet();
                var missing = distinctEnterprisePropertyAccountIds.ToHashSet();
                missing.ExceptWith(found);

                // try to find the rest by searching on JurisdictionKey and AccountNumber
                var accountsFoundBySearch = SearchEnterprisePropertyAccounts(missing)
                    .Select(account => new { ControlNumber = new EnterprisePropertyAccountId(account.JurisdictionKey, account.AccountNumber).ToString(), Item = account })
                    .ToList();

                if (accountsFoundBySearch.Any())
                {
                    // do we ever find anything in this alternate search? It is really slow. 
                    // if this triggers then investigate how we might use Load to get the accounts in O(1) instead of O(N)
                    propertyAccounts.AddRange(accountsFoundBySearch);
                    developerErrorLogger.Error(nameof(GetEnterprisePropertyAccountsInOrder) + " triggered watch for successful use of account search to investigate using: " + JsonReaderWriter.SerializeForComparison(missing.ToList().CombineAsEnglishSentence()));
                }
            }

            return propertyAccounts
                .Where(x => indexLookup.ContainsKey(x.ControlNumber)) // bugz: 50290
                .OrderBy(x => indexLookup[x.ControlNumber])
                .Select(x => x.Item);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EnterprisePropertyAccount>>
        {
            public Request(IList<string> enterprisePropertyAccountIds, bool searchIfLoadFails=true)
            {
                EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
                SearchIfLoadFails = searchIfLoadFails;
            }

            public IList<string> EnterprisePropertyAccountIds { get; }
            public bool SearchIfLoadFails { get; }
        }
    }
}