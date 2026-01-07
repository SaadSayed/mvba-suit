using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetCombinedTaxInformationReact : RequestHandler<GetCombinedTaxInformationReact.Request, IList<TractTaxReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCombinedTaxInformationReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [Pure]
        private IList<TractTaxReactModel> Get(BankruptcyCase @case)
        {
            var activeTracts = @case.BankruptcyTracts.OrderBy(x => x.DisplayOrderNumber).ToList();
            var caseTaxInformation = activeTracts.Select(x => _mediator.Send(new ConvertToTractTaxReactModel.Request(x)).Result).ToList();
            var enterprisePropertyAccountIds = activeTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString())
                .Distinct()
                .ToArray();

            _mediator.Send(new AddUpdatedTaxInformationReact.Request(caseTaxInformation, enterprisePropertyAccountIds)).Wait();
            return caseTaxInformation;
        }

        [Pure]
        private IList<TractTaxReactModel> Get(Case @case)
        {
            var activeTracts = @case.ActiveTracts.OrderBy(x => x.DisplayOrderNumber).ToList();
            var caseTaxInformation = activeTracts.Select(x => _mediator.Send(new ConvertToTractTaxReactModel.Request(x)).Result).ToList();
            var enterprisePropertyAccountIds = activeTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Select(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString())
                .Distinct()
                .ToArray();

            _mediator.Send(new AddUpdatedTaxInformationReact.Request(caseTaxInformation, enterprisePropertyAccountIds)).Wait();
            return caseTaxInformation;
        }

        protected override IList<TractTaxReactModel> Handle(Request request)
        {
            return !(request.BankruptcyCase is null)
                ? Get(request.BankruptcyCase)
                : Get(request.SuitCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<TractTaxReactModel>>
        {
            public Request(BankruptcyCase bankruptcyCase)
            {
                BankruptcyCase = bankruptcyCase;
            }

            public Request(Case suitCase)
            {
                SuitCase = suitCase;
            }

            public Case SuitCase { get; }

            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}