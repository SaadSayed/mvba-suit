using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class EditSale : RequestHandler<EditSale.Request, SaleModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSale(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override SaleModel Handle(Request request)
        {
            var sale = _mediator.GetSale(request.SaleId);
            return _mediator.Send(new ConvertToSaleModel.Request(sale)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel>
        {
            public Request(int saleId)
            {
                SaleId = saleId;
            }

            public int SaleId { get; }
        }
    }
}