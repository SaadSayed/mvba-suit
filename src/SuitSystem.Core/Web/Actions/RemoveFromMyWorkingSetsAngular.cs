using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveFromMyWorkingSetsAngular : RequestHandler<RemoveFromMyWorkingSetsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveFromMyWorkingSetsAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Remove(WorkingSet workingSet)
        {
            var linksToThisCaseSet = _mediator.GetWorkingSetsByReferenceId(workingSet.ReferenceId).ToList();
            if (linksToThisCaseSet.Count == 1)
            {
                // not shared with other users, remove the list too
                var alert = _mediator.Send(new RemoveFromMyWorkingSetsContainer.Request(workingSet.WorkingSetType, workingSet.Id)).Result;
                if (alert.IsSuccess())
                {
                    // ReSharper disable once CollectionNeverQueried.Local
                    var workingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
                    workingSets.Remove(workingSet);
                    return Alert.Success("Working set was successfully removed from your list.");
                }

                return alert;
            }

            // only remove it for this user, but keep this list as it is shared with other users
            {
                // ReSharper disable once CollectionNeverQueried.Local
                var workingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
                workingSets.Remove(workingSet);
                _repository.Delete(workingSet);
                return Alert.Success("Working set was successfully removed from your list.");
            }

        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var workingSet = _mediator.GetWorkingSet(request.Id); // checked

            return Remove(workingSet);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string Id { get; set; } = "";
        }
    }
}