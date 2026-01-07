using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber : RequestHandler<GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber.Request, IOrderedEnumerable<StateCourt>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber(
            IRepository repository)
        {
            _repository = repository;
        }

        private IOrderedEnumerable<StateCourt> Get([CanBeNull] County county, [CanBeNull] StateCourt caseCourt, bool showZeroDistrictCourt)
        {
            var stateCourts = county is null ? new List<StateCourt>() : _repository.GetAll(new GetStateCourtsByCountyQuery(county)).ToList();
            if (!(caseCourt is null) && !stateCourts.Contains(caseCourt))
            {
                stateCourts.Add(caseCourt);
            }

            return stateCourts
                .Where(x => showZeroDistrictCourt || x.ShouldShowOnNonCourtListOrEditPage())
                .WhereActiveOrInUse(caseCourt)
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer());
        }

        protected override IOrderedEnumerable<StateCourt> Handle(Request request)
        {
            return Get(request.County, request.StateCourt, request.ShowZeroDistrictCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<StateCourt>>
        {
            public Request([CanBeNull] County county, [CanBeNull] StateCourt stateCourt, bool showZeroDistrictCourt = false)
            {
                County = county;
                StateCourt = stateCourt;
                ShowZeroDistrictCourt = showZeroDistrictCourt;
            }

            [CanBeNull]
            public County County { get; }
            [CanBeNull]
            public StateCourt StateCourt { get; }
            public bool ShowZeroDistrictCourt { get; }
        }
    }
}