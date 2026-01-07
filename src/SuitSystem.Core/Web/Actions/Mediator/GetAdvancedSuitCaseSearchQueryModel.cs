using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAdvancedSuitCaseSearchQueryModel : RequestHandler<GetAdvancedSuitCaseSearchQueryModel.Request, AdvancedSuitCaseSearchQueryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAdvancedSuitCaseSearchQueryModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AdvancedSuitCaseSearchQueryModel Get(IHaveAdvancedSuitCaseSearchFields searchModel)
        {
            var jurisdictions = _mediator.Send(new GetJurisdictionsForTaxCollectionOrderedByContractSortName.Request()).Result
                .ToDictionary(x => x.Id, x => x.Key);

            var filingDateRangeFrom = searchModel.FilingDateRangeFrom.TryGetDate();
            var filingDateRangeTo = searchModel.FilingDateRangeTo.TryGetDate();
            var judgmentDateRangeFrom = searchModel.JudgmentDateRangeFrom.TryGetDate();
            var judgmentDateRangeTo = searchModel.JudgmentDateRangeTo.TryGetDate();
            var createDateRangeFrom = searchModel.CreateDateRangeFrom.TryGetDate();
            var createDateRangeTo = searchModel.CreateDateRangeTo.TryGetDate();
            var citationDateRangeFrom = searchModel.CitationDateRangeFrom.TryGetDate();
            var citationDateRangeTo = searchModel.CitationDateRangeTo.TryGetDate();
            var model = new AdvancedSuitCaseSearchQueryModel();
            model.SuitTypes = searchModel.SuitTypes?.Where(x => x.Selected).Select(x => x.Key).ToList() ?? new List<string>();
            model.Jurisdictions = searchModel.Jurisdictions?.SelectedValues?.Select(x => jurisdictions[x.Id]).ToList() ?? new List<string>();
            model.Counties = searchModel.Counties?.SelectedValues?.Select(x => x.Id).ToList() ?? new List<int>();
            model.FilingDateFrom = filingDateRangeFrom;
            model.FilingDateTo = filingDateRangeTo;
            model.JudgmentDateFrom = judgmentDateRangeFrom;
            model.JudgmentDateTo = judgmentDateRangeTo;
            model.CreateDateFrom = createDateRangeFrom;
            model.CreateDateTo = createDateRangeTo;
            model.CitationDateFrom = citationDateRangeFrom;
            model.CitationDateTo = citationDateRangeTo;
            model.Courts = searchModel.Courts?.SelectedValues?.Select(x => x.Id).ToList() ?? new List<int>();
            model.CaseStatus = searchModel.CaseStatus?.SelectedValues?.Select(x => x.Key).ToList() ?? new List<string>();
            model.JudgmentTypes = searchModel.JudgmentTypes?.Where(x => x.Selected).Select(x => x.Key).ToList() ?? new List<string>();
            model.IsCaseListReport = AdvancedCaseSearchReportType.GetFor(searchModel.ReportType).OrDefault() == AdvancedCaseSearchReportType.CaseList;
            model.PageSize = searchModel.PageSize;
            model.PageNumber = searchModel.PageNumber;
            model.ShouldBeDeleted = searchModel.ShouldBeDeleted;
            model.OrderBy =  OrderDirection.GetFor(searchModel.OrderBy?.SelectedKey).OrDefault().Key;
            model.IncludeAccounts = searchModel.IncludeAccountNumbers;
            model.NoCitationIssued = IncludeExcludeOnly.GetFor(searchModel.NoCitationIssued).OrDefault();
            model.LegalAssistant = searchModel.AssignedLegalAssistant?.SelectedValues?.Select(x => x.Key).ToList() ?? new List<string>();

            if (!(searchModel.SortBy1 is null) && !string.IsNullOrEmpty(searchModel.SortBy1.Key))
            {
                model.SortBy.Add(searchModel.SortBy1.Key);
            }

            if (!(searchModel.SortBy2 is null) && !string.IsNullOrEmpty(searchModel.SortBy2.Key))
            {
                model.SortBy.Add(searchModel.SortBy2.Key);
            }

            if (!(searchModel.SortBy3 is null) && !string.IsNullOrEmpty(searchModel.SortBy3.Key))
            {
                model.SortBy.Add(searchModel.SortBy3.Key);
            }

            if (!(searchModel.SortBy4 is null) && !string.IsNullOrEmpty(searchModel.SortBy4.Key))
            {
                model.SortBy.Add(searchModel.SortBy4.Key);
            }

            if (!(searchModel.SortBy5 is null) && !string.IsNullOrEmpty(searchModel.SortBy5.Key))
            {
                model.SortBy.Add(searchModel.SortBy5.Key);
            }

            if (!(searchModel.OutcomeTypes is null))
            {
                model.Outcomes = searchModel.OutcomeTypes.SelectedValues is null ? new List<string>() : searchModel.OutcomeTypes.SelectedValues.Select(x => x.Key).Where(x => !(x is null)).ToList();
            }

            if (!(searchModel.ServiceTypes is null))
            {
                model.ServiceTypes = searchModel.ServiceTypes.SelectedValues is null ? new List<string>() : searchModel.ServiceTypes.SelectedValues.Select(x => x.Key).Where(x => !(x is null)).ToList();
            }

            if (model.NoCitationIssued == IncludeExcludeOnly.Only)
            {
                model.CitationDateFrom = null;
                model.CitationDateTo = null;
            }

            return model;
        }

        protected override AdvancedSuitCaseSearchQueryModel Handle(Request request)
        {
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AdvancedSuitCaseSearchQueryModel>
        {
            public Request(IHaveAdvancedSuitCaseSearchFields model)
            {
                Model = model;
            }

            public IHaveAdvancedSuitCaseSearchFields Model { get; }
        }
    }
}