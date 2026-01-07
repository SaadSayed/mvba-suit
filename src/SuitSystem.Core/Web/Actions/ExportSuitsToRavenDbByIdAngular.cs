using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ExportSuitsToRavenDbByIdAngular : RequestHandler<ExportSuitsToRavenDbByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportSuitsToRavenDbByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static Alert Export(IEnumerable<int> ids)
        {
            var result = CaseIndexer.ExportSuits(ids, "suits");
            return result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var id in request.CaseIds)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                ids.Add(@case.Id);
            }

            return Export(ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> CaseIds { get; set; } = new List<string>();
        }
    }
}