using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Domain.Validators
{
    [UsedImplicitly]
    public sealed class ValidateNullableDate : RequestHandler<ValidateNullableDate.Request, Notification>
    {
        public const int MinYear = Constants.Years.MinDateYear;

        private static Notification Validate(DateTime? dateTime, string displayFieldName)
        {
            if (dateTime?.Year < MinYear)
            {
                return Notification.ErrorFor(displayFieldName + " must be since " + MinYear);
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return Validate(request.DateTime, request.DisplayFieldName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(DateTime? dateTime, string displayFieldName)
            {
                DateTime = dateTime;
                DisplayFieldName = displayFieldName;
            }

            public DateTime? DateTime { get; }
            public string DisplayFieldName { get; }
        }
    }
}