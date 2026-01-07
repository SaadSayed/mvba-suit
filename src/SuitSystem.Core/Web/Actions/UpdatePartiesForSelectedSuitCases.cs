using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdatePartiesForSelectedSuitCases : RequestHandler<UpdatePartiesForSelectedSuitCases.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdatePartiesForSelectedSuitCases(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(IEnumerable<string> ids)
        {
            foreach (var caseId in ids)
            {
                _mediator.Send(new UpdateSuitCasePartiesAngular.Request { Id = caseId }).Wait();
            }

            return Alert.Success("Parties have been updated for the selected cases");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Update(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Cases { get; set; } = new List<string>();
        }
    }
}