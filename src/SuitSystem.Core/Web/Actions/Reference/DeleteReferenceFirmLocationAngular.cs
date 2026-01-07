using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteReferenceFirmLocationAngular : RequestHandler<DeleteReferenceFirmLocationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public DeleteReferenceFirmLocationAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(Request request)
        {
            var referenceFirmLocation = _mediator.TryGetReferenceFirmLocation(request.ControlNumber);

            if (referenceFirmLocation is null)
            {
                return Alert.Failure($"Could not find the firm location with {request.ControlNumber} in the system. Refresh the page to see if the firm location still exists in the system");
            }

            try
            {
                _ravenDbSaveService.Delete<RavenReferenceFirmLocation>(referenceFirmLocation.ControlNumber);
                return Alert.Success($"Successfully deleted firm location with location {referenceFirmLocation.LocationName}");
            }
            catch (Exception exception)
            {
                return Alert.Failure($"Failed to delete firm location {exception.Message}", 500);
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string ControlNumber { get; set; } = "";
        }
    }
}