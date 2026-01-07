using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetCurrentAmountDue : RequestHandler<GetCurrentAmountDue.Request, CalculatedAmountsDue>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentAmountDue(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CalculatedAmountsDue Get(IHaveCurrentTotalDue propertyAccount, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, SubstantialListQueryModel queryModel)
        {
            var taxRecords = _mediator.Send(new FilterTaxRecordsForAmountDue.Request(propertyAccount.TaxRecords, subjurisdictionKeys, queryModel.TaxYearFrom, queryModel.TaxYearTo)).Result;

            if (queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude)
            {
                taxRecords = taxRecords.Where(y => y.CurrentFeeDue > 0M);
            }

            if (queryModel.NonDelinquent == Option_IncludeExclude.Exclude)
            {
                taxRecords = taxRecords.Where(y => y.IsCurrentDelinquent);
            }

            var filtered = taxRecords.ToList();
            return new CalculatedAmountsDue
            {
                BaseTax = filtered.Sum(x => x.BaseTax),
                TotalDue = filtered.Sum(x => x.CurrentTotalDue),
                YearsDue = filtered.Select(x => x.TaxYear).ToList()
            };
        }

        protected override CalculatedAmountsDue Handle(Request request)
        {
            return Get(request.PropertyAccount, request.SubjurisdictionKeys, request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedAmountsDue>
        {
            public Request(IHaveCurrentTotalDue propertyAccount, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, SubstantialListQueryModel queryModel)
            {
                PropertyAccount = propertyAccount;
                SubjurisdictionKeys = subjurisdictionKeys;
                QueryModel = queryModel;
            }

            public IHaveCurrentTotalDue PropertyAccount { get; }
            public IReadOnlyCollection<string> SubjurisdictionKeys { get; }
            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}