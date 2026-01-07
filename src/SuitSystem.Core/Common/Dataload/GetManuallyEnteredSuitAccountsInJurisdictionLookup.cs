using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetManuallyEnteredSuitAccountsInJurisdictionLookup : RequestHandler<GetManuallyEnteredSuitAccountsInJurisdictionLookup.Request, IReadOnlyDictionary<string, List<AccountDataloadBaseTax>>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetManuallyEnteredSuitAccountsInJurisdictionLookup(
            IRepository repository)
        {
            _repository = repository;
        }

        private IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> Get(Jurisdiction jurisdiction)
        {
            var manuallyEnteredSuitAccountsInJurisdiction = _repository
                .ExecuteRawSqlQuery(new SuitAccountsInJurisdictionGroupedByPropertyAccountIdAndAccountNumberRawSqlQuery(jurisdiction))
                .Select(MapFields)
                .GroupBy(x => x.AccountNumber)
                .Select(x => x.ToList())
                .ToDictionary(x => x.First().AccountNumber, x => x);
            return manuallyEnteredSuitAccountsInJurisdiction;
        }

        private static AccountDataloadBaseTax MapFields(Record record)
        {
            return new AccountDataloadBaseTax
            {
                AccountNumber = TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.GetStrippedAccountNumber(record[nameof(TractPropertyAccount.AccountNumber)]),
                DatabaseId = int.Parse(record[nameof(TractPropertyAccount.Id)])
            };
        }

        protected override IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> Handle(Request request)
        {
            return Get(request.Jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IReadOnlyDictionary<string, List<AccountDataloadBaseTax>>>
        {
            public Request(Jurisdiction jurisdiction)
            {
                Jurisdiction = jurisdiction;
            }

            public Jurisdiction Jurisdiction { get; }
        }
    }

    public class AccountDataloadBaseTax
    {
        public int DatabaseId { get; set; }
        public string AccountNumber { get; set; }
    }
}