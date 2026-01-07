using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteLawOfficerByIdAngular : RequestHandler<DeleteLawOfficerByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteLawOfficerByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(int intId)
        {
            var notification = _mediator.Send(new MarkLawOfficerInactive.Request(intId)).Result;
            var alert = notification.BuildAlert<LawOfficer>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var lawOfficer = _mediator.GetLawOfficer(request.LawOfficerId); // checked

            return Delete(lawOfficer.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string lawOfficerId)
            {
                LawOfficerId = lawOfficerId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LawOfficer))]
            public string LawOfficerId { get; }
        }
    }
}