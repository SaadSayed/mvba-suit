using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web.Mvc;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

using Constants = SuitSystem.Core.Web.Constants;

namespace SuitSystem.Web.Controllers
{
    [JsonNetFilter]
    [CompressResponse]
    public class MvbaControllerBase : ControllerWithUnitOfWork
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private Alert _alert;

        [DebuggerStepThrough]
        public MvbaControllerBase(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        [CanBeNull]
        public Alert Alert
        {
            protected internal set
            {
                _alert = value ?? Alert.Success("");
                TempData["alert"] = value;
            }
            get => _alert;
        }

        protected static JsonResult AsJson(object data, JsonRequestBehavior jsonRequestBehavior = JsonRequestBehavior.DenyGet)
        {
            // https://stackoverflow.com/a/12278956/102536
            return new JsonResult
            {
                Data = data,
                ContentType = null,
                ContentEncoding = null,
                JsonRequestBehavior = jsonRequestBehavior,
                MaxJsonLength = 50000000
            };
        }
        protected JsonResult AsReactJson(object data, JsonRequestBehavior jsonRequestBehavior = JsonRequestBehavior.DenyGet)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var crossOriginSetting = mediator.GetApplicationConfigurationSetting(Core.Common.Constants.ApplicationConfigurationKeys.SuitSystem.CrossOriginValues);
            if (!crossOriginSetting.IsNullOrEmpty(true))
            {
                HttpContext.Response.AddHeader("Access-Control-Allow-Credentials", "true");
                HttpContext.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Accept, Authorization");
                HttpContext.Response.AddHeader("Access-Control-Allow-Origin", crossOriginSetting);
                HttpContext.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE");
            }

            if (data is IHaveAlert haveAlert)
            {
                if (!(HttpContext?.Response is null))
                {
                     HttpContext.Response.StatusCode = haveAlert.Alert.StatusCode;
                }
            }
            
            if (data is IHaveAsyncNotifications asyncNotificationsContainer)
            {
                asyncNotificationsContainer.AsyncNotifications = mediator.GetAsyncNotificationsForCurrentUser(mediator.CurrentUser());
            }

            PopulateNullStrings(data, data.GetType().Name);

            // https://stackoverflow.com/a/12278956/102536
            return new JsonResult
            {
                Data = data,
                ContentType = null,
                ContentEncoding = null,
                JsonRequestBehavior = jsonRequestBehavior,
                MaxJsonLength = 50000000
            };
        }

        private static void PopulateNullStrings(object data, string pathForError)
        {
            var type = data.GetType();
            // ReSharper disable once PossibleNullReferenceException
            if (!type.FullName.StartsWith("SuitSystem"))
            {
                return;
            }

            var properties = type.GetProperties();
            foreach (var property in properties)
            {
                if (property.GetSetMethod() is null)
                {
                    continue;
                }
                var propertyType = property.PropertyType;

                var value = property.GetValue(data);

                if (propertyType == typeof(string))
                {
                    if (value is null)
                    {
                        // Matt wants "" instead of null for string properties
                        property.SetValue(data, "");
                        continue;
                    }

                    // no null, is it a Date?
                    if (!property.Name.Contains("Date") ||
                        property.Name == nameof(JurisdictionReactModel.AppraisalLitigationContractDate) || 
                        property.Name == nameof(JurisdictionReactModel.ContractDate) || 
                        property.Name == nameof(SuitProcessingInstructionReactModel.NumberOfDaysToPostDateLetters))
                    {
                        continue;
                    }

                    // not empty and contains a date.
#if DEBUG
                    var strValue = (string)value;
                    if (strValue.Length == 0)
                    {
                        continue;
                    }
                    if (!strValue.Contains("T")) // not ISO formatted
                    {
                        throw new Exception("Field " + pathForError + "." + property.Name + " contains '" + value + "' but should be ISO 8601 formatted using: .ToIso8601String()");
                    }
#endif

                    continue;
                }

                if (value is null)
                {
                    continue;
                }

                if (!(propertyType.GetInterface(nameof(IEnumerable)) is null))
                {
                    var list = (IEnumerable)value;
                    foreach (var item in list)
                    {
                        type = item.GetType();
                        // ReSharper disable once PossibleNullReferenceException
                        if (!type.FullName.StartsWith("SuitSystem"))
                        {
                            continue;
                        }

                        PopulateNullStrings(item, pathForError+"."+property.Name);
                    }
                }

                var builtInTypes = new[] { typeof(int), typeof(bool), typeof(char), typeof(float), typeof(double), typeof(decimal), typeof(long), typeof(short), typeof(sbyte), typeof(ulong), typeof(ushort), typeof(uint), typeof(object) };
                if (builtInTypes.Any(builtInType => propertyType.IsAssignableFrom(builtInType)))
                {
                    continue;
                }

                if (propertyType.FullName is null)
                {
                    continue;
                }
                // do it recursively
                if (propertyType.FullName.StartsWith("SuitSystem"))
                {
                    PopulateNullStrings(value, pathForError + "." + property.Name);
                    property.SetValue(data, value);
                }
            }
        }

