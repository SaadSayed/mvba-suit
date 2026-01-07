using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToSettingEvent : RequestHandler<ConvertToSettingEvent.Request, SettingEvent>
    {
        public static SettingEvent Convert(User user, DateTime createDate, Setting setting, DocumentType documentType, string details = null, int? referenceId = null)
        {
            var caseEvent = new SettingEvent
            {
                CreatedBy = user,
                EventDate = createDate,
                CreateDate = createDate,
                Setting = setting,
                Event = SettingEventType.DocumentCreated,
                Document = documentType,
                Details = details,
                ReferenceId = referenceId
            };
            return caseEvent;
        }

        protected override SettingEvent Handle(Request request)
        {
            return Convert(request.User, request.CreateDate, request.Setting, request.DocumentType, request.Details, request.ReferenceId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingEvent>
        {
            public Request([NotNull] User user, DateTime createDate, [CanBeNull] Setting setting, [NotNull] DocumentType documentType, string details = null, int? referenceId = null)
            {
                User = user;
                CreateDate = createDate;
                Setting = setting;
                DocumentType = documentType;
                Details = details;
                ReferenceId = referenceId;
            }

            [NotNull]
            public User User { get; }
            public DateTime CreateDate { get; }
            [CanBeNull]
            public Setting Setting { get; }
            [NotNull]
            public DocumentType DocumentType { get; }
            public string Details { get; }
            public int? ReferenceId { get; }
        }
    }
}