using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetLawOfficerByCountyOfficerTypeAndPrecinctNumber : RequestHandler<GetLawOfficerByCountyOfficerTypeAndPrecinctNumber.Request, LawOfficer>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLawOfficerByCountyOfficerTypeAndPrecinctNumber(
            IRepository repository)
        {
            _repository = repository;
        }

        private LawOfficer Get(County county, LawOfficerType lawOfficerType, int? precinctNumber)
        {
            var officer = _repository.GetAll(new GetLawOfficersByTypeAndPrecinctNumberQuery(lawOfficerType, precinctNumber))
                .SingleOrDefault(x => x.County == county);
            return officer;
        }

        protected override LawOfficer Handle(Request request)
        {
            return Get(request.County, request.LawOfficerType, request.PrecinctNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LawOfficer>
        {
            public Request(County county, LawOfficerType lawOfficerType, int? precinctNumber)
            {
                County = county;
                LawOfficerType = lawOfficerType;
                PrecinctNumber = precinctNumber;
            }

            public County County { get; }
            public LawOfficerType LawOfficerType { get; }
            public int? PrecinctNumber { get; }
        }
    }
}