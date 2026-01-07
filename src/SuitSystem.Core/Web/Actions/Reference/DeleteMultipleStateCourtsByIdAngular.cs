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
    public sealed class DeleteMultipleStateCourtsByIdAngular : RequestHandler<DeleteMultipleStateCourtsByIdAngular.Request, Alert>
    {
        public const string StateCourtsDeletedMessage = "State Courts were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleStateCourtsByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(List<StateCourt> stateCourts)
        {
            var alert = Alert.Empty();
            foreach (var stateCourt in stateCourts)
            {
                var result = _mediator.Send(new MarkStateCourtInactive.Request(stateCourt)).Result;
                if (!result.IsSuccess())
                {
                    alert = result;
                    break;
                }
            }

            alert = alert.ToAlert(StateCourtsDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var stateCourts = new List<StateCourt>();
            foreach (var id in request.ItemIds)
            {
                var stateCourt = _mediator.GetStateCourt(id); // checked
                stateCourts.Add(stateCourt);
            }
            return DeleteMultiple(stateCourts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(StateCourt)), ValidationFieldLabel("State Court")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}