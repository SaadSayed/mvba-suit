using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateSelectedSuitCitationsCsvFile : RequestHandler<GenerateSelectedSuitCitationsCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSelectedSuitCitationsCsvFile(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Generate(IReadOnlyCollection<int> ids, IHaveAdvancedSuitCaseSearchFields request)
        {
            var searchQueryModel = _mediator.Send(new GetAdvancedSuitCaseSearchQueryModel.Request(request)).Result;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCase, SuitCaseSearchIndex>(session)
                    .Where(x => x.CaseId.In(ids))
                    .OfType<RavenSuitCase>();
                var cases = session.GetAllFrom(query, uint.MaxValue).ToList();
                _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Wait();
                var defendants = _mediator.Send(new BuildSuitCitationDefendantSearchResult.Request(cases, searchQueryModel)).Result;
                return _mediator.Send(new GenerateAdvancedSuitCaseCitationSearchCsvFile.Request(defendants, request.IncludeAccountNumbers)).Result;
            }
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

            return Generate(ids, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveAdvancedSuitCaseSearchFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Cases { get; set; } = new List<string>();
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey ServiceTypes { get; set; }
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey CaseStatus { get; set; }
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Counties { get; set; }
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Courts { get; set; }
            [TsNull]
            public string CreateDateRangeFrom { get; set; }
            [TsNull]
            public string CreateDateRangeTo { get; set; }
            [TsNull]
            public string CitationDateRangeFrom { get; set; }
            [TsNull]
            public string CitationDateRangeTo { get; set; }
            [TsNull]
            public string FilingDateRangeFrom { get; set; }
            [TsNull]
            public string FilingDateRangeTo { get; set; }
            [TsNull]
            public string JudgmentDateRangeFrom { get; set; }
            [TsNull]
            public string JudgmentDateRangeTo { get; set; }
            [TsNull]
            public IList<SelectedValueWithKeyAndSelected> JudgmentTypes { get; set; }
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Jurisdictions { get; set; }
            [TsNull]
            public IList<SelectedValueWithKeyAndSelected> SuitTypes { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public string ReportType { get; set; } = "";
            public bool ShouldBeDeleted { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy1 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy2 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy3 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy4 { get; set; }
            [TsNull]
            public SelectedValueWithKey SortBy5 { get; set; }
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey OutcomeTypes { get; set; }
            [TsNull]
            public RadioButtonListRequestModelHavingSelectedKey OrderBy { get; set; }
            public bool IncludeAccountNumbers { get; set; }
            [TsNotNull]
            public string NoCitationIssued { get; set; } = "";
            [TsNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey AssignedLegalAssistant { get; set; }
        }
    }
}