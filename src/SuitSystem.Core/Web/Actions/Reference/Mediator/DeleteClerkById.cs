using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteClerkById : RequestHandler<DeleteClerkById.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteClerkById(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private Alert Delete(Clerk clerk)
        {
            _repository.Delete(clerk);
            var notification = Notification.Empty;
            var alert = notification.BuildAlert<Clerk>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var clerk = _mediator.GetClerk(request.Id); // checked

            return Delete(clerk);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveId
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Clerk))]
            public string Id { get; set; }
        }
    }
}