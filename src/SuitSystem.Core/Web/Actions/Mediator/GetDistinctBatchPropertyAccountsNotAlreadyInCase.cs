using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDistinctBatchPropertyAccountsNotAlreadyInCase : RequestHandler<GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request, IList<EnterprisePropertyAccount>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDistinctBatchPropertyAccountsNotAlreadyInCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<EnterprisePropertyAccount> Get(User user, BankruptcyCase bankruptcyCase)
        {
            var bankruptcyPropertyAccountNumbersInCase = new List<Tuple<string, string>>();
            var allTracts = bankruptcyCase.BankruptcyTracts;
            foreach (var tract in allTracts)
            {
                var enumerable = tract.BankruptcyPropertyAccounts
                    .Select(x => new Tuple<string, string>(x.Jurisdiction.Key, x.AccountNumber));
                bankruptcyPropertyAccountNumbersInCase.AddRange(enumerable);
            }

            var accountLookup = bankruptcyPropertyAccountNumbersInCase.ToHashSet();
            
            var enterprisePropertyAccounts = GetUserBatchPropertyAccountsNotInCollection(user, accountLookup);
            
            return enterprisePropertyAccounts;
        }

        private IList<EnterprisePropertyAccount> Get(User user, Case @case)
        {
            var tractPropertyAccountNumbersInCase = new List<Tuple<string, string>>();
            var allTracts = @case.Tracts;
            foreach (var tract in allTracts)
            {
                var enumerable = TractPropertyAccountFilter.Active.GetFrom(tract)
                    .Select(x => new Tuple<string, string>(x.Jurisdiction.Key, x.AccountNumber));
                tractPropertyAccountNumbersInCase.AddRange(enumerable);
            }

            var accountLookup = tractPropertyAccountNumbersInCase.ToHashSet();

            var enterprisePropertyAccounts = GetUserBatchPropertyAccountsNotInCollection(user, accountLookup);
            
            if (!(@case.FilingCounty is null))
            {
                enterprisePropertyAccounts = enterprisePropertyAccounts.Where(x => @case.FilingCounty?.CollectableJurisdictions.Any(y => y.Key == x.JurisdictionKey) ?? false).ToList();
            }

            return enterprisePropertyAccounts;
        }

        private IList<EnterprisePropertyAccount> GetUserBatchPropertyAccountsNotInCollection(User user, ICollection<Tuple<string, string>> accountLookup)
        {
            var enterprisePropertyAccounts = _mediator.Send(new GetBatchPropertyAccountsForUser.Request(user)).Result
                .GroupBy(x => x.EnterprisePropertyAccountId)
                .Select(x => x.First())
                .Where(x => !accountLookup.Contains(new Tuple<string, string>(x.JurisdictionKey, x.AccountNumber)))
                .ToList();
            return enterprisePropertyAccounts;
        }

        protected override IList<EnterprisePropertyAccount> Handle(Request request)
        {
            if (!(request.BankruptcyCase is null))
            {
                return Get(request.User, request.BankruptcyCase);
            }

            return Get(request.User, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<EnterprisePropertyAccount>>
        {
            public Request(User user, BankruptcyCase bankruptcyCase)
            {
                User = user;
                BankruptcyCase = bankruptcyCase;
            }

            public Request(User user, Case @case)
            {
                User = user;
                Case = @case;
            }

            public User User { get; }
            public BankruptcyCase BankruptcyCase { get; }
            public Case Case { get; }
        }
    }
}