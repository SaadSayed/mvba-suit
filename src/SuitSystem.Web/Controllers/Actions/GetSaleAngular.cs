using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class GetSaleAngular : RequestHandler<GetSaleAngular.Request, SaleModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleModel2 Edit(int saleId)
        {
            var result = _mediator.Send(new Core.Web.Actions.Mediator.EditSale.Request(saleId)).Result;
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

            return Edit(sale.Id);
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