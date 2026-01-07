using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ValidateDocumentGenerationAngular : RequestHandler<ValidateDocumentGenerationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ValidateDocumentGenerationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Validate(Request request)
        {
            var selectionType = DocumentSelectionType.GetFor(request.EntityType).OrDefault();
            var ids = new List<int>();
            foreach (var id in request.SelectedItemIds)
            {
                if (!int.TryParse(id, out var intId))
                {
                    return Alert.GetInvalidIdAlert(id);
                }

                ids.Add(intId);
            }

            if (!int.TryParse(request.EntityId, out var entityId))
            {
                return Alert.GetInvalidIdAlert(request.EntityId);
            }

            return selectionType.ReferrerType.GetAlert2(_mediator, ids, entityId);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Validate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string EntityId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(DocumentSelectionType))]
            public string EntityType { get; set; }
            [TsNotNull, NotNull]
            public IList<string> SelectedItemIds { get; set; } = new List<string>();
        }
    }
}