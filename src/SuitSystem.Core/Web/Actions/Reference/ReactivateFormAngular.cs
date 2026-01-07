using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ReactivateFormAngular : RequestHandler<ReactivateFormAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateFormAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(RavenForm form)
        {
            form.Inactive = false;
            return _mediator.SaveToRavenDb(form).ToAlert("Form was successfully reactivated");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var form = _mediator.TryGetForm(request.Id);
            if (form is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenForm>(request.Id);
            }
            return Reactivate(form);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}