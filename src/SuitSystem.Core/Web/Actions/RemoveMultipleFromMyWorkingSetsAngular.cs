using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveMultipleFromMyWorkingSetsAngular : RequestHandler<RemoveMultipleFromMyWorkingSetsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveMultipleFromMyWorkingSetsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(List<int> ids)
        {
            var errorWorkingSets = new HashSet<int>();
            foreach (var workingSetId in ids)
            {
                var alert = _mediator.Send(new RemoveFromMyWorkingSetsAngular.Request { Id = workingSetId.ToString() }).Result;
                if (alert.IsSuccess())
                {
                    continue;
                }

                errorWorkingSets.Add(workingSetId);
            }

            return errorWorkingSets.Any()
                ? Alert.Failure("One or more working sets could not be removed.")
                : Alert.Success("Working sets were successfully removed.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var workingSetId in request.ItemIds)
            {
                var workingSet = _mediator.GetWorkingSet(workingSetId); // checked
                ids.Add(workingSet.Id);
            }

            return Remove(ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(WorkingSet)), ValidationFieldLabel("Working Set")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}