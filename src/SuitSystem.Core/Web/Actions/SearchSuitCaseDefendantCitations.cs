using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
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
    public sealed class SearchSuitCaseDefendantCitations : RequestHandler<SearchSuitCaseDefendantCitations.Request, SuitCaseSearchResultsModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSuitCaseDefendantCitations(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public static bool ShouldKeepDefendant(AdvancedSuitCaseSearchQueryModel queryModel, RavenSuitCaseDefendant defendant)
        {
            if (defendant.Inactive)
            {
                return false; // Never include inactive defendants in query or results. 
            }

            if (queryModel.NoCitationIssued == IncludeExcludeOnly.Exclude)
            {
                if (!defendant.CitationHistory.Any())
                {
                    return false; // If No Citation Issued is set to Exclude, then it should exclude those
                }
            }

            var lastCitation = defendant.CitationHistory.OrderByDescending(y => y.CitationDate).FirstOrDefault();

            // No Citation Issued is set to Include
            if (queryModel.ServiceTypes.Any())
            {
                // Only those defendants with no citation record should use the service type at the defendant level instead of the citation record
                if (!defendant.CitationHistory.Any())
                {
                    if (!queryModel.ServiceTypes.Contains(defendant.ServiceType.Key))
                    {
                        return false;
                    }
                }
                else
                {
                    // ReSharper disable once PossibleNullReferenceException
                    if (!queryModel.ServiceTypes.Contains(lastCitation.ServiceType.Key))
                    {
                        return false;
                    }
                }
            }

            if (queryModel.NoCitationIssued == IncludeExcludeOnly.Only)
            {
                if (defendant.CitationHistory.Any())
                {
                    return false;
                }

                // If we set No Citation Issued to Only, Citation Date Range and Outcome can be ignored
                return true;
            }

            if (!defendant.CitationHistory.Any())
            {
                // The citation date range and outcome can be ignored only for those with no citation.
                return true;
            }

            lastCitation = defendant.CitationHistory.OrderByDescending(y => y.CitationDate).First();
            if (queryModel.Outcomes.Any())
            {
                var outcome = lastCitation.Outcome is null || string.IsNullOrEmpty(lastCitation.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : lastCitation.Outcome.Key;
                if (!queryModel.Outcomes.Contains(outcome))
                {
                    return false;
                }
            }

            if (queryModel.NoCitationIssued != IncludeExcludeOnly.Only)
            {
                if (queryModel.CitationDateFrom.HasValue)
                {
                    if (!lastCitation.CitationDate.HasValue || lastCitation.CitationDate < queryModel.CitationDateFrom)
                    {
                        return false;
                    }
                }

                if (queryModel.CitationDateTo.HasValue)
                {
                    if (!lastCitation.CitationDate.HasValue || lastCitation.CitationDate > queryModel.CitationDateTo)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static IEnumerable<RavenSuitCaseDefendant> FilterDefendants(AdvancedSuitCaseSearchQueryModel queryModel, IList<RavenSuitCaseDefendant> defendants)
        {
            return defendants.Where(x => ShouldKeepDefendant(queryModel, x));
        }

        private SuitCaseSearchResultsModel Search(IHaveAdvancedSuitCaseSearchFields searchModel)
        {
            var searchQueryModel = _mediator.Send(new GetAdvancedSuitCaseSearchQueryModel.Request(searchModel)).Result;
            searchQueryModel.IsCitationSearch = true;
            var pageSize = searchQueryModel.PageSize == 0 ? GetMenuModel.PageSize : searchQueryModel.PageSize;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenSuitCase, SuitCaseSearchIndex>(session);

                query = _mediator.Send(new BuildSuitCitationQuery.Request(searchQueryModel, query)).Result;

                var returnedCases = session.GetAllFrom(query).ToList();
                _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(returnedCases)).Wait();

                var cases = returnedCases
                    .Select(@case =>
                    {
                        var caseListing = _mediator.Send(new ConvertToSuitCaseListing.Request(@case, searchModel.IncludeAccountNumbers, subjurisdictionCache, userCache)).Result;
                        caseListing.Defendants = FilterDefendants(searchQueryModel, @case.GetActiveDefendants().ToList())
                            .Select(y => ConvertToDefendantListing(y, searchQueryModel))
                            .ToList();
                        return caseListing;
                    })
                    .Where(x => x.Defendants.Any())
                    .ToList();

                var totalResults = cases.Count;
                var resultsCount = totalResults == 0 ? "0" : totalResults.ToString("###,###,###");
                var sortOrder = _mediator.Send(new GetSuitCaseSearchSortBy.Request(searchQueryModel)).Result;
                return new SuitCaseSearchResultsModel
                {
                    TotalCount = totalResults,
                    PageSize = pageSize,
                    ReturnResultsMessage = $"Search returned {resultsCount} results {sortOrder}",
                    List = cases.Skip(searchQueryModel.PageNumber * pageSize).Take(pageSize).ToList()
                };
            }
        }

        private SuitCaseDefendantListing ConvertToDefendantListing(RavenSuitCaseDefendant defendant, AdvancedSuitCaseSearchQueryModel searchQueryModel)
        {
            var defendantListing = new SuitCaseDefendantListing
            {
                Id = defendant.DefendantId,
                Name = defendant.DefendantDescriptionWithCapacity,
                ServiceAddress = FormatAddress(defendant.ServiceAddress),
                ServiceType = defendant.ServiceType.Description
            };
            var lastCitation = defendant.CitationHistory.OrderByDescending(x => x.CitationDate).FirstOrDefault();
            if (lastCitation is null || CitationMatches(searchQueryModel.CitationDateFrom, searchQueryModel.CitationDateTo, searchQueryModel.Outcomes, lastCitation))
            {
                defendantListing.Citations = new List<SuitCaseDefendantCitationListing>
                {
                    MapCitation(lastCitation, defendant.ServiceType.Description)
                };
            }

            return defendantListing;
        }

        private string FormatAddress(RavenAddressWithCountryAndCounty address, string separator = "\n")
        {
            var forDisplay = _mediator.Send(new ConvertToAddressLabelAction.Request(address, null)).Result.FormatUsingSeparator(separator, true);
            return forDisplay;
        }

        public static SuitCaseDefendantCitationListing MapCitation([CanBeNull] RavenSuitDefendantCitation citation, string defendantServiceTypeDescription)
        {
            if (citation is null)
            {
                return new SuitCaseDefendantCitationListing
                {
                    Details = "No Citation Issued (" + defendantServiceTypeDescription + ")"
                };
            }

            var citationDate = citation.CitationDate.DisplayAs_9_23_1976();
            var outcome = !(citation.Outcome is null) ? citation.Outcome.Description : "";
            var outcomeDate = citation.OutcomeDate.DisplayAs_9_23_1976();
            var serviceType = citation.ServiceType is null ? "" : citation.ServiceType.Description;
            var citationFormat = $"{citationDate} {serviceType}";
            if (outcome.Length == 0 && outcomeDate.Length == 0)
            {
                return new SuitCaseDefendantCitationListing
                {
                    Id = citation.CitationId,
                    Details = citationFormat,
                    Comments = citation.Comments
                };
            }

            return new SuitCaseDefendantCitationListing
            {
                Id = citation.CitationId,
                Details = $"{citationFormat} - {outcome} {outcomeDate}",
                Comments = citation.Comments
            };
        }

        public static bool CitationMatches(DateTime? citationDateFrom, DateTime? citationDateTo, List<string> outcomes, RavenSuitDefendantCitation citation)
        {
            if (citation is null)
            {
                return false;
            }

            if (!outcomes.Any())
            {
                return true;
            }

            var outcome = citation.Outcome is null || string.IsNullOrEmpty(citation.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : citation.Outcome.Key;
            if (!outcomes.Contains(outcome))
            {
                return true;
            }

            var inRange = true;
            if (citationDateFrom.HasValue)
            {
                inRange &= citation.CitationDate >= citationDateFrom;
            }

            if (citationDateTo.HasValue)
            {
                inRange &= citation.CitationDate <= citationDateTo;
            }

            return inRange;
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