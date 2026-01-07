using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseCaseEvent : RequestHandler<ConvertToSuitCaseCaseEvent.Request, CaseEvent>
    {
        public static CaseEvent Convert(User user, DateTime eventDate, DateTime createDate, Case @case, SuitCaseEventType caseEventType, DocumentType documentType, string details = null, int? referenceId = null)
        {
            var caseEvent = new CaseEvent
            {
                CreatedBy = user,
                EventDate = eventDate,
                CreateDate = createDate,
                Case = @case,
                Event = caseEventType,
                Document = documentType,
                Details = details,
                ReferenceId = referenceId
            };
            return caseEvent;
        }

        protected override CaseEvent Handle(Request request)
        {
            return Convert(request.User, request.EventDate, request.CreateDate, request.Case, request.CaseEventType, request.DocumentType, request.Details, request.ReferenceId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseEvent>
        {
            public Request([NotNull] User user, DateTime eventDate, DateTime createDate, [NotNull] Case @case, [NotNull] SuitCaseEventType caseEventType, [CanBeNull] string details = null, [CanBeNull] int? referenceId = null)
                :
                this(user, eventDate, createDate, @case, caseEventType, DocumentType.None, details, referenceId)
            {
            }

            public Request([NotNull] User user, DateTime eventDate, DateTime createDate, [NotNull] Case @case, [NotNull] SuitCaseEventType caseEventType, [NotNull] DocumentType documentType, [CanBeNull] string details = null, [CanBeNull] int? referenceId = null)
            {
                User = user;
                EventDate = eventDate;
                CreateDate = createDate;
                Case = @case;
                CaseEventType = caseEventType;
                DocumentType = documentType;
                Details = details;
                ReferenceId = referenceId;
            }

            [NotNull]
            public Case Case { get; }
            [NotNull]
            public SuitCaseEventType CaseEventType { get; }
            public DateTime CreateDate { get; }
            public DateTime EventDate { get; }
            [CanBeNull]
            public string Details { get; }
            [NotNull]
            public DocumentType DocumentType { get; }
            [CanBeNull]
            public int? ReferenceId { get; }
            [NotNull]
            public User User { get; }
        }
    }
}