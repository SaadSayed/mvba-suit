using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleClerksById : RequestHandler<DeleteMultipleClerksById.Request, Alert>
    {
        private const string ClerksDeletedMessage = "Clerks were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleClerksById(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IEnumerable<string> clerkIds)
        {
            foreach (var id in clerkIds)
            {
                var result = _mediator.Send(new DeleteClerkById.Request(id)).Result;
                if (!result.IsError())
                {
                    return result;
                }
            }
            return Alert.Success(ClerksDeletedMessage);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return DeleteMultiple(request.ItemIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Clerk)), ValidationFieldLabel("Clerk")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}