using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupLegalDocumentAngular : RequestHandler<SetupLegalDocumentAngular.Request, LegalDocumentAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupLegalDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override LegalDocumentAngularModel Handle(Request request)
        {
            var trusteeModel = _mediator.Send(new ConvertToLegalDocumentAngularModel.Request()).Result;
            return trusteeModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocumentAngularModel>
        {
        }
    }
}