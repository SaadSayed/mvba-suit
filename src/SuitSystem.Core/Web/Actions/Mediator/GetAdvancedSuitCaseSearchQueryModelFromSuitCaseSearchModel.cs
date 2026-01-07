using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel : RequestHandler<GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request, AdvancedSuitCaseSearchQueryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AdvancedSuitCaseSearchQueryModel Get(SuitCaseSearchModel searchModel)
        {
            var jurisdictions = _mediator.Send(new GetJurisdictionsForTaxCollectionOrderedByContractSortName.Request()).Result
                .ToDictionary(x => x.Id, x => x.Key);
            if (searchModel is null)
            {
                searchModel = new SuitCaseSearchModel();
            }

            var model = new AdvancedSuitCaseSearchQueryModel
            {
                SuitTypes = searchModel.SuitTypes?.Where(x => x.Selected).Select(x => x.Key).ToList(),
                Jurisdictions = searchModel.Jurisdictions?.SelectedValues?.Select(x => jurisdictions[x.Id]).ToList(),
                Counties = searchModel.Counties?.SelectedValues?.Select(x => x.Id).ToList(),
                FilingDateFrom = searchModel.FilingDateRangeFrom,
                FilingDateTo = searchModel.FilingDateRangeTo,
                JudgmentDateFrom = searchModel.JudgmentDateRangeFrom,
                JudgmentDateTo = searchModel.JudgmentDateRangeTo,
                CreateDateFrom = searchModel.CreateDateRangeFrom,
                CreateDateTo = searchModel.CreateDateRangeTo,
                CitationDateFrom = searchModel.CitationDateRangeFrom,
                CitationDateTo = searchModel.CitationDateRangeTo,
                Courts = searchModel.Courts?.SelectedValues?.Select(x => x.Id).ToList(),
                CaseStatus = searchModel.CaseStatus?.SelectedValues?.Select(x => x.Key).ToList(),
                JudgmentTypes = searchModel.JudgmentTypes?.Where(x => x.Selected).Select(x => x.Key).ToList(),
                IsCaseListReport = searchModel.ReportType == nameof(SuitCaseSearchModel.CaseList),
                PageSize = searchModel.PageSize,
                PageNumber = searchModel.PageNumber,
                ShouldBeDeleted = searchModel.ShouldBeDeleted,
                OrderBy = searchModel.OrderBy.SelectedKey,
                IncludeAccounts = searchModel.IncludeAccountNumbers,
                NoCitationIssued = IncludeExcludeOnly.GetFor(searchModel.NoCitationIssued),
                LegalAssistant = searchModel.AssignedLegalAssistant?.SelectedValues?.Select(x => x.Key).ToList() ?? new List<string>()
            };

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
            public Request(SuitCaseSearchModel model)
            {
                Model = model;
            }

            public SuitCaseSearchModel Model { get; }
        }
    }
}