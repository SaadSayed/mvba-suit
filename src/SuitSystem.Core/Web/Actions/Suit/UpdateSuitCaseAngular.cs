using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseAngular : RequestHandler<UpdateSuitCaseAngular.Request, AngularResponseModel<SuitCaseEditModel>>
    {
        private readonly IFreezeJudgmentTaxRecordsStep _freezeJudgmentTaxRecordsStep;
        private readonly IMediator _mediator;
        private readonly CacheService _cacheService;
        private readonly ISaveService _saveService;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCaseAngular(
            IMediator mediator,
            IFreezeJudgmentTaxRecordsStep freezeJudgmentTaxRecordsStep,
            ISaveService saveService,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _freezeJudgmentTaxRecordsStep = freezeJudgmentTaxRecordsStep;
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _cacheService = mediator.GetCacheService();

            _saveService = saveService;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private AngularResponseModel<SuitCaseEditModel> Update(Case @case, IHavePopulateSuitCaseFields request)
        {
            var judgmentDateBefore = @case.JudgmentDate;

            if (string.IsNullOrEmpty(request.JudgmentType?.SelectedValue?.Key) && @case.SettingCases.Any(x => !x.Withdrawn))
            {
                return new AngularResponseModel<SuitCaseEditModel>(null, Alert.Failure($"Judgment Type cannot be empty as the case is in {@case.SettingCases.Where(x => !x.Withdrawn).Select(x => x.Setting.SearchName).Distinct().ToList().CombineAsEnglishSentence()} setting(s)"));
            }

            if (!_mediator.CurrentUserPermissions().IsAdmin &&
                !(request.CauseNumber is null) &&
                @case.CauseNumber != request.CauseNumber)
            {
                var ravenSuitCases = _mediator.Send(new SearchSuitCasesByCauseNumberWithAndWithoutPunctuation.Request(request.CauseNumber, 0, int.MaxValue)).Result;
                var casesWithSameCauseNumber = ravenSuitCases
                    .Where(x => x.ControlNumber != @case.ControlNumber) // exclude this one
                    .Where(x => string.Equals(x.CauseNumber, request.CauseNumber, StringComparison.CurrentCultureIgnoreCase))
                    .ToHashSet();
                var casesWithSameFilingCounty = ravenSuitCases
                    .Where(x => x.ControlNumber != @case.ControlNumber) // exclude this one
                    .Where(x => x.FilingCountyId > 0 && x.FilingCountyId == (request.County?.SelectedValue?.Id??0))
                    .ToHashSet();
                var casesWithSameSuitType = ravenSuitCases
                    .Where(x => x.ControlNumber != @case.ControlNumber) // exclude this one
                    .Where(x => SuitType.GetFor(x.SuitType) == SuitType.GetFor(request.SuitType.SelectedKey))
                    .ToHashSet();
                var matchingCases = new HashSet<RavenSuitCase>(casesWithSameCauseNumber);
                matchingCases.IntersectWith(casesWithSameFilingCounty);
                matchingCases.IntersectWith(casesWithSameSuitType);

                if (matchingCases.Any())
                {
                    return new AngularResponseModel<SuitCaseEditModel>(null, Alert.Failure("Cause number " + request.CauseNumber + " for this suit type and county is already in use in " + matchingCases.ChooseSingularOrPlural("case", "cases") + ": " + matchingCases.Select(x => x.ControlNumber).ToList().CombineAsEnglishSentence()));
                }
            }

            var causeNumberBefore = @case.CauseNumber;
            var caseAlertBefore = @case.CaseAlert;
            var populateAlert = _mediator.Send(new PopulateSuitCase.Request(request, @case)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCaseEditModel>(null, populateAlert);
            }

            if (causeNumberBefore != @case.CauseNumber)
            {
                _saveService.ExecuteNonQuery(new SetCauseNumberForCaseStatistics(@case));
                var efilingApi = _mediator.GetEFilingApi();
                // any existing efiletexas search result is no longer valid
                foreach (var fileType in CachedEfiletexasCaseFileType.GetAll())
                {
                    var fileName = fileType.GetFileName(@case) + efilingApi.SourceSuffix;
                    _cacheService.Remove(fileName);
                    _cacheService.Remove(fileName + CachedEfiletexasCaseFileType.ErrorFileSuffix);
                }

                @case.CaseTrackingId = null;

                if (!(@case.CauseNumber is null) && @case.FileDate.HasValue && !(@case.FilingCounty is null) && !(@case.FilingCourt is null) && !(@case.FilingCourtType is null))
                {
                    _ravenDbMessageRepository.Save(new UpdateCaseFilingInfoAsync.Request(@case.Id, @case.CauseNumber, @case.FileDate, @case.FilingCounty.Key, @case.FilingCourt.Id, @case.FilingCourtType.Key), _mediator.CurrentUser().LoginName);
                }
            }

            if (caseAlertBefore != @case.CaseAlert)
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var currentUser = _mediator.CurrentUser();
                @case.CaseAlertUser = currentUser;
                @case.CaseAlertDate = currentDateTime;
                @case.CaseAlert = request.CaseAlert;

                if (caseAlertBefore.IsNullOrEmpty(true))
                {
                    // adding
                    var eventType = SuitCaseEventType.CaseAlertAdded;
                    var caseEvent = new CaseEvent
                    {
                        CreateDate = currentDateTime,
                        EventDate = currentDateTime,
                        CreatedBy = currentUser,
                        Document = DocumentType.None,
                        Case = @case,
                        Event = eventType,
                        Details = $"{eventType.Description}",
                        LastActionMessage = $"{eventType.Description}"
                    };
                    _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
                }
                else if (request.CaseAlert.IsNullOrEmpty(true))
                {
                    // removing
                    var eventType = SuitCaseEventType.CaseAlertRemoved;
                    var caseEvent = new CaseEvent
                    {
                        CreateDate = currentDateTime,
                        EventDate = currentDateTime,
                        CreatedBy = currentUser,
                        Document = DocumentType.None,
                        Case = @case,
                        Event = eventType,
                        Details = $"{eventType.Description} was: {caseAlertBefore}",
                        LastActionMessage = $"{eventType.Description} was: {caseAlertBefore}"
                    };

                    _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

                    @case.CaseAlertUser = null;
                    @case.CaseAlertDate = null;
                    @case.CaseAlert = null;
                }
                else // changing
                {
                    var eventType = SuitCaseEventType.CaseAlertChanged;
                    var caseEvent = new CaseEvent
                    {
                        CreateDate = currentDateTime,
                        EventDate = currentDateTime,
                        CreatedBy = currentUser,
                        Document = DocumentType.None,
                        Case = @case,
                        Event = eventType,
                        Details = $"{eventType.Description} from: {caseAlertBefore}",
                        LastActionMessage = $"{eventType.Description} from \"{caseAlertBefore}\" to: {request.CaseAlert}"
                    };

                    _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
                }
            }

            if (!judgmentDateBefore.HasValue && @case.JudgmentDate.HasValue)
            {
                // user added judgment date
                if (@case.Tracts.SelectMany(x => x.TractPropertyAccounts).All(x => !x.JudgmentTaxRecords.Any()))
                {
                    // there were no judgment tax records, create them
                    var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
                    _freezeJudgmentTaxRecordsStep.Freeze(@case.JudgmentDate, currentTaxCalculationDate, @case);
                }
            }

            var notification = _mediator.SaveToSqlServer(@case);
            var model = _mediator.Send(new ConvertToSuitCaseEditModel.Request(@case)).Result;
            var alert = notification.BuildAlert<Case>(Operation.Save);
            return new AngularResponseModel<SuitCaseEditModel>(model, alert);
        }

        protected override AngularResponseModel<SuitCaseEditModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCaseEditModel>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Update(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCaseEditModel>>, IHavePopulateSuitCaseFields
        {
            [TsNull]
            public string CauseNumber { get; set; }
            [TsNull]
            public string PlaintiffStyling { get; set; }
            [TsNull]
            public string DefendantStyling { get; set; }
            [TsNull]
            public string FileDate { get; set; }
            [TsNull]
            public string LatestPetitionAmendFileDate { get; set; }
            [TsNull]
            public string LatestInterventionAmendFileDate { get; set; }
            [TsNull]
            public string JudgmentDate { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey LegalAssistant { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey JudgmentType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            public bool ShouldBeDeleted { get; set; }
            [TsNull]
            public string CaseAlert { get; set; }
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey SuitType { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}