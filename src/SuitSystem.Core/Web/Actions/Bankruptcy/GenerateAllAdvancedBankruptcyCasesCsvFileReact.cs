using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateAllAdvancedBankruptcyCasesCsvFileReact : RequestHandler<GenerateAllAdvancedBankruptcyCasesCsvFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAllAdvancedBankruptcyCasesCsvFileReact(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private RouteInfo Generate(Request searchModel)
        {
            searchModel.PageNumber -= 1; // convert 1-based to 0-based
            var (searchQueryModel, searchQueryModelAlert) = _mediator.Send(new TryGetBankruptcyCaseSearchQueryModelOrAlertReact.Request(searchModel)).Result;
            if (searchQueryModel is null)
            {
                return new RouteInfo
                {
                    Alert = searchQueryModelAlert
                };
            }

            IEnumerable<RavenBankruptcyCase> cases;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenBankruptcyCase, BankruptcyCaseSearchIndex>(session);
                query = _mediator.Send(new BuildBankruptcyCaseQuery.Request(searchQueryModel, query)).Result;
                cases = session.GetAllFrom(query).ToList();
            }

            if (!cases.Any())
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("Error generating export - no matching Cases")
                };
            }

            var alert = _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
            if (!alert.IsSuccess())
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }

            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.SessionKey, "Advanced Bankruptcy Case Search Export")).Result;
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
        public sealed class Request : IRequest<RouteInfo>, IHaveBankruptcyCaseSearchFieldsReact
        {
            [TsNotNull]
            public IList<string> ChapterTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> BankruptcyStatusTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> ActivityTypes { get; set; } = new List<string>();
            [TsNotNull]
            public IList<string> Claimants { get; set; } = new List<string>();
            [TsNotNull]
            public string ClaimantType { get; set; } = "";
            [TsNull]
            public string FilingDateFrom { get; set; }
            [TsNull]
            public string FilingDateTo { get; set; }
            [TsNull]
            public string StatusDateFrom { get; set; }
            [TsNull]
            public string StatusDateTo { get; set; }
            [TsNull]
            public string ActivityDateFrom { get; set; }
            [TsNull]
            public string ActivityDateTo { get; set; }
            public bool ExcludeCasesWithNoAccounts { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public IList<string> AssetTypes { get; set; } = new List<string>();
            [TsNotNull]
            public string SortBy { get; set; } = "";
            [TsNotNull]
            public IList<string> Courts { get; set; } = new List<string>();
        }
    }
}