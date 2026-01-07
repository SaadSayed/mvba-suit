using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyQueryAddStatusDateRange : RequestHandler<UpdateBankruptcyQueryAddStatusDateRange.Request, IRavenQueryable<RavenBankruptcyCase>>
    {
        private static IRavenQueryable<RavenBankruptcyCase> Update(BankruptcyCaseSearchQueryModel searchModel, IRavenQueryable<RavenBankruptcyCase> query)
        {
            if (searchModel.StatusDateFrom.HasValue)
            {
                var dateFrom = searchModel.StatusDateFrom.Value.Date;
                query = query.Where(x => x.StatusDate >= dateFrom);
            }

            if (searchModel.StatusDateTo.HasValue)
            {
                var dateTo = searchModel.StatusDateTo.Value.Date.AddDays(1).AddMilliseconds(-1);
                query = query.Where(x => x.StatusDate <= dateTo);
            }

            return query;
        }

        protected override IRavenQueryable<RavenBankruptcyCase> Handle(Request request)
        {
            return Update(request.Model, request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IRavenQueryable<RavenBankruptcyCase>>
        {
            public Request(BankruptcyCaseSearchQueryModel model, IRavenQueryable<RavenBankruptcyCase> query)
            {
                Model = model;
                Query = query;
            }

            public BankruptcyCaseSearchQueryModel Model { get; }
            public IRavenQueryable<RavenBankruptcyCase> Query { get; }
        }
    }
}