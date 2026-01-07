using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateSelectedSuitCaseLinePerAccountCsvFile : RequestHandler<GenerateSelectedSuitCaseLinePerAccountCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSelectedSuitCaseLinePerAccountCsvFile(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Generate(IReadOnlyCollection<int> ids, bool requestIncludeAccountNumbers)
        {
            List<RavenSuitCase> cases;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCase, SuitCaseSearchIndex>(session)
                    .Where(x => x.CaseId.In(ids))
                    .OfType<RavenSuitCase>();
                cases = session.GetAllFrom(query, uint.MaxValue).ToList();
            }
            _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Wait();
            return _mediator.Send(new GenerateAdvancedCaseSearchLinePerAccountCsvFile.Request(cases, requestIncludeAccountNumbers)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var id in request.Cases)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                ids.Add(@case.Id);
            }

            return Generate(ids, request.IncludeAccountNumbers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Cases { get; set; } = new List<string>();
            public bool IncludeAccountNumbers { get; set; }
        }
    }
}