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
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateSelectedBankruptcyCasesCsvFileReact : RequestHandler<GenerateSelectedBankruptcyCasesCsvFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSelectedBankruptcyCasesCsvFileReact(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private RouteInfo Generate(Request request)
        {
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

            var alert = _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
            if (!alert.IsSuccess())
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }

            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.SessionKey, "Selected Bankruptcy Case Search Export")).Result;
        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyCase)), ValidationFieldLabel("Bankruptcy Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Cases { get; set; } = new List<string>();
        }
    }
}