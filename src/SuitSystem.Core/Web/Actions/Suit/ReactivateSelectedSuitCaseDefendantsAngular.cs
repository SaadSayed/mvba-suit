using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ReactivateSelectedSuitCaseDefendantsAngular : RequestHandler<ReactivateSelectedSuitCaseDefendantsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSelectedSuitCaseDefendantsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(ICollection<string> requestItemIds)
        {
            foreach (var id in requestItemIds)
            {
                var reactivationAlert = _mediator.Send(new ReactivateSuitCaseDefendantAngular.Request { Id = id }).Result;
                if (!reactivationAlert.IsSuccess())
                {
                    return reactivationAlert;
                }
            }

            return Alert.Success(requestItemIds.Count + " " + requestItemIds.ChooseSingularOrPlural("defendant", "defendants") + " reactivated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Reactivate(request.ItemIds);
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