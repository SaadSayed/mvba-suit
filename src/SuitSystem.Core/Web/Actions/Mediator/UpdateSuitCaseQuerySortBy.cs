using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseQuerySortBy : RequestHandler<UpdateSuitCaseQuerySortBy.Request, IRavenQueryable<RavenSuitCase>>
    {
        private static IRavenQueryable<RavenSuitCase> Update(AdvancedSuitCaseSearchQueryModel searchModel, IRavenQueryable<RavenSuitCase> query)
        {
            if (searchModel.SortBy.Count == 0)
            {
                query = query
                    .OrderByDescending(x => x.DateFiledWithFallBackDateCreated_DateOnly)
                    .ThenByDescending(x => x.CauseNumberWithFallBackControlNumber);
                return query;
            }

            for (var i = 0; i < searchModel.SortBy.Count; i++)
            {
                var sortBy = SuitCaseSearchSortBy.GetFor(searchModel.SortBy[i]);
                query = i == 0 ? sortBy.OrderBy(searchModel, query, i) : sortBy.ThenBy(searchModel, query, i);
            }

            return query;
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