using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateCaseQueryAddCitationDateRange : RequestHandler<UpdateCaseQueryAddCitationDateRange.Request, IRavenQueryable<RavenSuitCase>>
    {
        private static IRavenQueryable<RavenSuitCase> Update(AdvancedSuitCaseSearchQueryModel searchModel, IRavenQueryable<RavenSuitCase> query)
        {
            if (searchModel.CitationDateFrom.HasValue && searchModel.CitationDateTo.HasValue)
            {
                return query.Where(x => x.CitationDates.Any(y => y >= searchModel.CitationDateFrom && y <= searchModel.CitationDateTo));
            }

            if (searchModel.CitationDateFrom.HasValue)
            {
                return query.Where(x => x.CitationDates.Any(y => y >= searchModel.CitationDateFrom));
            }

            return searchModel.CitationDateTo.HasValue ? query.Where(x => x.CitationDates.Any(y => y <= searchModel.CitationDateTo)) : query;
        }

        protected override IRavenQueryable<RavenSuitCase> Handle(Request request)
        {
            return Update(request.Model, request.Query);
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