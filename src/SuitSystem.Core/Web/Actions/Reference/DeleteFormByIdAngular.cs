using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteFormByIdAngular : RequestHandler<DeleteFormByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteFormByIdAngular(
            IRavenDbSaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Request request)
        {
            var alert = _mediator.Send(new DeleteFormsBankFileAngular.Request{Id = request.Id}).Result;
            if (alert.IsError())
            {
                return alert;
            }

            _saveService.Delete<RavenForm>(request.Id);
            return Alert.Success("Form was successfully deleted");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}