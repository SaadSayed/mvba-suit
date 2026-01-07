using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class BuildSuitCitationDefendantSearchResult : RequestHandler<BuildSuitCitationDefendantSearchResult.Request, List<SuitCitationDefendantSearchResultModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildSuitCitationDefendantSearchResult(IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<SuitCitationDefendantSearchResultModel> Build(IEnumerable<RavenSuitCase> cases, AdvancedSuitCaseSearchQueryModel queryModel)
        {
            var userCache = _mediator.CreateUserCache();
            var citations = new List<SuitCitationDefendantSearchResultModel>();
            foreach (var @case in cases)
            {
                var activeDefendants = @case.GetActiveDefendants().ToList();
                if (!activeDefendants.Any())
                {
                    continue;
                }

                var filteredDefendants = SearchSuitCaseDefendantCitations.FilterDefendants(queryModel, activeDefendants);
                foreach (var defendant in filteredDefendants)
                {
                    var lastCitation = defendant.CitationHistory.OrderByDescending(y => y.CitationDate).FirstOrDefault();
                    if (lastCitation is null)
                    {
                        citations.Add(GetCitation(@case, defendant, null, userCache));
                        continue;
                    }

                    var outcome = lastCitation.Outcome is null || string.IsNullOrEmpty(lastCitation.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : lastCitation.Outcome.Key;
                    if (!queryModel.Outcomes.Any() || queryModel.Outcomes.Contains(outcome))
                    {
                        if (queryModel.ServiceTypes.Any() && !queryModel.ServiceTypes.Contains(lastCitation.ServiceType.Key))
                        {
                            continue;
                        }

                        if (queryModel.CitationDateFrom.HasValue && queryModel.CitationDateTo.HasValue)
                        {
                            if (lastCitation.CitationDate >= queryModel.CitationDateFrom && lastCitation.CitationDate <= queryModel.CitationDateTo)
                            {
                                citations.Add(GetCitation(@case, defendant, lastCitation, userCache));
                            }
                        }
                        else if (queryModel.CitationDateFrom.HasValue)
                        {
                            if (lastCitation.CitationDate >= queryModel.CitationDateFrom)
                            {
                                citations.Add(GetCitation(@case, defendant, lastCitation, userCache));
                            }
                        }
                        else if (queryModel.CitationDateTo.HasValue)
                        {
                            if (lastCitation.CitationDate <= queryModel.CitationDateTo)
                            {
                                citations.Add(GetCitation(@case, defendant, lastCitation, userCache));
                            }
                        }
                        else
                        {
                            citations.Add(GetCitation(@case, defendant, lastCitation, userCache));
                        }
                    }
                }
            }

            return citations;
        }

        private SuitCitationDefendantSearchResultModel GetCitation(RavenSuitCase @case, RavenSuitCaseDefendant defendant, [CanBeNull] RavenSuitDefendantCitation citation, UserCache userCache)
        {
            var result = new SuitCitationDefendantSearchResultModel
            {
                ControlNumber = @case.ControlNumber,
                CauseNumber = @case.CauseNumber,
                PlaintiffStyling = @case.PlaintiffStyling,
                DefendantStyling = @case.DefendantStyling,
                BankruptcyNumber = @case.LinkedBankruptcyCaseNumbers.Join(","),
                DateFiled = @case.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC(),
                CaseLink = "http://" + Core.Constants.ServerName + "/" + Core.Constants.Routes.CaseDetails(@case),
                Defendant = defendant.Name,
                ServiceParty = defendant.ServiceParty,
                ServiceType = defendant.ServiceType.Description,
                CitationDate = citation?.CitationDate,
                OutcomeDate = citation?.OutcomeDate,
                CaseAlert = FormatCaseAlert(@case, userCache),
                AccountNumbers = @case.GetActiveTracts().Select(x => x.AccountNumber).OrderBy(x => x).Join(", "),
                CitationComment = citation?.Comments
            };
            if (citation?.Outcome is null)
            {
                if (citation?.ServiceType is null)
                {
                    result.Outcome = "No citation Issued (" + defendant.ServiceType.Description + ")";
                }
            }
            else
            {
                result.Outcome = citation.Outcome.Description;
            }

            if (!(defendant.ServiceAddress is null))
            {
                result.ServicePartyAddress = defendant.ServiceAddress.FormatUsingCommaSeparator();
            }

            return result;
        }

        private string FormatCaseAlert(RavenSuitCase @case, UserCache userCache)
        {
            return _mediator.Send(new FormatCaseAlert.Request(@case, userCache)).Result;
        }

        protected override List<SuitCitationDefendantSearchResultModel> Handle(Request request)
        {
            return Build(request.Cases, request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SuitCitationDefendantSearchResultModel>>
        {
            public Request(List<RavenSuitCase> cases, AdvancedSuitCaseSearchQueryModel queryModel)
            {
                Cases = cases;
                QueryModel = queryModel;
            }

            public List<RavenSuitCase> Cases { get; }
            public AdvancedSuitCaseSearchQueryModel QueryModel { get; }
        }
    }
}