using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSettingModel : RequestHandler<ConvertToSettingModel.Request, SettingModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSettingModel(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator,
            IValidationService validationService,
            IRepository repository)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
            _validationService = validationService;
            _repository = repository;
        }

        private SettingModel Convert(Setting source)
        {
            var model = new SettingModel
            {
                Id = source.Id,
                Name = source.SearchName,
                SettingType = _mediator.Send(new GetSettingTypesDropDownList.Request(source.SettingType)).Result,
                SettingDate = source.SettingDate,
                SettingTime = source.SettingTime.GetDisplayTime(),
                County = new DropDownListModel
                {
                    SelectedValue = new KeyValue(source.County.Id, source.County.Name),
                    Values = _dropDownListValueService.GetCountiesThatHaveCourtsOrderedByName().Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                SettingLocationType = _mediator.Send(new GetSettingLocationTypesDropDownList.Request(source.SettingLocationType)).Result,
                CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request(source.CourtType.OrDefault())).Result,
                CourtNumber = new DropDownListModel
                {
                    SelectedValue = new KeyValue(source.Court?.Id ?? 0, source.Court?.CourtNumber ?? ""),
                    Values = GetStateCourtsInCountyOrderedByCourtNumber(source.County).Select(x => new KeyValue(x.Id, x.CourtNumber)).ToList()
                },
                OtherLocation = source.OtherLocation,
                CanBeDeleted = !source.Cases.Any(),
                CanPostJudgments = source.Cases.Any(x => !x.Withdrawn && !x.Case.HasJudgment),
                CanReverseJudgments = source.Cases.Any(x => !x.Withdrawn && x.Case.HasJudgment),
                CanRemoveCasesFromSetting = source.Cases.Any(x => !x.Withdrawn),
                CanReinstateCasesInSetting = source.Cases.Any(x => x.Withdrawn),
                CaseOrder = _mediator.Send(new GetEntitySortOrder.Request(nameof(SettingCase))).Result,
                SettingCases = source.Cases
                    .Where(x => !x.Withdrawn)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x =>
                    {
                        var judgmentType = x.Case.JudgmentType.OrDefault();
                        var model2 = new SettingCaseModel2
                        {
                            Id = x.Id,
                            CaseId = x.Case.Id.ToString(),
                            CaseControlNumber = x.Case.ControlNumber,
                            Selected = true,
                            CaseDescription = x.Case.GetCaseDetails(),
                            NonMvbaClients = _mediator.Send(new GetPartiesForSetting.Request(x.Case)).Result.ToList(),
                            CitationByPostingOrPublication = _mediator.Send(new GetLastCitationIfByPostingOrPublication.Request(x.Case)).Result,
                            Answers = x.Case.DefendantAnswers,
                            StatusWithDate = x.Case.HasJudgment && !(x.Case.JudgmentType is null) ? $"{x.Case.JudgmentType.DisplayDescription}: {x.Case.JudgmentDate.DisplayAs_9_23_1976()}" : "",
                            JudgmentType = _mediator.Send(new GetJudgmentTypesDropDownList.Request(judgmentType)).Result,
                            CourtCosts = _mediator.Send(new GetSuitCaseCourtCosts.Request(x.Case)).Result?.Amount ?? 0,
                            IsDismissed = x.Case.CaseStatus == SuitCaseStatusType.Dismissed || x.Case.Inactive
                        };
                        return model2;
                    })
                    .ToList(),
                WithdrawnSettingCases = source.Cases
                    .Where(x => x.Withdrawn)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetSettingCaseModel2)
                    .ToList(),
                EntityType = DocumentSelectionType.Setting.Key
            };

            model.CaseCount = model.SettingCases.Count;
            model.WithdrawnCaseCount = model.WithdrawnSettingCases.Count;

            var user = _mediator.CurrentUser();
            var workingSet = _mediator.TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(WorkingSetType.Setting, source.Id, user);
            if (!(workingSet is null))
            {
                model.WorkingSet = new WorkingSetDetailsModel
                {
                    Id = workingSet.Id,
                    WorkingSetName = workingSet.Name,
                    IsInMyWorkingSet = true
                };
            }

            var validations = _validationService.For<Setting, SettingModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        private static SettingCaseModel2 GetSettingCaseModel2(SettingCase x)
        {
            return new SettingCaseModel2
            {
                Id = x.Id,
                CaseId = x.Case.Id.ToString(),
                CaseControlNumber = x.Case.ControlNumber,
                CaseDescription = x.Case.GetCaseDetails()
            };
        }

        private IOrderedEnumerable<StateCourt> GetStateCourtsInCountyOrderedByCourtNumber(County county)
        {
            return _repository.GetAll(new GetStateCourtsByCountyQuery(county))
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer());
        }

        protected override SettingModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingModel>
        {
            public Request([NotNull] Setting source)
            {
                Source = source;
            }

            [NotNull]
            public Setting Source { get; }
        }
    }
}