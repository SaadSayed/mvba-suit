using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class LogActionFilter : ActionFilterAttribute, ILogActionFilter
    {
        private const string LogActionKey = "LogAction";
        // ReSharper disable once InconsistentNaming
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private static long _globalCounter;
        private readonly DateTime _currentDateTime;
        private readonly string _fileNameDateTime;
        private readonly string _logFileDirectory;
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        public LogActionFilter(
            ISystemService systemService,
            IMediator mediator)
        {
            _currentDateTime = systemService.CurrentDateTime;
            var counter = Interlocked.Increment(ref _globalCounter);
            _mediator = mediator;
            _systemService = systemService;
            _logFileDirectory = PathUtility.SuitLogs;
            _fileNameDateTime = DateTimeToFileNamePart(_currentDateTime)
                                + "." + counter
                                ;
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var logActionResultType = LogActionResultType.GetFor(filterContext.Result);
            if (logActionResultType is null)
            {
#if RELEASE
				return;
#else
                aeridyAndDevLogger.Warn("LogActionFilter.OnActionExecuted() -- logActionResultType is null given '" + filterContext.Result + "'");
                return;
#endif
            }

            var logAction = (LogAction)filterContext.HttpContext.Items[LogActionKey];
#if RELEASE // we want this to fail hard on developer boxes, but never in production
            try
            {
#endif
                if (IsFunctionThatShouldNotBeLogged(filterContext.ActionDescriptor))
                {
                    return;
                }
                if (!(logAction is null))
                {
                    logAction.ResultModel = null;
                    var actionName = filterContext.ActionDescriptor.ActionName;
                    if (actionName != "List")
                    {
                        object outgoingData = null;
                        if (logActionResultType == LogActionResultType.JsonResult)
                        {
                            outgoingData = ((JsonResult)filterContext.Result).Data;
                        }
                        else if (logActionResultType == LogActionResultType.JsonNetResult)
                        {
                            outgoingData = ((JsonNetFilterAttribute.JsonNetResult)filterContext.Result).Data;
                        }

                        if (!(outgoingData is null))
                        {
                            var jsonReaderWriter = new JsonReaderWriter();
                            var json = jsonReaderWriter.SerializeObject(outgoingData);
#if RELEASE
                            try
#endif
                            {
                            var copyForLogging = jsonReaderWriter.DeserializeFromString(json, outgoingData.GetType());
                                DataSanitizer.RemoveLookupsAndValidation(copyForLogging);
                                logAction.ResultModel = copyForLogging;
                            }
#if RELEASE
                            catch (Exception exception)
                            {
                                aeridyAndDevLogger.Error($"LogActionFilter.OnActionExecuted() caught exception serializing result of {logAction.ControllerName}/{actionName} ", exception);
                                logAction.ResultModel = null;
                            }
#endif
                        }
                    }
                }
#if RELEASE
            }
            catch
            {
            }
#endif
            var newFilePath = GetFilePath("success_at_" + DateTimeToFileNamePart(DateTime.Now), false, filterContext.ActionDescriptor.ActionName, logAction);
            var errorFile = GetFilePath("error", false, filterContext.ActionDescriptor.ActionName, logAction);

            if (File.Exists(errorFile))
            {
                if (filterContext.Result is JsonResult result)
                {
                    var alert = result.Data as Alert;
                    if (alert is null)
                    {
                        {
                            if (result.Data is SavedModelWithStringId savedModel)
                            {
                                alert = savedModel.Alert;
                            }
                        }
                    }

                    if (!(logAction is null) && !(alert is null))
                    {
                        logAction.Alert = alert;
                        if (alert.IsError())
                        {
                            newFilePath = GetFilePath("failure_alert_at" + DateTimeToFileNamePart(DateTime.Now), false, filterContext.ActionDescriptor.ActionName, logAction);
                        }
                    }
                }

                var runner = IoCUtility.GetInstance<MoveFileTryForever>();
                runner.TryMoveFileUntilSuccessful(errorFile, newFilePath, true, () => true);
            }

            if (!(logAction is null))
            {
                try
                {
                    Repeat.Until(() =>
                    {
                        JsonReaderWriter.SerializeToFile(logAction, newFilePath);
                        return true;

                    });
                }
                catch (NullReferenceException exception)
                {
                    aeridyAndDevLogger.Error("LogActionFilter.OnActionExecuted() -- " + exception);
                    logAction.ResultModel = null;
                    JsonReaderWriter.SerializeToFile(logAction, newFilePath);
                }
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
#if DEBUG
            if (EnvironmentExtensions.IsProgrammerBox() && _globalCounter == 1)
            {
                try
                {
                    IoCUtility.AssertConfigurationIsValid();
                }
#pragma warning disable 168
                catch (Exception exception)
#pragma warning restore 168
                {
                    aeridyAndDevLogger.Error(exception.Message);
                }
            }
#endif
            var model = filterContext.ActionParameters.FirstOrDefault().Value;
            var logAction = SetLogAction(filterContext.RouteData, model, filterContext.HttpContext);

            if (filterContext.ActionParameters?.Any(x => !(x.Value is null) && x.Value.GetType() == typeof(HttpPostedFileWrapper)) == true)
            {
                var file = (HttpPostedFileWrapper)filterContext.ActionParameters.FirstOrDefault(x => x.Value.GetType() == typeof(HttpPostedFileWrapper)).Value;
                if (!(logAction is null))
                {
                    logAction.OtherInfo = new FileDetail
                    {
                        name = file.FileName,
                        type = file.ContentType,
                        size = file.ContentLength
                    };
                }
            }

            if (IsFunctionThatShouldNotBeLogged(filterContext.ActionDescriptor))
            {
                return;
            }

            var filePath = GetFilePath("error", true, filterContext.RouteData.Values["action"].ToString(), logAction);
            Repeat.Until(() =>
            {
                JsonReaderWriter.SerializeToFile(logAction, filePath);
                return true;
            });
        }

        private static bool IsFunctionThatShouldNotBeLogged(ActionDescriptor actionDescriptor)
        {
            return actionDescriptor.ControllerDescriptor.ControllerName.Replace("Controller", "") == nameof(DataloadController).Replace("Controller", "") &&
                   actionDescriptor.ActionName == nameof(DataloadController.GetHistory);
        }

        private static string DateTimeToFileNamePart(DateTime dateTime)
        {
            return Regex.Replace(dateTime.ToString("s"), "[-:]", "").Replace('T', '_')
                   + "_" + dateTime.Millisecond.ToString().PadLeft(3, '0');
        }

        private string GetFilePath(string status, bool initial, string actionName, LogAction logAction)
        {
            var loginName = GetUserLoginName();
            var controllerName = "unknown";
            if (!(logAction is null))
            {
                controllerName = logAction.ControllerName;
                if (loginName != logAction.LoginName && initial)
                {
                    aeridyAndDevLogger.Warn(Thread.CurrentPrincipal.Identity.Name + " is attempting to " + actionName + " but does not have an iMPACT login.");
                }
            }
            else
            {
                aeridyAndDevLogger.Warn("_logAction is null and " + Thread.CurrentPrincipal.Identity.Name + " is attempting to " + actionName);
            }

            var filePath = Path.Combine(_logFileDirectory, $"{_fileNameDateTime}_{loginName}_{controllerName}_{actionName}.{status}.log");
            return filePath;
        }

        private LogAction SetLogAction(RouteData routeData, [CanBeNull] object model, HttpContextBase filterContextHttpContext)
        {
            var loginName = GetUserLoginName();

            var logAction = new LogAction
            {
                LoginName = loginName,
                ActionDate = _currentDateTime.ToString("s"),
                ControllerName = routeData.Values["controller"].ToString(),
                ActionName = routeData.Values["action"].ToString()
            };
            if (!(model is null))
            {
                logAction.ModelType = model.GetType().AssemblyQualifiedName;
                logAction.Model = model;
            }
            filterContextHttpContext.Items[LogActionKey] = logAction;
            return logAction;
        }

        private string GetUserLoginName()
        {
            string userName;
            try
            {
                var user = _mediator.CurrentUser();
                userName = user.LoginName;
            }
            catch // InvalidOperationException - Invalid attempt to call IsDBNull when reader is closed.
            {
                userName = _systemService.GetLoginName(Thread.CurrentPrincipal);
            }

            return userName;
        }
    }
}