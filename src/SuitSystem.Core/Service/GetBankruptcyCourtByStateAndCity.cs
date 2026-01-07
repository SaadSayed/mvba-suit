using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCourtByStateAndCity : RequestHandler<GetBankruptcyCourtByStateAndCity.Request, BankruptcyCourt>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCourtByStateAndCity(
            IRepository repository)
        {
            _repository = repository;
        }

        private BankruptcyCourt Get(State state, string city)
        {
            // we do this because Linq2NHibernate doesn't know what to do with 'x.State.StateCode == state.StateCode'
            var court = _repository
                .GetAll(new GetBankruptcyCourtByCity(city.EmptyToNull()))
                .FirstOrDefault(x => x.State == state);
            return court;
        }

        protected override BankruptcyCourt Handle(Request request)
        {
            return Get(request.State, request.City);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCourt>
        {
            public Request(State state, string city)
            {
                State = state;
                City = city;
            }

            public State State { get; }
            public string City { get; }
        }
    }
}