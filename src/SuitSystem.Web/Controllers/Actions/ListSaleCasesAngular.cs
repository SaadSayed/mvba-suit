using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class ListSaleCasesAngular : RequestHandler<ListSaleCasesAngular.Request, SaleModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSaleCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleModel2 Get(Sale sale)
        {
            var result = _mediator.Send(new GetSaleCasesSaleModel.Request(sale)).Result;
            var model = GetSaleTractsAngular.Convert(result);
            return model;
        }

        protected override SaleModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleModel2
                {
                    Alert = alert
                };
            }

            var sale = _mediator.GetSale(request.SaleId); // checked

            return Get(sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel2>
        {
            public Request([NotNull] string saleId)
            {
                SaleId = saleId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string SaleId { get; }
        }
    }
}