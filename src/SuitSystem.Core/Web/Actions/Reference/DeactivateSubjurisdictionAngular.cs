using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeactivateSubjurisdictionAngular : RequestHandler<DeactivateSubjurisdictionAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateSubjurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(Subjurisdiction subjurisdiction)
        {
            subjurisdiction.Active = false;
            var notification = _mediator.SaveToSqlServer(subjurisdiction);

            _mediator.Send(new ReorderSubjurisdictionDisplayOrderNumbers.Request(subjurisdiction.Jurisdiction.Key));

            var alert = notification.ToAlert("Subjurisdiction has been deactivated");
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(request.Id);
            if (subjurisdiction is null)
            {
                return subjurisdictionAlert;
            }
            return Deactivate(subjurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}