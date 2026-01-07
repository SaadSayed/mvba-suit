using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class DismissDefendantsAndTractsStep : IDismissDefendantsAndTractsStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DismissDefendantsAndTractsStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var currentDate = _mediator.CurrentDateTime();
            var user = _mediator.Send(new GetCurrentUser.Request()).Result;

            var eventText = "Account ";
            var documentType = templateData.DocumentTypes.FirstOrDefault();
            if (documentType == DocumentType.MotionForPartialDismissal ||
                documentType == DocumentType.PartialNonSuit)
            {
                eventText += "Dismissed";
            }
            else if (documentType == DocumentType.PartialReleaseOfJudgment ||
                     documentType == DocumentType.Judgment ||
                     documentType == DocumentType.TakeNothingJudgment ||
                     documentType == DocumentType.CourtCostsJudgment)
            {
                eventText += "Released";
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
            {
                return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.ErrorFor("User is not a valid user in " + Core.Constants.SystemName),
                };
            }

            var defendantNotification = DismissDefendants(selectedData.Case, selectedData.Case.ActiveDefendants.ToList(), selectedData.Defendants ?? new List<Defendant>());

            if (selectedData.Defendants?.Any() == true && defendantNotification.IsValid)
            {
                selectedData.Defendants.ForEach(x => SaveCaseEvents(user, currentDate, selectedData.Case, eventText.Contains("Dismissed") ? SuitCaseEventType.DefendantDismissed : SuitCaseEventType.DefendantReleased, documentType, x.Name, x.Id));
            }

            var tractNotification = DismissTracts(selectedData.Case, selectedData.Case.ActiveTracts.ToList(), selectedData.Tracts ?? new List<Tract>());

            if (tractNotification.IsValid && selectedData.Tracts?.Any() == true)
            {
                selectedData.Tracts.ForEach(x => SaveCaseEvents(user, currentDate, selectedData.Case, eventText.Contains("Dismissed") ? SuitCaseEventType.TractDismissed : SuitCaseEventType.TractReleased, documentType, x.AccountNumber, x.Id));

                var lastActionUpdates = from tractPropertyAccount in selectedData.Tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                        .Where(x => !(x.EnterprisePropertyAccountId is null))
                    select _mediator.Send(new GetSuitLastActionForCaseTractPropertyAccountDeleteEvent.Request(tractPropertyAccount, user, currentDate, $"{eventText} ({tractPropertyAccount.Tract.Case.GetCaseNumber()})")).Result;
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, lastActionUpdates.ToList())).Wait();
            }

            if (tractNotification.Messages.Any(x => x.Severity == NotificationSeverity.Warning && x.Message.Contains(GetCanDismissTract.TractCannotBeDismissedReleasedAsItIsBidInTrustWarningMessage)))
            {
                tractNotification = Notification.Empty;
            }

            tractNotification.Add(defendantNotification);
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = tractNotification
            };
        }

        private Notification DismissTracts(Case @case, IList<Tract> entities, IReadOnlyList<Tract> dismissedEntities)
        {
            if (dismissedEntities.Any())
            {
                foreach (var tract in dismissedEntities)
                {
                    var alert = _mediator.Send(new DismissTract.Request(tract)).Result;
                    if (!alert.IsSuccess())
                    {
                        return alert.ToNotification();
                    }

                    entities.NormalizeDisplayOrderNumbers();
                }

                var caseAlert = _mediator.SaveToSqlServer(@case);
                if (!caseAlert.IsSuccess())
                {
                    return caseAlert.ToNotification();
                }
            }

            return Notification.Empty;
        }

        private Notification DismissDefendants(Case @case, IList<Defendant> entities, IReadOnlyList<Defendant> dismissedEntities)
        {
            if (dismissedEntities.Any())
            {
                foreach (var entity in dismissedEntities)
                {
                    var notification2 = DismissDefendant(entity);
                    if (!notification2.IsValid)
                    {
                        return notification2;
                    }

                    entities.NormalizeDisplayOrderNumbers();
                }

                var alert = _mediator.SaveToSqlServer(@case);
                if (!alert.IsSuccess())
                {
                    return alert.ToNotification();
                }
            }

            return Notification.Empty;
        }

        private Notification DismissDefendant(Defendant defendant)
        {
            if (defendant.Inactive)
            {
                return Notification.ErrorFor("Defendant has already been dismissed/released");
            }

            defendant.Inactive = true;
            return _mediator.Send(new SaveSuitCaseDefendantToSqlServer.Request(defendant)).Result.ToNotification();
        }

// ReSharper disable once SuggestBaseTypeForParameter
        private void SaveCaseEvents(
            User user,
            DateTime currentDate,
            Case @case,
            // ReSharper disable once SuggestBaseTypeForParameter
            SuitCaseEventType caseEventType,
            // ReSharper disable once SuggestBaseTypeForParameter
            DocumentType documentType,
            string @for,
            int id)
        {
            if (caseEventType is null || documentType is null)
            {
                return;
            }

            var messageObject = new UpdateCaseEventRecordAsync.Request
            {
                CreatedByLoginName = user.LoginName,
                CreateDate = currentDate,
                CaseId = @case.Id,
                CauseNumber = @case.CauseNumber,
                CaseEventTypes = new[] { caseEventType.Key },
                DocumentType = documentType.Key,
                Details = @for,
                ReferenceId = id
            };

            _mediator.SendAsync(messageObject);
        }
    }
}