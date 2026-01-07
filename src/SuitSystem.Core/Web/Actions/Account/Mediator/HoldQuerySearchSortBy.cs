using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class HoldQuerySearchSortBy : RequestHandler<HoldQuerySearchSortBy.Request, IRavenQueryable<HoldReportIndex.HoldReportSearchFields>>
    {
        private static IRavenQueryable<HoldReportIndex.HoldReportSearchFields> Update(AccountsWithHoldsQueryModel searchModel, IRavenQueryable<HoldReportIndex.HoldReportSearchFields> query)
        {
            if (searchModel.SortBy.Count == 0)
            {
                query = query
                    .OrderByDescending(x => x.AccountNumber)
                    .ThenBy(x => x.HoldKey)
                    .ThenBy(x => x.HoldUser);
                return query;
            }

            for (var i = 0; i < searchModel.SortBy.Count; i++)
            {
                var sortBy = HoldSearchSortBy.GetFor(searchModel.SortBy[i]);
                query = i == 0 ? sortBy.OrderBy(searchModel, query, i) : sortBy.ThenBy(searchModel, query, i);
            }

            return query;
        }

        protected override IRavenQueryable<HoldReportIndex.HoldReportSearchFields> Handle(Request request)
        {
            return Update(request.Model, request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IRavenQueryable<HoldReportIndex.HoldReportSearchFields>>
        {
            public Request(AccountsWithHoldsQueryModel model, IRavenQueryable<HoldReportIndex.HoldReportSearchFields> query)
            {
                Model = model;
                Query = query;
            }

            public AccountsWithHoldsQueryModel Model { get; }
            public IRavenQueryable<HoldReportIndex.HoldReportSearchFields> Query { get; }
        }
    }
}