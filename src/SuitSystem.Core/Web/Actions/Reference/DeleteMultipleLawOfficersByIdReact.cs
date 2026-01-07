using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleLawOfficersByIdReact : RequestHandler<DeleteMultipleLawOfficersByIdReact.Request, Alert>
    {
        private const string LawOfficersDeletedMessage = "Law officers were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleLawOfficersByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(List<int> lawOfficerIds)
        {
            var alert = Alert.Empty();
            foreach (var intId in lawOfficerIds)
            {
                var result = _mediator.Send(new MarkLawOfficerInactive.Request(intId)).Result;
                if (!result.IsSuccess())
                {
                    alert = result;
                    break;
                }
            }

            alert = alert.ToAlert(LawOfficersDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var lawOfficer = _mediator.GetLawOfficer(id); // checked
                ids.Add(lawOfficer.Id);
            }
            return DeleteMultiple(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(LawOfficer)), ValidationFieldLabel("Law Officer")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}