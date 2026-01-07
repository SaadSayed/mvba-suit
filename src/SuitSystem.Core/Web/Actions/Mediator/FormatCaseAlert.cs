using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class FormatCaseAlert : RequestHandler<FormatCaseAlert.Request, string>
    {
        protected override string Handle(Request request)
        {
            var caseCaseAlert = request.Alert?.Replace("\r\n", "\n").Replace('\n', ' '); // replace newline with space BUGZ: 163668
            if (request.AlertDate.HasValue)
            {
                caseCaseAlert += " (" + request.AlertDate.DisplayAs_09_23_1976() + (request.AlertUser?.Initials is null ? "" : " - " + request.AlertUser.Initials.ToUpper()) + ")";
            }

            return caseCaseAlert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(RavenSuitCase ravenSuitCase, UserCache userCache)
            {
                Alert = ravenSuitCase.CaseAlert;
                AlertDate = ravenSuitCase.CaseAlertDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
                AlertUser = ravenSuitCase.CaseAlertUserKey is null ? null : userCache.Get(ravenSuitCase.CaseAlertUserKey);
            }

            public Request(Case @case)
            {
                Alert = @case.CaseAlert;
                AlertDate = @case.CaseAlertDate;
                AlertUser = @case.CaseAlertUser;
            }

            public string Alert { get; }
            public DateTime? AlertDate { get; set; }
            public User AlertUser { get; set; }
        }
    }
}