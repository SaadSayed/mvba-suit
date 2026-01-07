using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class JudgmentTakenEvent : NotificationHandler<CreateCaseTrackingEventRequest>
    {
        private readonly IFreezeJudgmentTaxRecordsStep _freezeJudgmentTaxRecordsStep;
        private readonly IMediator _mediator;
        private readonly IStatisticCreator _statisticCreator;

        [System.Diagnostics.DebuggerStepThrough]
        public JudgmentTakenEvent(
            IFreezeJudgmentTaxRecordsStep freezeJudgmentTaxRecordsStep,
            IStatisticCreator statisticCreator,
            IMediator mediator)
        {
            _statisticCreator = statisticCreator;
            _mediator = mediator;
            _freezeJudgmentTaxRecordsStep = freezeJudgmentTaxRecordsStep;
        }

        private CaseEvent Execute(Case @case, SuitCaseModel caseSnapShotBeforeAction, User user, DateTime currentDate, IList<Action> actionsToPerformOnSaveSuccess)
        {
            var actionParameters = new ActionParameters
            {
                Case = @case,
                CaseSnapShotBeforeChange = caseSnapShotBeforeAction,
                User = user,
                CurrentDate = currentDate,
                ActionsToPerformOnSaveSuccess = actionsToPerformOnSaveSuccess
            };
            var actionsToPerformInOrder = new Action<ActionParameters>[]
            {
                CheckToIncludeSuitFees,
                CreateCaseEventAndAddToCase,
                FreezeJudgmentTaxRecords,
                CalculateTaxes,
                CalculateCoPlaintiffAmounts,
                AddCaseStatistics,
                AddCoPlaintiffStatistics
            };
            foreach (var action in actionsToPerformInOrder)
            {
                action(actionParameters);
            }

            return actionParameters.CaseEvent;
        }

        private static bool ShouldExecuteEvent(Case @case, SuitCaseModel caseSnapShotBeforeAction)
        {
            return @case.HasJudgment && (@case.JudgmentDate != caseSnapShotBeforeAction.JudgmentDate || @case.JudgmentType != JudgmentType.GetFor(caseSnapShotBeforeAction.JudgmentType));
        }

        private void AddCaseStatistics(ActionParameters actionParameters)
        {
            _statisticCreator.CreateStatistics(actionParameters.Case,
                DocumentType.None,
                Array.Empty<Tract>(),
                Array.Empty<Defendant>(),
                null,
                actionParameters.CurrentDate,
                actionParameters.User,
                actionParameters.CaseEvent.EventDate,
                actionParameters.CaseEvent.Event);
        }

        private void AddCoPlaintiffStatistics(ActionParameters actionParameters)
        {
            actionParameters.ActionsToPerformOnSaveSuccess.Add(() =>
            {
                var coPlaintiffStats = _mediator.Send(new CreateCoPlaintiffStatistics.Request(
                    actionParameters.Case,
                    DocumentType.None,
                    Array.Empty<Tract>(),
                    Array.Empty<Defendant>(),
                    actionParameters.CurrentDate,
                    actionParameters.User,
                    actionParameters.CaseEvent.EventDate,
                    actionParameters.CaseEvent.Event)).Result;
                foreach (var coPlaintiffStatistic in coPlaintiffStats)
                {
                    _mediator.SaveToSqlServer(coPlaintiffStatistic);
                }
            });
        }

        private void CalculateCoPlaintiffAmounts(ActionParameters actionParameters)
        {
            _mediator.Send(new UpdateCoPlaintiffAmounts.Request(actionParameters.Case)).Wait();
        }

        private void CalculateTaxes(ActionParameters actionParameters)
        {
            CalculationDate calculationDate = actionParameters.CaseEvent.EventDate;
            _mediator.Send(new UpdateSuitCaseTaxes.Request(actionParameters.Case, actionParameters.IncludeCaseFees, calculationDate)).Wait();
        }

        private static void CheckToIncludeSuitFees(ActionParameters actionParameters)
        {
            if (actionParameters.Case.JudgmentType == JudgmentType.Judgment)
            {
                actionParameters.IncludeCaseFees = DocumentType.Judgment.Category.IncludeSuitFees;
            }
            else if (actionParameters.Case.JudgmentType == JudgmentType.CourtCostsJudgment)
            {
                actionParameters.IncludeCaseFees = DocumentType.CourtCostsJudgment.Category.IncludeSuitFees;
            }
            else if (actionParameters.Case.JudgmentType == JudgmentType.TakeNothingJudgment)
            {
                actionParameters.IncludeCaseFees = DocumentType.TakeNothingJudgment.Category.IncludeSuitFees;
            }
        }

        private void CreateCaseEventAndAddToCase(ActionParameters actionParameters)
        {
            var caseSnapShotBeforeChange = actionParameters.CaseSnapShotBeforeChange;
            var @case = actionParameters.Case;

            var judgmentTakenEventType = @case.JudgmentType.OrDefault().CaseEventType;
            var caseEvent = new CaseEvent
            {
                CreateDate = actionParameters.CurrentDate,
// ReSharper disable once PossibleInvalidOperationException
                EventDate = actionParameters.Case.JudgmentDate.Value,
                CreatedBy = actionParameters.User,
                Document = DocumentType.None,
                Case = actionParameters.Case,
                Event = judgmentTakenEventType,
                LastActionMessage = $"{judgmentTakenEventType.GetCaseEventDescription(DocumentType.None, null, @case.SuitType, @case.JudgmentType)} on {@case.JudgmentDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})"
            };

            if (caseSnapShotBeforeChange.JudgmentDate.HasValue &&
                caseSnapShotBeforeChange.JudgmentDate != @case.JudgmentDate &&
                caseSnapShotBeforeChange.JudgmentType != @case.JudgmentType.OrDefault().Key)
            {
                caseEvent.Details = $"Judgment changed from {JudgmentType.GetFor(caseSnapShotBeforeChange.JudgmentType).OrDefault().Description} ({caseSnapShotBeforeChange.JudgmentDate.DisplayAs_9_23_1976()})";
                caseEvent.LastActionMessage = $"Judgment changed from {JudgmentType.GetFor(caseSnapShotBeforeChange.JudgmentType).OrDefault().Description} - {caseSnapShotBeforeChange.JudgmentDate.DisplayAs_9_23_1976()} to {@case.JudgmentType.OrDefault().Description} - {@case.JudgmentDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})";
            }

            if (caseSnapShotBeforeChange.JudgmentDate.HasValue &&
                caseSnapShotBeforeChange.JudgmentDate != @case.JudgmentDate &&
                caseSnapShotBeforeChange.JudgmentType == @case.JudgmentType.OrDefault().Key)
            {
                caseEvent.Details = $"Judgment Date changed from {caseSnapShotBeforeChange.JudgmentDate.DisplayAs_9_23_1976()}";
                caseEvent.LastActionMessage = $"Judgment Date changed from {caseSnapShotBeforeChange.JudgmentDate.DisplayAs_9_23_1976()} to {@case.JudgmentDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})";
            }

            if (caseSnapShotBeforeChange.JudgmentDate.HasValue &&
                caseSnapShotBeforeChange.JudgmentDate == @case.JudgmentDate &&
                caseSnapShotBeforeChange.JudgmentType != @case.JudgmentType.OrDefault().Key)
            {
                caseEvent.Details = $"Judgment Type changed from {JudgmentType.GetFor(caseSnapShotBeforeChange.JudgmentType).OrDefault().Description}";
                caseEvent.LastActionMessage = $"Judgment Type changed from {JudgmentType.GetFor(caseSnapShotBeforeChange.JudgmentType).OrDefault().Description} to {@case.JudgmentType.OrDefault().Description} ({@case.GetCaseNumber()})";
            }

            actionParameters.CaseEvent = caseEvent;

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
        }

        private void FreezeJudgmentTaxRecords(ActionParameters actionParameters)
        {
            if (!actionParameters.Case.Tracts
                    .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                    .SelectMany(x => x.JudgmentTaxRecords)
                    .Any())
            {
                var templateData = new TemplateData
                {
// ReSharper disable once PossibleInvalidOperationException
                    TaxCalculationMonth = _mediator.Send(new GetMonth.Request(actionParameters.Case.JudgmentDate.Value.Month)).Result,
                    TaxCalculationYear = actionParameters.Case.JudgmentDate.Value.Year
                };
                var selectedData = new SelectedData
                {
                    Case = actionParameters.Case
                };
                _freezeJudgmentTaxRecordsStep.Execute(templateData, selectedData);
            }
        }

        protected override void Handle(CreateCaseTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.Case, notification.CaseSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.Case, notification.CaseSnapShotBeforeAction, notification.User, notification.CurrentDate, notification.ActionsToPerformOnSaveSuccess);
            notification.CaseEvents.Add(caseEvent);
        }

        private class ActionParameters
        {
            public IList<Action> ActionsToPerformOnSaveSuccess { get; set; }
            public Case Case { get; set; }
            public CaseEvent CaseEvent { get; set; }
            public SuitCaseModel CaseSnapShotBeforeChange { get; set; }
            public DateTime CurrentDate { get; set; }
            public bool IncludeCaseFees { get; set; }
            public User User { get; set; }
        }
    }
}