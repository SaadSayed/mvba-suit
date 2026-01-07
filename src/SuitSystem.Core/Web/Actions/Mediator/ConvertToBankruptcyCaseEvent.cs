using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseEvent : RequestHandler<ConvertToBankruptcyCaseEvent.Request, BankruptcyCaseEvent>
    {
        private static BankruptcyCaseEvent Convert(User user, DateTime createDate, BankruptcyCase bankruptcyCase, BankruptcyCaseEventType bankruptcyCaseEventType, string details, int? referenceId)
        {
            return Convert(user, createDate, bankruptcyCase, bankruptcyCaseEventType, DocumentType.None, details, referenceId);
        }

        public static BankruptcyCaseEvent Convert(User user, DateTime createDate, BankruptcyCase bankruptcyCase, BankruptcyCaseEventType bankruptcyCaseEventType, DocumentType documentType, string @for, int? referenceId)
        {
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreatedBy = user,
                EventDate = createDate,
                CreateDate = createDate,
                BankruptcyCase = bankruptcyCase,
                Event = bankruptcyCaseEventType,
                Document = documentType,
                Details = @for,
                ReferenceId = referenceId
            };
            return bankruptcyCaseEvent;
        }

        protected override BankruptcyCaseEvent Handle(Request request)
        {
            if (!(request.DocumentType is null))
            {
                return Convert(request.User, request.CreateDate, request.BankruptcyCase, request.BankruptcyCaseEventType, request.DocumentType, request.For, request.ReferenceId);
            }

            return Convert(request.User, request.CreateDate, request.BankruptcyCase, request.BankruptcyCaseEventType, request.Details, request.ReferenceId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEvent>
        {
            public Request(User user, DateTime createDate, BankruptcyCase bankruptcyCase, BankruptcyCaseEventType bankruptcyCaseEventType, string details, int? referenceId)
            {
                User = user;
                CreateDate = createDate;
                BankruptcyCase = bankruptcyCase;
                BankruptcyCaseEventType = bankruptcyCaseEventType;
                Details = details;
                ReferenceId = referenceId;
            }

            public Request(User user, DateTime createDate, BankruptcyCase bankruptcyCase, BankruptcyCaseEventType bankruptcyCaseEventType, DocumentType documentType, string @for, int? referenceId)
            {
                User = user;
                CreateDate = createDate;
                BankruptcyCase = bankruptcyCase;
                BankruptcyCaseEventType = bankruptcyCaseEventType;
                DocumentType = documentType;
                For = @for;
                ReferenceId = referenceId;
            }

            public User User { get; }
            public DateTime CreateDate { get; }
            public BankruptcyCase BankruptcyCase { get; }
            public BankruptcyCaseEventType BankruptcyCaseEventType { get; }
            public DocumentType DocumentType { get; }
            public string For { get; }
            public string Details { get; }
            public int? ReferenceId { get; }
        }
    }
}