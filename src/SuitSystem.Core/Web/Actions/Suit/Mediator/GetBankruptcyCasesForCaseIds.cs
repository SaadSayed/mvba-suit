using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCasesForCaseIds : RequestHandler<GetBankruptcyCasesForCaseIds.Request, BankruptcyCase[]>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCasesForCaseIds(
            IRepository repository)
        {
            _repository = repository;
        }

        private BankruptcyCase[] Get(IList<int> caseIds)
        {
            if (caseIds is null)
            {
                return Array.Empty<BankruptcyCase>();
            }

            if (!caseIds.Any())
            {
                return Array.Empty<BankruptcyCase>();
            }

            return caseIds.InSetsOf(1024).SelectMany(x => _repository.GetAll(new GetMultipleDomainEntitiesById<BankruptcyCase>(x.ToArray()))).ToArray();
        }

        protected override BankruptcyCase[] Handle(Request request)
        {
            return Get(request.CaseIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCase[]>
        {
            public Request(IList<int> caseIds)
            {
                CaseIds = caseIds;
            }

            public IList<int> CaseIds { get; }
        }
    }
}