        [DebuggerStepThrough]
        protected Alert TryCatch(Func<Alert> func, string contextForIsUnableToErrorMessage, bool updateUserLastAction=true)
        {
            try
            {
                "error-reported".TryGetBoolFromSessionStorage(false);
                var alert = func();
                Alert = alert;

                if (updateUserLastAction)
                {
                    UpdateUserLastAction(contextForIsUnableToErrorMessage);
                }
                return alert;
            }
            catch (TimeoutException timeoutException)
            {
                var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
                if (!EnvironmentExtensions.IsBuildServer())
                {
                    HttpContext.Response.StatusCode = 408;
                    aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage + " - Caught RavenDB timeout - " + timeoutException.Message, timeoutException);
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, timeoutException.Message);
                }

                return Alert.Failure(Constants.Messages.RavenDbTimeout, 500);
            }
            catch (Exception exception)
            {
                var user = IoCUtility.GetInstance<IMediator>().CurrentUser();
                if (!EnvironmentExtensions.IsBuildServer())
                {
                    if (!(HttpContext?.Response is null))
                    {
                        HttpContext.Response.StatusCode = 500;
                    }

                    aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, exception.InnerException ?? exception);
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, (exception.InnerException ?? exception).ToString());
                }

                return Alert.Failure(Core.Constants.Messages.UnexpectedErrorDevelopersNotified + (EnvironmentExtensions.IsMatch(EnvironmentName.Development) ? exception.ToString() : ""), 500);
            }
        }

        [DebuggerStepThrough]
        protected ActionResult TryCatch(Func<RouteInfo> func, string contextForIsUnableToErrorMessage)
        {
            RouteInfo routeInfo;
            var mediator = IoCUtility.GetInstance<IMediator>();
            try
            {
                "error-reported".TryGetBoolFromSessionStorage(false);
                routeInfo = func();
            }
            catch (TimeoutException timeoutException)
            {
                User user;
                try
                {
                    user = mediator.CurrentUser();
                }
                catch (ArgumentException exception)
                {
                    if (!(HttpContext is null))
                    {
                        HttpContext.Response.StatusCode = 400;
                    }

                    Alert = Alert.Failure(exception.Message, 400);
                    return new EmptyResult();
                }

                if (!EnvironmentExtensions.IsBuildServer())
                {
                    if (!(HttpContext is null))
                    {
                        HttpContext.Response.StatusCode = 408;
                    }

                    aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage + " - Caught RavenDB timeout - " + timeoutException.Message);
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, timeoutException.Message);
                }

                Alert = Alert.Failure(Constants.Messages.RavenDbTimeout);
                return new EmptyResult();
            }
            catch (Exception exception)
            {
                User user;
                try
                {
                    user = mediator.CurrentUser();
                }
                catch (ArgumentException argumentException)
                {
                    if (!(HttpContext is null))
                    {
                        HttpContext.Response.StatusCode = 400;
                    }

                    Alert = Alert.Failure(argumentException.Message);
                    return new EmptyResult();
                }

                if (!EnvironmentExtensions.IsBuildServer())
                {
                    if (!(HttpContext is null))
                    {
                        HttpContext.Response.StatusCode = 500;
                    }

                    aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, exception.InnerException ?? exception);
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, (exception.InnerException ?? exception).ToString());
                }

                Alert = Alert.Failure(Core.Constants.Messages.UnexpectedErrorDevelopersNotified + (EnvironmentExtensions.IsMatch(EnvironmentName.Development) ? exception.ToString() : ""), 500);
                return new EmptyResult();
            }

            if (routeInfo.HasMessage)
            {
                Alert = routeInfo.Alert;
            }

            if (!(routeInfo.ViewName is null) && !(routeInfo.ViewModel is null))
            {
                if (routeInfo.ViewModel is IHaveUserMenuInfo takesUserMenuInfo)
                {
                    try
                    {
                        takesUserMenuInfo.CurrentUserPermissions = mediator.CurrentUserPermissions();
                    }
                    catch (ArgumentException exception)
                    {
                        if (!(HttpContext is null))
                        {
                            HttpContext.Response.StatusCode = 400;
                        }

                        Alert = Alert.Failure(exception.Message, 400);
                        return new EmptyResult();
                    }

                    takesUserMenuInfo.CurrentUserBatches = IoCUtility.GetInstance<GetMenuModel>().ShowMenu().BatchList.Items.ToList();
                    takesUserMenuInfo.CurrentUserWorkingSetsOrderedByDisplayOrderNumber = mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
                }
            }

            if (routeInfo.IsRedirect)
            {
                if (routeInfo.IsRedirectToAction)
                {
                    return RedirectToAction(routeInfo.RedirectToActionName, routeInfo.RedirectToActionParameters);
                }

                return (RedirectResult)routeInfo.Redirect;
            }

            if (routeInfo.HasView)
            {
                return View(routeInfo.ViewName, routeInfo.ViewModel);
            }

            if (routeInfo.HasFile)
            {
                var routeInfoFile = routeInfo.File;
                {
                    if (routeInfoFile is QueuedDeleteFileResultData data)
                    {
                        return new QueuedDeleteFileResult(data);
                    }
                }
                {
                    if (routeInfoFile is QueuedDeleteMultipleFileResultData data)
                    {
                        return new QueuedDeleteMultipleFileResult(data);
                    }
                }
                {
                    if (routeInfoFile is QueuedFileResultData data)
                    {
                        return new QueuedFileResult(data);
                    }
                }
                return (FileResult)routeInfoFile;
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (!(routeInfo.Alert is null))
            {
                Alert = routeInfo.Alert;
                return new EmptyResult();
            }

            throw new ArgumentException("Do not know how to handle this routeInfo: " + JsonReaderWriter.SerializeForWebRequest(routeInfo));
        }

        [DebuggerStepThrough]
        protected T TryCatch<T>(Func<T> func, string contextForIsUnableToErrorMessage, bool updateUserLastAction=true)
            where T : IHaveAlert, new()
        {
            try
            {
                "error-reported".TryGetBoolFromSessionStorage(false);
                var result = func();
                if (typeof(IHaveAlert).IsAssignableFrom(typeof(T)))
                {
                    var haveAlert = (IHaveAlert)result;
                    // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                    if (haveAlert.Alert is null)
                    {
                        haveAlert.Alert = Alert.Success("");
                    }
                }

                if (updateUserLastAction)
                {
                    UpdateUserLastAction(contextForIsUnableToErrorMessage);
                }

                return result;
            }
            catch (TimeoutException timeoutException)
            {
                User user;
                try
                {
                    user = IoCUtility.GetInstance<IMediator>().CurrentUser();
                }
                catch (ArgumentException argumentException)
                {
                    HttpContext.Response.StatusCode = 400;
                    Alert = Alert.Failure(argumentException.Message, 400);
                    return new T
                    {
                        Alert = Alert.Failure(argumentException.Message, 400)
                    };
                }

                if (!EnvironmentExtensions.IsBuildServer())
                {
                    HttpContext.Response.StatusCode = 408;
                    if (timeoutException.Message.Contains("no Session") ||
                        timeoutException.Message.Contains("server is not responding"))
                    {
                        // ephemeral problems with sql server connection
                        aeridyAndDeveloperLogger.Warn(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage + " - Caught RavenDB timeout - " + timeoutException.Message);
                    }
                    else
                    {
                        aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage + " - Caught RavenDB timeout - " + timeoutException.Message);
                        var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                        fogbugzNotifier.Notify(user.LoginName + " is unable to " + contextForIsUnableToErrorMessage, timeoutException.Message);
                    }
                }

                Alert = Alert.Failure(Constants.Messages.RavenDbTimeout, 500);
                return new T
                {
                    Alert = Alert.Failure(Constants.Messages.RavenDbTimeout, 500)
                };
            }
            catch (Exception exception)
            {
                User user;
                try
                {
                    user = IoCUtility.GetInstance<IMediator>().CurrentUser();
                }
                catch (ArgumentException argumentException)
                {
                    HttpContext.Response.StatusCode = 400;
                    Alert = Alert.Failure(argumentException.Message, 400);
                    return new T
                    {
                        Alert = Alert.Failure(argumentException.Message, 400)
                    };
                }

                if (!EnvironmentExtensions.IsBuildServer())
                {
                    if (!(HttpContext?.Response is null))
                    {
                        HttpContext.Response.StatusCode = 500;
                    }

                    // ReSharper disable once ConstantConditionalAccessQualifier
                    var userLoginName = user?.LoginName;
                    if (userLoginName is null)
                    {
                        userLoginName = Thread.CurrentPrincipal.Identity?.Name ?? new WindowsPrincipal(WindowsIdentity.GetCurrent()).Identity.Name;
                        if (!(userLoginName is null))
                        {
                            userLoginName += " is not in the iMPACT Users list and so";
                        }
                        else
                        {
                            userLoginName = "Unknown user";
                        }
                    }

                    aeridyAndDeveloperLogger.Error(userLoginName + " is unable to " + contextForIsUnableToErrorMessage, exception.InnerException ?? exception);
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(userLoginName + " is unable to " + contextForIsUnableToErrorMessage, (exception.InnerException ?? exception).ToString());
                }

                Alert = Alert.Failure(Core.Constants.Messages.UnexpectedErrorDevelopersNotified + (EnvironmentExtensions.IsMatch(EnvironmentName.Development) ? exception.ToString() : ""), 500);
                return new T
                {
                    Alert = Alert.Failure(Core.Constants.Messages.UnexpectedErrorDevelopersNotified + (EnvironmentExtensions.IsMatch(EnvironmentName.Development) ? exception.ToString() : ""), 500)
                };
            }
        }

        private static void UpdateUserLastAction(string contextForIsUnableToErrorMessage)
        {
            try
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var user = mediator.CurrentUser();
                var userLastAction = new RavenUserLastAction
                {
                    UserKey = user.Key,
                    LastAction = contextForIsUnableToErrorMessage
                };
                mediator.SaveToRavenDb(userLastAction);
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch
            {
            }
        }

        public new RedirectToRouteResult RedirectToAction(string action, string controller)
        {
            return base.RedirectToAction(action, controller);
        }
    }
}