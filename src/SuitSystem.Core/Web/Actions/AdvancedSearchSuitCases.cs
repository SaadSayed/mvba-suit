using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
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
    public sealed class AdvancedSearchSuitCases : RequestHandler<AdvancedSearchSuitCases.Request, SuitCaseSearchResultsModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public AdvancedSearchSuitCases(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private SuitCaseSearchResultsModel Search(IHaveAdvancedSuitCaseSearchFields searchModel)
        {
            var searchQueryModel = _mediator.Send(new GetAdvancedSuitCaseSearchQueryModel.Request(searchModel)).Result;
            var pageSize = searchQueryModel.PageSize == 0 ? GetMenuModel.PageSize : searchQueryModel.PageSize;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCase, SuitCaseSearchIndex>(session).Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(1))).Statistics(out var stats);

                query = _mediator.Send(new BuildAdvancedSuitCaseSearchQuery.Request(searchQueryModel, query)).Result;

                var cases = query
                    .Skip(searchQueryModel.PageNumber * pageSize)
                    .Take(pageSize)
                    .ToList();

                var numDeleted = _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Result; // can result in a list shorter than pagesize

                var caseListingCases = cases
                    .Select(x => _mediator.Send(new ConvertToSuitCaseListing.Request(x, searchModel.IncludeAccountNumbers, subjurisdictionCache, userCache)).Result)
                    .ToList();

                var totalResults = stats.TotalResults - numDeleted;
                var resultsCount = totalResults == 0 ? "0" : totalResults.ToString("###,###,###");
                var sortOrder = _mediator.Send(new GetSuitCaseSearchSortBy.Request(searchQueryModel)).Result;
                return new SuitCaseSearchResultsModel
                {
                    TotalCount = totalResults,
                    PageSize = pageSize,
                    ReturnResultsMessage = $"Search returned {resultsCount} results {sortOrder}",
                    List = caseListingCases
                };
            }
        }

        protected override SuitCaseSearchResultsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseSearchResultsModel
                {
                    Alert = alert
                };
            }
            return Search(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseSearchResultsModel>, IHaveAdvancedSuitCaseSearchFields
        {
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