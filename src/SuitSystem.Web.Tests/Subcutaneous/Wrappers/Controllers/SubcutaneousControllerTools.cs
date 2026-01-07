using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.SessionState;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using Moq;

using MvbaCore.Services;

using NUnit.Framework;

using Raven.Client.Exceptions;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Controllers.ActionFilters;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousControllerTools
    {
        [DebuggerStepThrough]
        public static bool CurrentUserHasPermissionToCall<TController>(Expression<Func<TController, JsonResult>> expression)
        {
            var body = expression.Body;
            // ReSharper disable PossibleNullReferenceException
            var actionMethod = (MethodInfo)body.GetType().GetProperty("Method").GetGetMethod(true).Invoke(body, null);
            var customAttributes = (ReadOnlyCollection<CustomAttributeData>)actionMethod.GetType().GetProperty("CustomAttributes").GetGetMethod(true).Invoke(actionMethod, null);

            var actionFilters = GetMethodActionFilters(customAttributes);
            var permissionAttribute = actionFilters.SingleOrDefault(x => x is IAmPermissionAttribute);
            var permissionName = ((IAmPermissionAttribute)permissionAttribute)?.GetPermissionNameForJavaScript();
            if (!(permissionName is null))
            {
                var currentUserPermissions = IoCUtility.GetInstance<IMediator>().CurrentUserPermissions();
                var permissionsType = currentUserPermissions.GetType();

                var property = permissionsType.GetProperty(
                    permissionName,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
                );

                var permissionValue = property?.GetValue(currentUserPermissions);

                if (permissionValue is bool boolValue)
                {
                    return boolValue;
                }
            }

            return false;
        }

        [DebuggerStepThrough]
        public static void GrantCurrentUserPermissionToCall<TController>(Expression<Func<TController, JsonResult>> expression)
        {
            var body = expression.Body;
            // ReSharper disable PossibleNullReferenceException
            var actionMethod = (MethodInfo)body.GetType().GetProperty("Method").GetGetMethod(true).Invoke(body, null);
            var customAttributes = (ReadOnlyCollection<CustomAttributeData>)actionMethod.GetType().GetProperty("CustomAttributes").GetGetMethod(true).Invoke(actionMethod, null);

            var actionFilters = GetMethodActionFilters(customAttributes);
            var permissionAttribute = actionFilters.SingleOrDefault(x => x is IAmPermissionAttribute);
            ((IAmPermissionAttribute)permissionAttribute)?.GrantPermissionToCurrentUser();
        }

        [DebuggerStepThrough]
        public static void DenyCurrentUserPermissionToCall<TController>(Expression<Func<TController, JsonResult>> expression)
        {
            var body = expression.Body;
            // ReSharper disable PossibleNullReferenceException
            var actionMethod = (MethodInfo)body.GetType().GetProperty("Method").GetGetMethod(true).Invoke(body, null);
            var customAttributes = (ReadOnlyCollection<CustomAttributeData>)actionMethod.GetType().GetProperty("CustomAttributes").GetGetMethod(true).Invoke(actionMethod, null);

            var actionFilters = GetMethodActionFilters(customAttributes);
            var permissionAttribute = actionFilters.SingleOrDefault(x => x is IAmPermissionAttribute);
            ((IAmPermissionAttribute)permissionAttribute)?.DenyPermissionToCurrentUser();
        }
        
        [DebuggerStepThrough]
        public static TResult CallJsonAction<TController, TResult>(Expression<Func<TController, JsonResult>> expression, FileUploadInfo fileUploadInfo = null)
        where TController : Controller
        {
            var body = expression.Body;
            // ReSharper disable PossibleNullReferenceException
            var actionMethod = (MethodInfo)body.GetType().GetProperty("Method").GetGetMethod(true).Invoke(body,null);
            var customAttributes = (ReadOnlyCollection<CustomAttributeData>)actionMethod.GetType().GetProperty("CustomAttributes").GetGetMethod(true).Invoke(actionMethod, null);

            var allFilters = GetControllerActionFilters(typeof(TController)).Concat(GetMethodActionFilters(customAttributes)).ToList();
            var controller = IoCUtility.GetInstance<TController>();
            if (!(fileUploadInfo is null))
            {
                AddMockPostedFile(fileUploadInfo, controller);
            }

            var actionObjects = ResolveArgs(expression);
            var controllerActionParameters = GetActionParameters<TController>(actionMethod, actionObjects.Select(x => x.Value).ToArray());

            VerifyActionParameterMatchesTypeScript(controllerActionParameters, expression);

            var controllerContext = GetControllerContext(controller, actionName: actionMethod.Name);
            var actionExecutingContext = GetActionExecutingContext<TController>(controllerContext, actionMethod, controllerActionParameters);
            foreach (var af in allFilters)
            {
                af.OnActionExecuting(actionExecutingContext);
                if (!(actionExecutingContext.Result is null))
                {
                    // If an early result is set, you must call OnActionExecuted on the filters 
                    // that have already run before exiting!

                    // Find the index of the filter that set the result
                    var canceledAtIndex = allFilters.IndexOf(af);

                    // Execute OnActionExecuted in reverse order for filters that already ran
                    for (var i = canceledAtIndex; i >= 0; i--)
                    {
                        allFilters[i].OnActionExecuted(
                            new ActionExecutedContext(controllerContext,
                                actionExecutingContext.ActionDescriptor,
                                true, // Set Canceled = true
                                null));
                    }

                    if (actionExecutingContext.Result is RedirectToRouteResult redirect)
                    {
                        Assert.Fail("Action is redirecting the user: " + redirect.RouteValues.First().Value);
                    }

                    if (actionExecutingContext.Result is JsonResult earlyJsonResult)
                    {
                        if (earlyJsonResult.Data is Alert alert)
                        {
                            if (alert.IsError() && alert.Text.Contains(" permission to "))
                            {
                                if (earlyJsonResult.JsonRequestBehavior != JsonRequestBehavior.AllowGet)
                                {
                                    Assert.Fail("Must set JsonRequestBehavior = JsonRequestBehavior.AllowGet for the user to see the message");
                                }
                                throw new ActionReturnedPermissionAlert(alert.Text);
                            }
                            Assert.Fail("Action failed with alert: " + alert.Text);
                        }
                    }

                    if (actionExecutingContext.Result is HttpStatusCodeResult codeResult)
                    {
                        if (codeResult.StatusCode == (int)HttpStatusCode.BadRequest)
                        {
                            throw new BadRequestException();
                        }
                    }
                    Assert.Fail(actionExecutingContext.Result.ToString());
                }
            }
           
            // ReSharper restore PossibleNullReferenceException
            var action = expression.Compile();
            var jsonResult = action(controller);

            var actionExecutedContext = GetActionExecutedContext<TController>(controllerContext, actionMethod);
            actionExecutedContext.Result = jsonResult;

            // Execute OnActionExecuted (REVERSE Order: Method then Controller)
            // Iterate the combined list backward to respect the execution pipeline:
            // Last filter executed OnActionExecuting is the first to execute OnActionExecuted.
            for (var i = allFilters.Count - 1; i >= 0; i--)
            {
                var af = allFilters[i];
                af.OnActionExecuted(actionExecutedContext);
            }

            // really slow and not useful because it uses UnitOfWorkFake
            // var method = controller.GetType().GetMethod("OnActionExecuted", BindingFlags.Instance | BindingFlags.NonPublic);
            //
            // // Invoke the method, passing the controller instance and the context as arguments
            // method?.Invoke(controller, new object[] { actionExecutedContext });

            Subcutaneous.ProcessMessages();
            // var serialized = JsonReaderWriter.SerializeForWebRequest(jsonResult.Data);
            // VerifyActionResultMatchesTypeScript<TController, TResult>(expression, serialized);
            var jsonResultData = (TResult)jsonResult.Data;
            return jsonResultData;
        }

        [DebuggerStepThrough]
        private static IEnumerable<IActionFilter> GetControllerActionFilters(Type type)
        {
            // Check for null to prevent a NullReferenceException
            if (type is null)
            {
                return new List<IActionFilter>();
            }

            // 1. Use Reflection to get all custom attributes applied to the controller Type.
            // 2. Filter these attributes to find those that inherit from ActionFilterAttribute 
            //    and also implement the IActionFilter interface.
            // 3. Cast the resulting attributes to IActionFilter.
            // 4. Return the result as a list.

            IList<IActionFilter> controllerFilters = type
                .GetCustomAttributes(true) // 'true' includes inherited attributes
                .OfType<ActionFilterAttribute>() // Finds all attributes derived from ActionFilterAttribute
                .OfType<IActionFilter>() // Ensures it implements the IActionFilter interface
                .ToList();

            return controllerFilters;
        }

        private static void AddMockPostedFile(FileUploadInfo fileUploadInfo, ControllerBase controller)
        {
            var mockFile = new Mock<HttpPostedFileBase>();
            mockFile.Setup(f => f.FileName).Returns(fileUploadInfo.FileName);
            var fileExtension = Path.GetExtension(fileUploadInfo.FileName);
            var reportOutputType = ReportOutputType.GetFor(fileExtension);
            var mimeType = reportOutputType?.MimeType;
            if (mimeType is null)
            {
                if (fileExtension == ".pdf")
                {
                    mimeType = "application/pdf";
                }
            }
            mockFile.Setup(f => f.ContentType).Returns(mimeType);

            var fileText = IoCUtility.GetInstance<IFileSystemService>().ReadAllText(fileUploadInfo.FileName, Encoding.UTF8);
            mockFile.Setup(f => f.ContentLength).Returns(fileText.Length);

            mockFile.Setup(f => f.InputStream).Returns(new MemoryStream(Encoding.UTF8.GetBytes(fileText)));

            var mockFileCollection = new Mock<HttpFileCollectionBase>();
            mockFileCollection.Setup(f => f.AllKeys).Returns(new[] { "file"});
            mockFileCollection.Setup(f => f["file"]).Returns(mockFile.Object);
            mockFileCollection.Setup(f => f[0]).Returns(mockFile.Object);

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Files).Returns(mockFileCollection.Object);
            var form = new NameValueCollection
            {
                [fileUploadInfo.Id.Key] = fileUploadInfo.Id.Value,
                [nameof(fileUploadInfo.FileDescription)] = fileUploadInfo.FileDescription,
                [nameof(fileUploadInfo.IsPublic)] = fileUploadInfo.IsPublic.ToString(),
                [nameof(fileUploadInfo.IsStamped)] = fileUploadInfo.IsStamped.ToString(),
                [nameof(fileUploadInfo.FileTypeId)] = fileUploadInfo.FileTypeId
            };
            mockRequest.Setup(r => r.Form).Returns(form);

            var mockContext = new Mock<HttpContextBase>();
            mockContext.Setup(c => c.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext(mockContext.Object, new RouteData(), controller);

        }

        [DebuggerStepThrough]
        private static void VerifyActionParameterMatchesTypeScript<TController>(Dictionary<string, object> controllerActionParameters, Expression<Func<TController, JsonResult>> expression)
            where TController : ControllerBase
        {
            if (!controllerActionParameters.Any())
            {
                return;
            }

            if (controllerActionParameters.Count > 1)
            {
                return; // none of ours have more than 1
            }

            var parameter = controllerActionParameters.First().Value;
            if (parameter is null)
            {
                return;
            }
            var parameterType = parameter.GetType();
            Debug.Assert(parameterType.Namespace != null, "parameterType.Namespace != null");
            if (!parameterType.Namespace.StartsWith("SuitSystem"))
            {
                return; // only our objects are marked
            }

            var isMarkedForExport = parameterType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any();
            if (!isMarkedForExport)
            {
                return; // not marked
            }

            // var jsonResultData = JsonReaderWriter.SerializeForWebRequest(parameter);
            // var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            // if (!Directory.Exists(webDir))
            // {
            //     return;
            // }
            // var uiDir = Path.Combine(webDir, "..\\SuitSystem.Ui");
            // if (!Directory.Exists(uiDir))
            // {
            //     return;
            // }
            // var typeScriptDir = Path.Combine(uiDir, @"src\TypeScript");
            // if (!Directory.Exists(typeScriptDir))
            // {
            //     return;
            // }

            // var methodName = Reflection.GetMethodName(expression);
            // var controllerName = typeof(TController).Name;
            // var fileName = controllerName + "." + methodName + ".request.ts";
            // var properties = ParseTypeScriptInterfaceProperties(typeScriptDir, fileName);
            // var objectData = ParseJsonObjectData(jsonResultData);
            // ValidateJsonObject(objectData, properties, fileName);
        }

        // private static void VerifyActionResultMatchesTypeScript<TController, TResult>(Expression<Func<TController, JsonResult>> expression, string jsonResultData)
        //     where TController : ControllerBase
        // {
        //     var responseType = typeof(TResult);
        //     Debug.Assert(responseType.Namespace != null, "responseType.Namespace != null");
        //     if (!responseType.Namespace.StartsWith("SuitSystem"))
        //     {
        //         return; // only our objects are marked
        //     }
        //
        //     var isMarkedForExport = responseType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any();
        //     if (!isMarkedForExport)
        //     {
        //         return; // not marked
        //     }
        //
        //     var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
        //     if (!Directory.Exists(webDir))
        //     {
        //         return;
        //     }
        //     var uiDir = Path.Combine(webDir, "..\\SuitSystem.Ui");
        //     if (!Directory.Exists(uiDir))
        //     {
        //         return;
        //     }
        //     var typeScriptDir = Path.Combine(uiDir, @"src\TypeScript");
        //     if (!Directory.Exists(typeScriptDir))
        //     {
        //         return;
        //     }
        //
        //     // disabled until Matt checks in his React changes after the next branch
        //     var actionName = Reflection.GetMethodName(expression);
        //     var controllerName = typeof(TController).Name;
        //     var controllerDir = Path.Combine(webDir, "Controllers");
        //
        //     var controllerFile = Path.Combine(controllerDir, controllerName + ".cs");
        //     var fileExists = File.Exists(controllerFile);
        //     if (!fileExists)
        //     {
        //         Assert.Fail("Could not find file for controller " + controllerName);
        //     }
        //     var actionLookup = new ControllerFileReader().ReadControllerFile(controllerFile);
        //     var actions = When_asked_to_generate_TypeScript_files_for_controller_action_objects.GetSingleParameterActions(typeof(TController));
        //
        //     if (When_asked_to_generate_TypeScript_files_for_controller_action_objects.KeepActionsWhereRequestObjectIsMarkedExportTsInterface(actions, typeof(TController), actionLookup, new[] { typeof(TController) })
        //         .All(x => x.Action.Name != actionName))
        //     {
        //         return;
        //     }
        //
        //     // var fileName = controllerName + "." + actionName + ".response.ts";
        //     // var properties = ParseTypeScriptInterfaceProperties(typeScriptDir, fileName);
        //     // var objectData = ParseJsonObjectData(jsonResultData);
        //     // ValidateJsonObject(objectData, properties, fileName);
        // }

        public static IDictionary<string, List<string>> ParseJsonObjectData(string jsonResultData)
        {
            var regex = new Regex("\"(?<name>[^\"]+)\"\\s*:\\s*(?<value>\"[^\"]*\"|\\w+)");
            var prefixRegex = new Regex("\"(?<prefix>[^\"]+)\"\\s*:\\s*\\{");
            var lines = jsonResultData.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var tokens = new List<JsonContentToken>();
            foreach (var line in lines.Skip(1))
            {
                var text = line.TrimStart();
                if (text.StartsWith("\"$type\""))
                {
                    continue;
                }

                if (line.EndsWith("{"))
                {
                    var match2 = prefixRegex.Match(text);
                    var prefix2 = match2.Groups["prefix"].Value;
                    tokens.Add(new JsonContentToken { Type = prefix2.Length > 0 ? JsonContentTokenType.NamedObjectStart : JsonContentTokenType.ArrayObjectStart, Label = prefix2 });
                    continue;
                }

                if (tokens.Count > 0)
                {
                    var previousToken = tokens.Last();
                    if (previousToken.Type == JsonContentTokenType.ArrayObjectEndExpectMore)
                    {
                        // last token ended with "}," which could be followed by "{" in an array, otherwise a label
                        // this token doesn't end with "{" so last token type should be changed
                        previousToken.Type = JsonContentTokenType.ObjectEnd;
                    }
                }

                if (line.EndsWith("}"))
                {
                    tokens.Add(new JsonContentToken{Type = JsonContentTokenType.ObjectEnd});
                    continue;
                }

                if (line.EndsWith("},"))
                {
                    tokens.Add(new JsonContentToken{Type = JsonContentTokenType.ArrayObjectEndExpectMore});
                    continue;
                }

                if (line.EndsWith("[]"))
                {
                    tokens.Add(new JsonContentToken{Type = JsonContentTokenType.EmptyArray});
                    continue;
                }

                if (line.EndsWith("["))
                {
                    tokens.Add(new JsonContentToken{Type = JsonContentTokenType.ArrayStart});
                    continue;
                }

                if (line.EndsWith("]"))
                {
                    tokens.Add(new JsonContentToken { Type = JsonContentTokenType.ArrayEnd });
                    continue;
                }
                var match = regex.Match(text);
                if (!match.Success)
                {
                    continue;
                }

                var name = match.Groups["name"].Value;

                var value = match.Groups["value"].Value;

                tokens.Add(new JsonContentToken{Type = JsonContentTokenType.LabelAndValue, Label = name, Value = value});
            }

            var properties = new Dictionary<string, List<string>>();
            ConvertTokensToProperties(tokens, properties, 0, "");
            return properties;

        }

        private static int ConvertTokensToProperties(IList<JsonContentToken> tokens, IDictionary<string, List<string>> properties, int startIndex, string prefix)
        {
            var prefixes = new List<string>();
            if (prefix.Length > 0)
            {
                prefixes.Add(prefix);
            }

            for (var index = startIndex; index < tokens.Count; index++)
            {
                var token = tokens[index];
                if (token.Type == JsonContentTokenType.ArrayEnd)
                {
                    return index;
                }
                if (token.Type == JsonContentTokenType.NamedObjectStart)
                {
                    prefixes.Add(token.Label);
                    continue;
                }

                if (token.Type == JsonContentTokenType.ObjectEnd)
                {
                    if (prefixes.Any())
                    {
                        prefixes.RemoveAt(prefixes.Count - 1);
                    }

                    continue;
                }

                if (token.Type == JsonContentTokenType.ArrayStart)
                {
                    var label = prefixes.Count > 0 ? prefixes.Join(".") : "";
                    if (!properties.TryGetValue(label, out var list))
                    {
                        list = new List<string>();
                        properties.Add(label, list);
                    }

                    list.Add("[...]");
                    index = ConvertTokensToProperties(tokens, properties, index + 1, label);
                    continue;
                }

                if (token.Type == JsonContentTokenType.EmptyArray)
                {
                    var label = prefixes.Count > 0 ? prefixes.Join(".") : "";
                    if (!properties.TryGetValue(label, out var list))
                    {
                        list = new List<string>();
                        properties.Add(label, list);
                    }

                    list.Add("[]");

                    continue;
                }

                if (token.Type == JsonContentTokenType.LabelAndValue)
                {
                    var label = (prefixes.Count > 0 ? prefixes.Join(".") + "." : "") + token.Label;
                    if (!properties.TryGetValue(label, out var list))
                    {
                        list = new List<string>();
                        properties.Add(label, list);
                    }

                    list.Add(token.Value);
                }
            }

            return tokens.Count;
        }


        // private static void ValidateJsonObject(IDictionary<string, List<string>> jsonObject, IEnumerable<InterfaceProperty> properties, string fileName)
        // {
        //     var propertyLookup = properties.ToDictionary(x => x.Name, x => x);
        //     foreach (var kvp in jsonObject)
        //     {
        //         var name = kvp.Key;
        //         if (!propertyLookup.TryGetValue(name, out var typescriptInterface))
        //         {
        //             if (name.Contains("."))
        //             {
        //                 // for example the object has a list of PropertyType but that list is empty in the incoming json, so not an error
        //                 continue;
        //             }
        //             throw new TypeScriptPropertyConstraintException("in file "+ fileName+" property " + name + " is missing from TypeScript interface.");
        //         }
        //
        //         var values = kvp.Value;
        //         if (values.Any(x => x == "null") && !typescriptInterface.AllowNull)
        //         {
        //             throw new TypeScriptPropertyConstraintException("in file " + fileName + " null is not allowed for property " + name);
        //         }
        //     }
        // }

        // private static IEnumerable<InterfaceProperty> ParseTypeScriptInterfaceProperties(string typeScriptDir, string fileName, string prefix = "", List<InterfaceProperty> properties=null)
        // {
        //     var tsFilePath = Path.Combine(typeScriptDir, fileName);
        //     var fileExists = File.Exists(tsFilePath);
        //     Assert.IsTrue(fileExists, "file: " + tsFilePath + " does not exist.");
        //     var tsFileContents = File.ReadAllLines(tsFilePath);
        //     var regex = new Regex(@"\b(?<name>\w+)\s*?:\s*?(?<type>\w+)(\?)?");
        //     var baseTypes = new[] { "string", "int", "double", "float", "boolean", "Date", "number" };
        //
        //     if (prefix.Length > 0)
        //     {
        //         prefix += ".";
        //     }
        //
        //     if (properties is null)
        //     {
        //         properties = new List<InterfaceProperty>();
        //     }
        //
        //     foreach (var line in tsFileContents)
        //     {
        //         if (line.TrimStart().StartsWith("readonly "))
        //         {
        //             continue;
        //         }
        //
        //         if (line.Contains(" extends "))
        //         {
        //             var parts = line.TrimEnd(' ', '{').Split(' ');
        //             var className = parts.Last().Split('<').First();
        //             ParseTypeScriptInterfaceProperties(typeScriptDir, className+".ts", prefix, properties);
        //         }
        //         var matches = regex.Matches(line);
        //         if (matches.Count == 0)
        //         {
        //             continue;
        //         }
        //         foreach (Match match in matches)
        //         {
        //             var name = match.Groups["name"].Value;
        //             var type = match.Groups["type"].Value;
        //             var allowNull = match.Value.Contains("?") || line.Contains("| null");
        //
        //             var interfaceProperty = new InterfaceProperty
        //             {
        //                 Name = prefix + name,
        //                 Type = type,
        //                 AllowNull = allowNull
        //             };
        //             if (!baseTypes.Contains(interfaceProperty.Type) && interfaceProperty.Type != "T")
        //             {
        //                 ParseTypeScriptInterfaceProperties(typeScriptDir, type+".ts", interfaceProperty.Name, properties);
        //             }
        //             properties.Add(interfaceProperty);
        //         }
        //     }
        //
        //     return properties;
        // }

        // private class InterfaceProperty
        // {
        //     public string Type { get; set; }
        //     public bool AllowNull { get; set; }
        //     public string Name { get; set; }
        // }

        [DebuggerStepThrough]
        private static IEnumerable<KeyValuePair<Type, object>> ResolveArgs<T>(Expression<Func<T, JsonResult>> expression)
        {
            var body = (MethodCallExpression)expression.Body;
            var values = new List<KeyValuePair<Type, object>>();

            foreach (var argument in body.Arguments)
            {
                var exp = ResolveMemberExpression(argument);
                var type = argument.Type;

                var value = GetValue(exp);

                values.Add(new KeyValuePair<Type, object>(type, value));
            }

            return values.ToArray();
        }

        [DebuggerStepThrough]
        private static MemberExpression ResolveMemberExpression(Expression expression)
        {

            if (expression is MemberExpression memberExpression)
            {
                return memberExpression;
            }

            if (expression is UnaryExpression unaryExpression)
            {
                // if casting is involved, Expression is not x => x.FieldName but x => Convert(x.Fieldname)
                return (MemberExpression)unaryExpression.Operand;
            }

            throw new NotSupportedException(expression.ToString());
        }

        [DebuggerStepThrough]
        private static object GetValue(MemberExpression exp)
        {
            // expression is ConstantExpression or FieldExpression
            if (exp.Expression is ConstantExpression constantExpression)
            {
                return (constantExpression.Value)
                    .GetType()
                    .GetField(exp.Member.Name)
                    .GetValue(constantExpression.Value);
            }

            if (exp.Expression is MemberExpression expression)
            {
                return GetValue(expression);
            }

            throw new NotImplementedException();
        }

        [DebuggerStepThrough]
        private static IEnumerable<IActionFilter> GetMethodActionFilters(IEnumerable<CustomAttributeData> customAttributes)
        {
            var actionFilters = new List<IActionFilter>();
            foreach (var a in customAttributes
                         .Where(x => x.AttributeType != typeof(DoesNotWriteToSqlServer))
                         .Where(x => typeof(IActionFilter).IsAssignableFrom(x.AttributeType)))
            {
                var argValues = a.ConstructorArguments.Select(x => x.Value).ToList();
                var @params = argValues.Cast<object>().ToArray();
                var attr = (IActionFilter)Activator.CreateInstance(a.AttributeType, @params);
                actionFilters.Add(attr);
            }

            return actionFilters;
        }

        [DebuggerStepThrough]
        private static ActionExecutingContext GetActionExecutingContext<TController>(ControllerContext controllerContext, MethodInfo actionMethod, IDictionary<string, object> actionParameters)
        where TController: ControllerBase
        {
            var actionExecutingContext = new ActionExecutingContext(controllerContext,
                new ReflectedActionDescriptor(actionMethod, actionMethod.Name, new ReflectedControllerDescriptor(typeof(TController))), 
                actionParameters);
            return actionExecutingContext;
        }

        [DebuggerStepThrough]
        private static ActionExecutedContext GetActionExecutedContext<TController>(ControllerContext controllerContext, MethodInfo actionMethod)
            where TController : ControllerBase
        {
            var actionExecutingContext = new ActionExecutedContext(controllerContext,
                new ReflectedActionDescriptor(actionMethod, actionMethod.Name, new ReflectedControllerDescriptor(typeof(TController))),
                false,
                null);
            return actionExecutingContext;
        }

        [DebuggerStepThrough]
        private static Dictionary<string, object> GetActionParameters<TController>(MethodInfo methodInfo, params object[] parameterValues)
        {
            var parameters = methodInfo.GetParameters();
            var actionParameters = new Dictionary<string, object>();
            for (var i = 0; i < parameters.Length; i++)
            {
                actionParameters[parameters[i].Name] = parameterValues[i];
            }

            return actionParameters;
        }

        [DebuggerStepThrough]
        public static List<string> GetActionParameterNames(string actionName, string controllerFile)
        {
            var lines = File.ReadAllLines(controllerFile);
            var actionLine = lines.Single(x => x.Contains(" " + actionName + "("));

            var start = actionLine.IndexOf(actionName + "(", StringComparison.CurrentCulture) + (actionName + "(").Length;
            var parameters = actionLine.Substring(start).Trim().Split(new[] { '(', ',', ')' }, StringSplitOptions.RemoveEmptyEntries);
            var parameterNames = parameters.Select(x => x.Split(' ').Last()).ToList();
            return parameterNames;
        }

        [DebuggerStepThrough]
        private static ControllerContext GetControllerContext<TController>(TController controller, string actionName)
            where TController : ControllerBase
        {
            var routeData = new RouteData();

            var controllerName = typeof(TController).Name.Replace("Controller", "");

            routeData.Values["controller"] = controllerName;

            // Set a default action name or use one passed in
            routeData.Values["action"] = actionName;

            // 4. Create the ControllerContext using the populated RouteData
            var controllerContext = new ControllerContext(
                new HttpContextWrapper(FakeHttpContext("http://localhost:8060")),
                routeData, // Use the populated RouteData
                controller);

            return controllerContext;
        }

        [DebuggerStepThrough]
        public static HttpContext FakeHttpContext(string url)
        {
            var uri = new Uri(url);
            var httpRequest = new HttpRequest(string.Empty, uri.ToString(),
                uri.Query.TrimStart('?'));
            var stringWriter = new StringWriter();
            var httpResponse = new HttpResponse(stringWriter);
            var httpContext= new HttpContext(httpRequest, httpResponse);

            var sessionContainer = new HttpSessionStateContainer("id",
                new SessionStateItemCollection(),
                new HttpStaticObjectsCollection(),
                10, true, HttpCookieMode.AutoDetect,
                SessionStateMode.InProc, false);

            SessionStateUtility.AddHttpSessionStateToContext(
                httpContext, sessionContainer);

            return httpContext;
        }

        private class JsonContentToken
        {
            public JsonContentTokenType Type { get; set; }
            public string Label { get; set; }
            public string Value { get; set; }
        }

        public enum JsonContentTokenType
        {
            LabelAndValue,
            NamedObjectStart,
            ArrayObjectStart,
            ArrayObjectEndExpectMore,
            ObjectEnd,
            EmptyArray,
            ArrayStart,
            ArrayEnd
        }
    }


    public class FileUploadInfo
    {
        public string FileName;
        public string FileDescription;
        public string FileTypeId;
        public bool IsPublic;
        public bool IsStamped;
        public KeyValuePair<string, string> Id; // i.e. "WorkOrderId" = "K37MLV"  or  "Key" = "K37MLV"
    }

    public class TypeScriptPropertyConstraintException : Exception
    {
        public TypeScriptPropertyConstraintException(string message) : base(message)
        {
        }
    }

    [UsedImplicitly]
    public class SubcutaneousControllerToolsTests
    {
        [TestFixture]
        public class When_asked_to_ParseJsonObjectData
        {
            [Test][Retry(2)]
            public void Given_input_containing_nested_objects__should_parse_correctly()
            {
                const string input = @"{
  ""$type"": ""SuitSystem.Core.Web.Actions.Reference.CreateClerk+Request, SuitSystem.Core"",
  ""Address"": {
    ""$type"": ""SuitSystem.Core.Web.Models.JSON.ReactUsAddressModel, SuitSystem.Core"",
    ""CareOf"": null,
    ""City"": """",
    ""StateIdentifier"": """",
    ""Street"": """",
    ""ZipCode"": """",
    ""ZipPlus"": """"
  },
  ""ClerkTypeIdentifier"": null,
  ""CountyIdentifier"": null,
  ""CourtesyTitleTypeIdentifier"": null,
  ""Fax"": {
    ""$type"": ""SuitSystem.Core.Web.Models.JSON.ReactPhoneModel, SuitSystem.Core"",
    ""Extension"": null,
    ""Number"": """"
  },
  ""Phone"": {
    ""$type"": ""SuitSystem.Core.Web.Models.JSON.ReactPhoneModel, SuitSystem.Core"",
    ""Extension"": null,
    ""Number"": """"
  },
  ""Name"": null
}";
                var result = SubcutaneousControllerTools.ParseJsonObjectData(input);
                result.Count.ShouldBeEqualTo(14);
            }

            [Test][Retry(2)]
            public void Given_input_containing_object_that_has_a_property_after_an_array__should_parse_correctly()
            {
                const string input = @"{
  ""DefaultBatch"": {
    ""$type"": ""SuitSystem.Core.Web.Models.JSON.RadioButtonListModel, SuitSystem.Core"",
    ""UseId"": null,
    ""Values"": {
      ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.KeyValue, SuitSystem.Core]], mscorlib"",
      ""$values"": [
        {
          ""$type"": ""SuitSystem.Core.Models.KeyValue, SuitSystem.Core"",
          ""Disabled"": false
        }
      ]
    },
    ""Alert"": null
    }
}";
                var result = SubcutaneousControllerTools.ParseJsonObjectData(input);
                result.Count.ShouldBeEqualTo(4);

                result.ContainsKey("DefaultBatch.UseId").ShouldBeTrue();
                result.ContainsKey("DefaultBatch.Values").ShouldBeTrue();
                result.ContainsKey("DefaultBatch.Values.Disabled").ShouldBeTrue();
                result.ContainsKey("DefaultBatch.Alert").ShouldBeTrue();
            }
        }

    }
}