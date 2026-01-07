using System;
using System.Web.Mvc;

using MediatR;

using MvbaCore;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Wrappers;

using Constants = SuitSystem.Core.Web.Constants;

namespace SuitSystem.Web.Controllers
{
    public class ErrorReportingController : AuditControllerBase
    {
// ReSharper disable once InconsistentNaming
        private readonly IMicrosoftTeamsChannelNotifier _chatNotifier;
        private readonly IFogbugzNotifier _fogbugzNotifier;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ErrorReportingController(
            IMicrosoftTeamsChannelNotifier chatNotifier,
            IFogbugzNotifier fogbugzNotifier,
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _chatNotifier = chatNotifier;
            _fogbugzNotifier = fogbugzNotifier;
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Report(ErrorReport errorReport)
        {
            var isFromReact = (errorReport.Data ?? "").Contains("Build:");
            var alreadyReported = false;
            var foundErrorInfo = false;
            var errorMessage = errorReport.ErrorMessage;
            if (!(errorMessage is null))
            {
                alreadyReported = errorMessage.Contains(Core.Constants.Messages.UnexpectedErrorDevelopersNotified) ||
                                  errorMessage.Contains(Constants.Messages.RavenDbTimeout);

                // ReSharper disable once StringIndexOfIsCultureSpecific.1
                var start = errorMessage.IndexOf("Source File:");
                if (start != -1)
                {
                    var end = errorMessage.IndexOfAny(new[] { '\r', '\n' }, start);
                    if (end != -1)
                    {
                        var message = errorMessage.Substring(start, end - start);
                        errorMessage = message.Replace("<br>", Environment.NewLine).Replace("</b>", Environment.NewLine);
                        foundErrorInfo = true;
                    }
                }

                if (isFromReact)
                {
                    foundErrorInfo = true;
                }
            }

            if (!alreadyReported)
            {
                if (!EnvironmentExtensions.IsBuildServer())
                {
                    var user = _mediator.CurrentUser();
                    if (foundErrorInfo)
                    {
                        _chatNotifier.Notify(ChatChannel.AeridyAndDevCriticalErrors, user.LoginName + " had an Ajax error calling " + errorReport.Url + " -- " + errorMessage, null, NotificationSeverity.Error, EnvironmentName.Development, EnvironmentName.Production, EnvironmentName.Test);
                    }
                    else
                    {
                        _chatNotifier.Notify(ChatChannel.AeridyAndDevCriticalErrors, user.LoginName + " had an Ajax error calling " + errorReport.Url + " -- see SuitSystem.Logs for details", null, NotificationSeverity.Error, EnvironmentName.Development, EnvironmentName.Production, EnvironmentName.Test);
                    }

                    _fogbugzNotifier.Notify(errorReport.Url + " exception " + (foundErrorInfo && !errorMessage.IsNullOrEmpty(true) ? errorMessage : "(there was no ErrorMessage)"), (foundErrorInfo && !errorMessage.IsNullOrEmpty(true) ? errorMessage : "(there was no ErrorMessage)") + "\r\n\r\nData:\r\n\r\n" + (errorReport.Data ?? "(there was no Data object)\r\n\r\nRaw ErrorMessage:\r\n\r\n" + errorReport.ErrorMessage));
                }
            }

            Alert alert;
            if (isFromReact)
            {
                if (!errorReport.Data.TrimEnd().EndsWith("User Description:"))
                {
                    alert = Alert.Success("Thank you.");
                }
                else
                {
                    alert = Alert.Empty();
                }
            }
            else
            {
                alert = Alert.Failure(Core.Constants.Messages.UnexpectedErrorDevelopersNotified, 500);
            }

            return AsJson(alert);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult NotFound_Alert()
        {
            var tempData = new TempDataWrapper(TempData);
            var httpContext = new MvbaHttpContextWrapper(HttpContext);
            var alert = (Alert)tempData["alert"];
            tempData.Remove("alert");
            httpContext.Response.StatusCode = 404;
            return AsJson(alert, JsonRequestBehavior.AllowGet);
        }
    }
}