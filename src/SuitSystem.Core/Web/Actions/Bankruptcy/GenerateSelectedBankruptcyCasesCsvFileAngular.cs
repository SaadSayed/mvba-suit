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
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateSelectedBankruptcyCasesCsvFileAngular : RequestHandler<GenerateSelectedBankruptcyCasesCsvFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSelectedBankruptcyCasesCsvFileAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            if (!request.Cases.Any())
            {
                return Alert.Failure("Please select cases");
            }

            var ids = new List<int>();
            foreach (var id in request.Cases)
            {
                var bankruptcyCase = _mediator.GetBankruptcyCase(id); // checked
                ids.Add(bankruptcyCase.Id);
            }
            IEnumerable<RavenBankruptcyCase> cases;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenBankruptcyCase, BankruptcyCaseSearchIndex>(session)
                    .Where(x => x.BankruptcyCaseId.In(ids))
                    .OfType<RavenBankruptcyCase>();
                cases = session.GetAllFrom(query, uint.MaxValue).ToList();
            }

            return _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Cases { get; set; } = new List<string>();
        }
    }
}