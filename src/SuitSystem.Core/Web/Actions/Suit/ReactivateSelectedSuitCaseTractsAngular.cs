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
    public sealed class ReactivateSelectedSuitCaseTractsAngular : RequestHandler<ReactivateSelectedSuitCaseTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSelectedSuitCaseTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(ICollection<string> requestItemIds)
        {
            foreach (var tractId in requestItemIds)
            {
                var reactivateAlert = _mediator.Send(new ReactivateSuitCaseTractAngular.Request { Id = tractId }).Result;
                if (!reactivateAlert.IsSuccess())
                {
                    return reactivateAlert;
                }
            }

            return Alert.Success(requestItemIds.Count + " " + requestItemIds.ChooseSingularOrPlural("tract", "tracts") + " reactivated.");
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
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Tract)), ValidationFieldLabel("Tract")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}