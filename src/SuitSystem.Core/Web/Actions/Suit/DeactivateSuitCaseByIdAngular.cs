using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeactivateSuitCaseByIdAngular : RequestHandler<DeactivateSuitCaseByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateSuitCaseByIdAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private Alert Deactivate(Case @case, DateTime? eventDate, bool requestSendLastAction)
        {
            var alert = _mediator.Send(new GetCanDismissCase.Request(@case)).Result;
            if (!alert.IsSuccess())
            {
                return alert;
            }

            if (@case.Inactive)
            {
                return Alert.Failure($"{DomainEntityUIDescription.GetFor(typeof(Case))} has already been dismissed/released");
            }

            var user = _mediator.CurrentUser();

            var caseEvent = _mediator.Send(new ConvertToSuitCaseCaseEvent.Request(user, _systemService.CurrentDateTime, _systemService.CurrentDateTime, @case, SuitCaseEventType.CaseDismissed, DocumentType.None)).Result;
            if (eventDate.HasValue)
            {
                caseEvent.EventDate = eventDate.Value;
            }

            caseEvent.LastActionMessage = $"Case {@case.GetCaseNumber()} deactivated";
            var result = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;
            if (!result.Item2.IsValid)
            {
                return Alert.Failure($"Failed to record {SuitCaseEventType.CaseDismissed.Description}");
            }

            @case.Inactive = true;
            alert = _mediator.SaveToSqlServer(@case);
            if (!alert.IsSuccess())
            {
                return alert;
            }

            if (requestSendLastAction)
            {
                var suitLastActions = _mediator.Send(new GetSuitCaseLastActionsForCaseEvent.Request(@case, caseEvent)).Result;
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, suitLastActions)).Wait();
            }

            return alert.ToAlert("Successfully deactivated the Case");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            DateTime? eventDate = null;
            if (!string.IsNullOrEmpty(request.EventDate))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                eventDate = request.EventDate.GetDate();
            }
            return Deactivate(@case, eventDate, request.SendLastAction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string EventDate { get; set; }
            public bool SendLastAction { get; set; }
        }
    }
}