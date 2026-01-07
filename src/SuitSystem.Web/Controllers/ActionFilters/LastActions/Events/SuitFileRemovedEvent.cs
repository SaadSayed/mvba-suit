using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class SuitFileRemovedEvent : NotificationHandler<CreateCaseTrackingEventRequest>
    {
        private readonly IMediator _mediator;
        private readonly IStatisticCreator _statisticCreator;

        [System.Diagnostics.DebuggerStepThrough]
        public SuitFileRemovedEvent(
            IStatisticCreator statisticCreator,
            IMediator mediator)
        {
            _statisticCreator = statisticCreator;
            _mediator = mediator;
        }

        private CaseEvent Execute(Case @case, SuitCaseModel caseSnapShotBeforeAction, User user, DateTime currentDate, ICollection<Action> actionsToPerformOnSaveSuccess)
        {
            var caseEventType = SuitCaseEventType.SuitRemoved;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = caseEventType,
                LastActionMessage = $"Suit File Date ({caseSnapShotBeforeAction.FileDate.DisplayAs_9_23_1976()}) removed",
                Document = DocumentType.None,
                Case = @case
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            CalculationDate calculationDate = caseEvent.EventDate;
            _mediator.Send(new UpdateSuitCaseTaxes.Request(@case, false, calculationDate)).Wait();
            _mediator.Send(new UpdateCoPlaintiffAmounts.Request(@case)).Wait();

            actionsToPerformOnSaveSuccess.Add(() =>
            {
                _statisticCreator.CreateStatistics(@case, DocumentType.None, Array.Empty<Tract>(), Array.Empty<Defendant>(), null, currentDate, user, caseEvent.EventDate, caseEventType);
                var coPlaintiffStats = _mediator.Send(new CreateCoPlaintiffStatistics.Request(@case, DocumentType.None, Array.Empty<Tract>(), Array.Empty<Defendant>(), currentDate, user, caseEvent.EventDate, caseEventType)).Result;
                foreach (var coPlaintiffStatistic in coPlaintiffStats)
                {
                    _mediator.SaveToSqlServer(coPlaintiffStatistic);
                }
            });
            return caseEvent;
        }

        private static bool ShouldExecuteEvent(Case @case, SuitCaseModel caseSnapShotBeforeAction)
        {
            return !@case.FileDate.HasValue && @case.CauseNumber is null && caseSnapShotBeforeAction.FileDate.HasValue;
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
    }
}