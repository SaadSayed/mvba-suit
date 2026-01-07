using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class BuildAdvancedSuitCaseSearchQuery : RequestHandler<BuildAdvancedSuitCaseSearchQuery.Request, IRavenQueryable<RavenSuitCase>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildAdvancedSuitCaseSearchQuery(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IRavenQueryable<RavenSuitCase> Build(AdvancedSuitCaseSearchQueryModel searchQueryModel, IRavenQueryable<RavenSuitCase> query)
        {
            if (searchQueryModel.SuitTypes.Any())
            {
                query = query.Where(x => x.SuitType.In(searchQueryModel.SuitTypes));
            }

            if (searchQueryModel.Counties.Any())
            {
                query = query.Where(x => x.FilingCountyId.In(searchQueryModel.Counties));
            }

            if (searchQueryModel.Jurisdictions.Any())
            {
                query = query.Where(x => x.Jurisdictions.Any(y => y.In(searchQueryModel.Jurisdictions)));
            }

            if (searchQueryModel.Courts.Any())
            {
                query = query.Where(x => x.FilingCourtId.In(searchQueryModel.Courts));
            }

            if (searchQueryModel.LegalAssistant.Any())
            {
                query = query.Where(x => x.LegalAssistantKey.In(searchQueryModel.LegalAssistant));
            }

            if (searchQueryModel.CaseStatus.Any())
            {
                query = query.Where(x => x.CaseStatus.In(searchQueryModel.CaseStatus));
            }

            if (searchQueryModel.CaseStatus.Any(x => x == SuitCaseStatusType.Judgment.Key || x == SuitCaseStatusType.Sale.Key || x == SuitCaseStatusType.Released.Key) && searchQueryModel.JudgmentTypes.Any())
            {
                query = query.Where(x => x.JudgmentType.In(searchQueryModel.JudgmentTypes));
            }

            if (searchQueryModel.ShouldBeDeleted)
            {
                query = query.Where(x => x.ShouldBeDeleted);
            }

            query = _mediator.Send(new UpdateSuitCaseQueryAddFilingDateRange.Request(searchQueryModel, query)).Result;
            query = _mediator.Send(new UpdateCaseQueryAddJudgmentDateRange.Request(searchQueryModel, query)).Result;
            query = _mediator.Send(new UpdateSuitCaseQueryAddCreateDateRange.Request(searchQueryModel, query)).Result;
            query = _mediator.Send(new UpdateSuitCaseQuerySortBy.Request(searchQueryModel, query)).Result;

            return query;
        }

        protected override IRavenQueryable<RavenSuitCase> Handle(Request request)
        {
            return Build(request.Model, request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IRavenQueryable<RavenSuitCase>>
        {
            public Request(AdvancedSuitCaseSearchQueryModel model, IRavenQueryable<RavenSuitCase> query)
            {
                Model = model;
                Query = query;
            }

            public AdvancedSuitCaseSearchQueryModel Model { get; }
            public IRavenQueryable<RavenSuitCase> Query { get; }
        }
    }
}