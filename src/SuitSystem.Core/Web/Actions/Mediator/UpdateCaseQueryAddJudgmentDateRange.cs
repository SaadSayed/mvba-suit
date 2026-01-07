using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateCaseQueryAddJudgmentDateRange : RequestHandler<UpdateCaseQueryAddJudgmentDateRange.Request, IRavenQueryable<RavenSuitCase>>
    {
        private static IRavenQueryable<RavenSuitCase> Update(AdvancedSuitCaseSearchQueryModel searchModel, IRavenQueryable<RavenSuitCase> query)
        {
            if (searchModel.JudgmentDateFrom.HasValue)
            {
                var dateFrom = searchModel.JudgmentDateFrom.Value.Date.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                query = query.Where(x => x.JudgmentDate >= dateFrom);
            }

            if (searchModel.JudgmentDateTo.HasValue)
            {
                var dateTo = searchModel.JudgmentDateTo.Value.Date.AddDays(1).AddMilliseconds(-1).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                query = query.Where(x => x.JudgmentDate <= dateTo);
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