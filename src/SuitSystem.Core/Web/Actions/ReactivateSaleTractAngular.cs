using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ReactivateSaleTractAngular : RequestHandler<ReactivateSaleTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSaleTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(SaleTract saleTract)
        {
            var alert = _mediator.Send(new ValidateBeforeReactivatingTracts.Request(saleTract)).Result;
            if (!alert.IsSuccess())
            {
                return alert;
            }

            saleTract.Status = TractSaleStatus.SalePending;
            alert = _mediator.SaveToSqlServer(saleTract);
            return alert.ToAlert("Sale Tract was successfully reactivated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var saleTract = _mediator.GetSaleTract(request.Id); // checked

            return Reactivate(saleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(SaleTract))]
            public string Id { get; set; } = "";
        }
    }
}