using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeactivateSelectedSuitCaseDefendantsAngular : RequestHandler<DeactivateSelectedSuitCaseDefendantsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateSelectedSuitCaseDefendantsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Dismiss(IList<Defendant> defendants)
        {
            return _mediator.Send(new DismissMultipleSuitCaseDefendants.Request(defendants)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var defendants = new List<Defendant>();
            foreach (var id in request.ItemIds)
            {
                var defendant = _mediator.GetDefendant(id); // checked
                defendants.Add(defendant);
            }

            return Dismiss(defendants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Defendant)), ValidationFieldLabel("Defendant")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}