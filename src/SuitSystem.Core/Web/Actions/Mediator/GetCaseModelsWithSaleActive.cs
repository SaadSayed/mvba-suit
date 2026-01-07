using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseModelsWithSaleActive : RequestHandler<GetCaseModelsWithSaleActive.Request, IEnumerable<SuitCaseModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseModelsWithSaleActive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<SuitCaseModel> Exec(Sale sale)
        {
            var caseModels = _mediator.Send(new ConvertToSuitCaseModels.Request(sale, false, TractSaleOperation.TractsInSale)).Result
                .Concat(_mediator.Send(new ConvertToSuitCaseModels.Request(sale, true, TractSaleOperation.WithdrawnTractsInSale)).Result)
                .GroupBy(x => x.Id)
                .Select(x => x.OrderByDescending(y => y.Tracts.Count).First())
                .ToList();
            return caseModels.KeepWhere(x => x.IsChecked && x.Status != TractSaleStatus.Withdrawn.Key);
        }

        protected override IEnumerable<SuitCaseModel> Handle(Request request)
        {
            return Exec(request.Sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SuitCaseModel>>
        {
            public Request(Sale sale)
            {
                Sale = sale;
            }

            public Sale Sale { get; }
        }
    }
}