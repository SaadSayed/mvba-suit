using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetAdvancedSuitCaseSearchHome : RequestHandler<GetAdvancedSuitCaseSearchHome.Request, SuitCaseSearchModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAdvancedSuitCaseSearchHome(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private SuitCaseSearchModel Get()
        {
            var searchModel = GetCaseSearchListValues();
            var suitType = searchModel.SuitTypes.FirstOrDefault(x => x.Key == SuitType.Suit.Key);
            if (!(suitType is null))
            {
                suitType.Selected = true;
            }

            return searchModel;
        }

        private SuitCaseSearchModel GetCaseSearchListValues()
        {
            var searchModel = new SuitCaseSearchModel
            {
                SuitTypes = _mediator.Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList(),
                JudgmentTypes = _mediator.Send(new GetJudgmentTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList(),
                Jurisdictions = new MultiSelectModel
                {
                    Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false)).ToList()
                },
                Counties = _mediator.Send(new GetCountiesMultiSelect.Request()).Result,
                Courts = new MultiSelectModel
                {
                    Values = _dropDownListValueService.GetStateCourtsForDropDownListOrderedByCourtNumber().ToKeyValue().ToList()
                },
                AssignedLegalAssistant = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetActiveLegalAssistantsDropDownList.Request()).Result.Values.ToKeyValue().ToList()
                },
                CaseStatus = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetSuitCaseStatusTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList()
                },
                OutcomeTypes = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetServiceOutcomeTypesDropDownList.Request()).Result.Values.Concat(new[] { GetServiceOutcomeTypesDropDownList.GetItem(ServiceOutcomeType.NoOutcome) }).ToKeyValue().ToList()
                },
                ServiceTypes = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetServiceTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList()
                },
                NoCitationIssued = IncludeExcludeOnly.Exclude.Key,
                JudgmentCaseStatus = _dropDownListValueService.GetSuitCaseStatusTypesOrderedByDisplayOrderNumber()
                    .Where(x => x == SuitCaseStatusType.Judgment || x == SuitCaseStatusType.Sale || x == SuitCaseStatusType.Released)
                    .Select(x => x.Key)
                    .ToList(),
                CaseList = nameof(SuitCaseSearchModel.CaseList),
                CitationList = nameof(SuitCaseSearchModel.CitationList),
                ReportType = nameof(SuitCaseSearchModel.CaseList),
                IncludeAccountNumbers = true,
                SortCaseListBy = _mediator.Send(new GetSuitCaseSearchSortByDropDownList.Request()).Result,
                SortCitationListBy = _mediator.Send(new GetCaseCitationSearchSortByDropDownList.Request()).Result,
                OrderBy = _mediator.Send(new GetOrderDirectionsRadioButtonList.Request(OrderDirection.GetDefault())).Result
        };
            return searchModel;
        }

        protected override SuitCaseSearchModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseSearchModel>
        {
        }
    }
}