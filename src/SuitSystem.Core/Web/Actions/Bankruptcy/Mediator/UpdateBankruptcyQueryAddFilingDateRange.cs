using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyQueryAddFilingDateRange : RequestHandler<UpdateBankruptcyQueryAddFilingDateRange.Request, IRavenQueryable<RavenBankruptcyCase>>
    {
        private static IRavenQueryable<RavenBankruptcyCase> Update(BankruptcyCaseSearchQueryModel searchModel, IRavenQueryable<RavenBankruptcyCase> query)
        {
            if (searchModel.FilingDateFrom.HasValue)
            {
                var dateFrom = searchModel.FilingDateFrom.Value.Date;
                query = query.Where(x => x.DateFiled >= dateFrom);
            }

            if (searchModel.FilingDateTo.HasValue)
            {
                var dateTo = searchModel.FilingDateTo.Value.Date.AddDays(1).AddMilliseconds(-1);
                query = query.Where(x => x.DateFiled <= dateTo);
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