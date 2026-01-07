using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseEditModel : RequestHandler<ConvertToSuitCaseEditModel.Request, SuitCaseEditModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseEditModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private IList<KeyValue> GetFilingCountiesForDropDown(Case @case)
        {
            var collectableCounties = @case.Tracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Select(x => x.Jurisdiction)
                .SelectMany(x => x.FilingCounties)
                .Distinct()
                .ToList();
            if (!collectableCounties.Any())
            {
                collectableCounties = _mediator.GetAllCounties().ToList();
            }

            return collectableCounties
                .OrderBy(x => x.Name)
                .Where(x => x.Courts.Any())
                .Select(GetCountiesDropDownList.GetItem)
                .ToList();
        }

        private SuitCaseEditModel Convert(Case source)
        {
            var legalAssistant = source.LegalAssistant ?? _mediator.Send(new TryGetLegalAssistant.Request(source.ActiveTracts)).Result;
            var filingCounty = source.FilingCounty;
            var courtType = source.FilingCourtType.OrDefault();
            var judgmentType = source.JudgmentType.OrDefault();
            var filingCourt = source.FilingCourt;

            var model = new SuitCaseEditModel
            {
                Id = source.Id.ToString(),
                IsDeactivated = source.Inactive,
                ControlNumber = source.ControlNumber,
                CauseNumber = source.CauseNumber,
                CauseListControlNumber = source.CauseListControlNumber,
                PlaintiffStyling = source.PlaintiffStyling,
                DefendantStyling = source.DefendantStyling,
                FileDate = source.FileDate,
                LatestPetitionAmendFileDate = source.LatestPetitionAmendFileDate,
                LatestInterventionAmendFileDate = source.LatestInterventionAmendFileDate,
                County = new DropDownListModel
                {
                    SelectedValue = new KeyValue(filingCounty?.Id ?? 0, filingCounty?.Name),
                    Values = GetFilingCountiesForDropDown(source)
                },
                CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request(courtType)).Result,
                CourtNumber = new DropDownListModel
                {
                    SelectedValue = new KeyValue(filingCourt?.Id ?? 0, filingCourt?.CourtNumber),
                    Values = _mediator.Send(new GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber.Request(source.FilingCounty, source.FilingCourt)).Result
                        .Where(y => y.CourtType == courtType)
                        .Select(x => new KeyValue(x.Id, x.CourtNumber)).ToList()
                },
                SigningAttorney = source.SigningAttorneyDisplay,
                SecondaryAttorney = source.SecondaryAttorneyDisplay,
                LegalAssistant = _mediator.Send(new GetActiveSuitLegalAssistantsDropDownList.Request(legalAssistant)).Result,
                JudgmentType = _mediator.Send(new GetJudgmentTypesDropDownList.Request(judgmentType)).Result,
                JudgmentDate = source.JudgmentDate,
                ShouldBeDeleted = source.ShouldBeDeleted,
                CaseAlert = source.CaseAlert,
                SuitType = _mediator.Send(new GetSuitTypesRadioButtonList.Request(source.SuitType)).Result,
                SelectedSuitType = source.SuitType.Description,
                CanChangeSuitType = source.Id != 0 && _mediator.Send(new GetCanChangeSuitType.Request(source)).Result
            };
            var validations = _validationService.For<Case, SuitCaseEditModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override SuitCaseEditModel Handle(Request request)
        {
            return Convert(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseEditModel>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}