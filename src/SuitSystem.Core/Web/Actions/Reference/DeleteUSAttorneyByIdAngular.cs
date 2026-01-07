using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteUSAttorneyByIdAngular : RequestHandler<DeleteUSAttorneyByIdAngular.Request, Alert>
    {
        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteUSAttorneyByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(int id)
        {
            var notification = _saveService.Delete<USAttorney>(id);
            var alert = notification.BuildAlert<USAttorney>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var federalAttorney = _mediator.GetUsAttorney(request.USAttorneyId); // checked

            return Delete(federalAttorney.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string usAttorneyId)
            {
                USAttorneyId = usAttorneyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(USAttorney))]
            public string USAttorneyId { get; }
        }
    }
}