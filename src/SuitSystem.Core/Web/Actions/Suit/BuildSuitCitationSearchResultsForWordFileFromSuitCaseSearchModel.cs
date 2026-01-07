using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

using SuitCaseDefendantCitationListingForTemplate = SuitSystem.Core.Xpertdoc.TemplateData.CitationListing;
using SuitCaseDefendantListingForTemplate = SuitSystem.Core.Xpertdoc.TemplateData.DefendantListing;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class BuildSuitCitationSearchResultsForWordFileFromSuitCaseSearchModel : RequestHandler<BuildSuitCitationSearchResultsForWordFileFromSuitCaseSearchModel.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildSuitCitationSearchResultsForWordFileFromSuitCaseSearchModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Build(IEnumerable<RavenSuitCase> suitCases, SuitCaseSearchModel searchModel, AdvancedSuitCaseSearchQueryModel searchQueryModel)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();
            var cases = suitCases
                .Select(x => GetCaseListing(searchQueryModel, x, userCache, subjurisdictionCache))
                .Where(x => x.Defendants.Any())
                .ToList();

            var resultsModel = new CaseSearchDataResultsModel
            {
                ReturnResultsMessage = $"Total results: {cases.Count}",
                List = cases
            };

            var formDataModel = _mediator.Send(new GetSuitCaseSearchFormDataModelFromSuitCaseSearchModel.Request(searchModel)).Result;
            formDataModel.IsCitationSearch = true;
            var tempFileName = _mediator.Send(new GenerateSuitCaseSearchTemplate.Request(resultsModel, formDataModel, "CitationSearchResults", _mediator.CurrentUser())).Result;
            var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName.Replace("CitationSearch", "")));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedSuitCitationSearchWordFile.SessionKey, fileDownloadInfo, "Citation Search")).Result;
        }

        private CaseListing GetCaseListing(AdvancedSuitCaseSearchQueryModel searchQueryModel, RavenSuitCase x, UserCache userCache, SubjurisdictionCache subjurisdictionCache)
        {
            return new CaseListing
            {
                Id = x.CaseId,
                CauseNumber = x.CauseNumber,
                ControlNumber = x.ControlNumber,
                Styling = $"{x.PlaintiffStyling} vs. {x.DefendantStyling}",
                CreateDate = x.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                DateFiled = x.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                JudgmentDate = x.JudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                CaseStatus = _mediator.Send(new GetCaseStatus.Request(x)).Result,
                BaseTax = x.GetActiveTracts().Sum(y => y.BaseTax).FormatAsDollarValue(),
                CaseAlert = _mediator.Send(new FormatCaseAlert.Request(x, userCache)).Result,
                JudgmentTotalDue = x.JudgmentTotalDue != 0 && x.JudgmentDate.HasValue ? x.JudgmentTotalDue.FormatAsDollarValue() : null,
                TotalDue = _mediator.Send(new CalculateCurrentTotalDue.Request(x, subjurisdictionCache)).Result.FormatAsDollarValue(),
                BankruptcyNumber = x.LinkedBankruptcyCaseNumbers.CombineAsEnglishSentence(),
                Defendants = SearchSuitCaseDefendantCitations.FilterDefendants(searchQueryModel, x.GetActiveDefendants().ToList()).Select(y => ConvertToDefendantListing(searchQueryModel, y)).ToList(),
                AccountNumbers = x.GetActiveTracts().Select(y => y.AccountNumber).OrderBy(y => y).Join(", ")
            };
        }

        private SuitCaseDefendantListingForTemplate ConvertToDefendantListing(AdvancedSuitCaseSearchQueryModel searchQueryModel, RavenSuitCaseDefendant defendant)
        {
            var defendantListing = new SuitCaseDefendantListingForTemplate
            {
                Id = defendant.DefendantId,
                Name = defendant.DefendantDescriptionWithCapacity,
                ServiceAddress = FormatAddress(defendant.ServiceAddress)
            };
            var lastCitation = defendant.CitationHistory.OrderByDescending(z => z.CitationDate).FirstOrDefault();
            if (lastCitation is null || SearchSuitCaseDefendantCitations.CitationMatches(searchQueryModel.CitationDateFrom, searchQueryModel.CitationDateTo, searchQueryModel.Outcomes, lastCitation))
            {
                var citationListing = SearchSuitCaseDefendantCitations.MapCitation(lastCitation, defendant.ServiceType.Description);
                defendantListing.Citations = new List<SuitCaseDefendantCitationListingForTemplate>
                {
                    new SuitCaseDefendantCitationListingForTemplate
                    {
                        Id = citationListing.Id,
                        Details = citationListing.Details,
                        Comment = citationListing.Comments
                    }
                };
            }

            return defendantListing;
        }

        private string FormatAddress(RavenAddressWithCountryAndCounty address, string separator = "\n")
        {
            var forDisplay = _mediator.Send(new ConvertToAddressLabelAction.Request(address, null)).Result.FormatUsingSeparator(separator, true);
            return forDisplay;
        }

        protected override Alert Handle(Request request)
        {
            return Build(request.Cases, request.SearchModel, request.SearchQueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<RavenSuitCase> cases, SuitCaseSearchModel searchModel, AdvancedSuitCaseSearchQueryModel searchQueryModel)
            {
                Cases = cases;
                SearchModel = searchModel;
                SearchQueryModel = searchQueryModel;
            }

            public IEnumerable<RavenSuitCase> Cases { get; }
            public SuitCaseSearchModel SearchModel { get; }
            public AdvancedSuitCaseSearchQueryModel SearchQueryModel { get; }
        }
    }
}