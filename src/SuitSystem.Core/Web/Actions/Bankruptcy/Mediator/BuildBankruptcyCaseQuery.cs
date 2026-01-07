using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class BuildBankruptcyCaseQuery : RequestHandler<BuildBankruptcyCaseQuery.Request, IRavenQueryable<RavenBankruptcyCase>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildBankruptcyCaseQuery(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IRavenQueryable<RavenBankruptcyCase> Build(BankruptcyCaseSearchQueryModel searchModel, IRavenQueryable<RavenBankruptcyCase> query)
        {
            if (searchModel.ChapterTypes.Any())
            {
                query = query.Where(x => x.ChapterType.In(searchModel.ChapterTypes));
            }

            if (searchModel.BankruptcyStatusTypes.Any())
            {
                query = query.Where(x => x.Status.In(searchModel.BankruptcyStatusTypes));
            }

            if (searchModel.AssetTypes.Any())
            {
                query = query.Where(x => x.AssetType.In(searchModel.AssetTypes));
            }

            if (searchModel.Courts.Any())
            {
                query = query.Where(x => x.CourtId.In(searchModel.Courts));
            }

            if (searchModel.Activities.Any())
            {
                query = query.Where(x => x.ClaimsAndObjections.Any(y => y.In(searchModel.Activities)));
            }

            if (searchModel.HasPropertyAccounts)
            {
                query = query.Where(x => x.HasPropertyAccounts);
            }

            if (searchModel.Claimants.Any())
            {
                if (searchModel.ClaimantType == ClaimantType.Claimant.Key)
                {
                    query = query.Where(x => x.ClaimantKeys.Any(y => y.In(searchModel.Claimants)));
                }
                else if (searchModel.ClaimantType == ClaimantType.PotentialClaimant.Key)
                {
                    query = query.Where(x => x.PotentialClaimantKeys.Any(y => y.In(searchModel.Claimants)));
                }
                else
                {
                    query = query.Where(x => x.ClaimantKeys.Any(y => y.In(searchModel.Claimants)) || x.PotentialClaimantKeys.Any(y => y.In(searchModel.Claimants)));
                }
            }

            query = _mediator.Send(new UpdateBankruptcyQueryAddFilingDateRange.Request(searchModel, query)).Result;
            query = _mediator.Send(new UpdateBankruptcyQueryAddStatusDateRange.Request(searchModel, query)).Result;
            query = query.OrderByDescending(x => x.DateFiled);

            return query;
        }

        protected override IRavenQueryable<RavenBankruptcyCase> Handle(Request request)
        {
            return Build(request.Model, request.Query);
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