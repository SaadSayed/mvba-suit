using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.TypeScript
{
    [TestFixture]
    public class When_asked_to_generate_subcutaneous_controller_wrappers : SubcutaneousIntegrationTestBase
    {
        private const string UseParameterTypeKey = "use-parameter-type";

        [Test][Retry(2)]
        public void Given_controller_action_parameters__Should_be_able_to_generate_wrapper_files()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // don't run this on the build box
            }

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var controllerDir = Path.Combine(webDir, "Controllers");
            var outputDir = Path.Combine(webDir, @"..\SuitSystem.Web.Tests\Subcutaneous\Wrappers\Controllers");
            Directory.CreateDirectory(outputDir);

            var errors = new StringBuilder();
            var webAssembly = typeof(SaleController).Assembly;
            var coreAssembly = typeof(AddEntryToSession).Assembly;
            var typeList = webAssembly.GetTypes().Concat(coreAssembly.GetTypes()).ToList(); // due to duplicate keys
            var wrappers = typeof(SubcutaneousAccountsControllerWrapper).Assembly.GetTypes().Where(x => x.Namespace == typeof(SubcutaneousAccountsControllerWrapper).Namespace).ToList();
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var controllerFile = Path.Combine(controllerDir, controller.Name + ".cs");
                var fileExists = File.Exists(controllerFile);
                if (!fileExists)
                {
                    Console.Error.WriteLine("Could not find file for controller " + controller.Name);
                    continue;
                }

                var controllerWrapperFile = Path.Combine(outputDir, "Subcutaneous" + controller.Name + "Wrapper.cs");
                fileExists = File.Exists(controllerWrapperFile);
                if (fileExists)
                {
                    UpdateExistingWrapperFile(wrappers, controller, controllerFile, typeList, controllerWrapperFile);
                    continue;
                }
                WriteNewWrapperFile(controller, controllerFile, typeList, controllerWrapperFile);
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        private void UpdateExistingWrapperFile(IList<Type> wrappers, Type controller, string controllerFile, IReadOnlyCollection<Type> typeList, string controllerWrapperFile)
        {
            var stringBuilder = new StringBuilder();
            var existing = File.ReadAllLines(controllerWrapperFile);
            for (var i = 0; i < existing.Length - 2; i++)
            {
                stringBuilder.AppendLine(existing[i]);
            }

            var controllerWrapperName = Path.GetFileNameWithoutExtension(controllerWrapperFile);
            var matches = wrappers.Where(x => x.Name == controllerWrapperName).ToList();
            if (matches.Count == 0)
            {
                throw new Exception("No matching Subcutaneous wrapper named " + controllerWrapperName);
            }
            var existingWrapperActions = matches.Single()
                .GetMethods()
                .ToDictionary(x=>x.Name);

            var wroteAny = false;
            var actionLookup = ReadControllerFile(controllerFile);
            foreach (var action in GetActions(controller))
            {
                if (existingWrapperActions.ContainsKey(action.Name))
                {
                    continue;
                }
                wroteAny |= TryAppendActionWrapper(controller, typeList, actionLookup, action, stringBuilder);
            }
            if (!wroteAny)
            {
                return;
            }

            stringBuilder.AppendLine(@"
    }
}");

            File.WriteAllText(controllerWrapperFile, stringBuilder.ToString());
        }
        private void WriteNewWrapperFile(Type controller, string controllerFile, IReadOnlyCollection<Type> typeList, string controllerWrapperFile)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(@"
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class " + Path.GetFileNameWithoutExtension(controllerWrapperFile)+@"
    {");

            var wroteAny = false;
            var actionLookup = ReadControllerFile(controllerFile);
            foreach (var action in GetActions(controller))
            {
                wroteAny |= TryAppendActionWrapper(controller, typeList, actionLookup, action, stringBuilder);
            }

            stringBuilder.AppendLine(@"
    }
}");

            if (!wroteAny)
            {
                return;
            }
            File.WriteAllText(controllerWrapperFile, stringBuilder.ToString());
        }

        private static bool TryAppendActionWrapper(Type controller, IReadOnlyCollection<Type> typeList, IReadOnlyDictionary<string, string> actionLookup, MethodInfo action, StringBuilder stringBuilder)
        {
            if (!actionLookup.TryGetValue(action.Name, out var typeName))
            {
                if (controller.Name == nameof(ErrorReportingController) || controller.Name == nameof(UIController))
                {
                    return false;
                }

                Console.Error.WriteLine("Controller action " + controller.Name + "." + action.Name + " not found when parsing the controller cs file");
                return false;
            }

            Type requestParentType;
            if (typeName == UseParameterTypeKey)
            {
                requestParentType = action.GetParameters()[0].ParameterType.DeclaringType;
            }
            else
            {
                var matches = typeList.Where(x => x.Name == typeName.Split('.')[0]).ToList();
                if (matches.Count == 0)
                {
                    Console.Error.WriteLine("Controller action " + controller.Name + "." + action.Name + " type " + typeName + " not found");
                    return false;
                }

                if (matches.Count > 1)
                {
                    Console.Error.WriteLine("Controller action " + controller.Name + "." + action.Name + " type " + typeName + " has multiple matches");
                    return false;
                }

                requestParentType = matches.First();
            }

            // ReSharper disable PossibleNullReferenceException
            var returnType = requestParentType.BaseType.GenericTypeArguments.Last();
            // ReSharper restore PossibleNullReferenceException
            if (returnType == typeof(RouteInfo))
            {
                return false;
            }

            var wrapperReturnValue = "result";
            var controllerReturnTypeName = returnType.Name;
            var wrapperReturnTypeName = returnType.Name;
            if (controllerReturnTypeName.EndsWith("`1")) // generic
            {
                // example: SuitSystem.Web.Models.JSON.ListModel`1[[SuitSystem.Web.Models.JSON.BankruptcyPacerNameCorrectionListItemModel, SuitSystem.Web, Version=22.6.51.626, Culture=neutral, PublicKeyToken=null]]
                var fullName = returnType.FullName;
                // ReSharper disable PossibleNullReferenceException
                var index = fullName.IndexOf("[[", StringComparison.CurrentCulture) + "[[".Length;
                // ReSharper restore PossibleNullReferenceException
                var subType = fullName.Substring(index);
                index = subType.IndexOf(',');
                subType = subType.Substring(0, index);
                var rawControllerReturnTypeName = controllerReturnTypeName;
                controllerReturnTypeName = wrapperReturnTypeName = rawControllerReturnTypeName.Replace("`1", "<" + subType + ">");
                if (rawControllerReturnTypeName == "ReactResponseModel" + "`1")
                {
                    wrapperReturnTypeName = subType;
                    wrapperReturnValue = "result.Item";
                }
                else if (rawControllerReturnTypeName == "ReactResponseListModel" + "`1")
                {
                    wrapperReturnTypeName = "IList<"+subType+">";
                    wrapperReturnValue = "result.Items";
                }
            }

            var parameters = GetParameters(action);
            if (parameters.Length > 1)
            {
                return false;
            }

            if (parameters.Length == 0)
            {
                stringBuilder.AppendLine($@"
        public static {wrapperReturnTypeName} {action.Name}()
        {{
            var result = SubcutaneousControllerTools.CallJsonAction<{controller.Name}, {controllerReturnTypeName}>(c => c.{action.Name}());
            result.VerifySuccess();
            return {wrapperReturnValue};
        }}");
                return true;
            }

            // 1 parameter
            var parameter = parameters.First().ParameterType;
            var parameterTypeName = parameter.Name;
            var parameterName = "model";
            if (parameterTypeName.EndsWith("Request"))
            {
                Debug.Assert(parameter.FullName != null, "parameter.FullName != null");
                parameterTypeName = parameter.FullName.Split('.').Last().Replace('+', '.');
                parameterName = "request";
            }
            else if (parameter == typeof(int))
            {
                parameterTypeName = "int";
                parameterName = "id";
            }
            else if (parameter == typeof(string))
            {
                parameterTypeName = "string";
                parameterName = "id";
            }
            else if (parameter == typeof(bool))
            {
                parameterTypeName = "bool";
            }

            if ((parameterTypeName.StartsWith("Create") || parameterTypeName.StartsWith("Update")) && parameterTypeName.EndsWith(".Request"))
            {
                stringBuilder.AppendLine($@"
        public static {wrapperReturnTypeName} {action.Name}({wrapperReturnTypeName} model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {{
            var {parameterName} = model.MapToRequest<{parameterTypeName}>();
            var result = SubcutaneousControllerTools.CallJsonAction<{controller.Name}, {controllerReturnTypeName}>(c => c.{action.Name}({parameterName}));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return {wrapperReturnValue};
        }}");
            }
            else
            {
                stringBuilder.AppendLine($@"
        public static {wrapperReturnTypeName} {action.Name}({parameterTypeName} {parameterName}, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {{
            var result = SubcutaneousControllerTools.CallJsonAction<{controller.Name}, {controllerReturnTypeName}>(c => c.{action.Name}({parameterName}));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return {wrapperReturnValue};
        }}");
            }

            return true;
        }

        private Dictionary<string,string> ReadControllerFile(string controllerFile)
        {
            var lines = File.ReadAllLines(controllerFile)
                .Where(x=>!x.TrimStart().StartsWith("//"))
                .Where(x=>x.Contains(nameof(JsonResult)) || x.Contains(nameof(ActionResult)) || x.Contains("_mediator.Send"))
                .ToList();
            var state = new State
            {
                Lookup = new Dictionary<string, string>(),
                Expect = ExpectActionName
            };
            foreach (var line in lines)
            {
                state.Expect(state, line);
            }

            return state.Lookup;
        }

        private class State
        {
            public string ActionName { get; set; }
            public Dictionary<string, string> Lookup { get; set; }
            public Action<State,string> Expect { get; set; }
        }

        private void ExpectActionName(State state, string line)
        {
            if (!line.Contains(nameof(JsonResult)) && !line.Contains(nameof(ActionResult)))
            {
                return;
            }

            var parts = line.Trim().Split(' ', '(');
            state.ActionName = parts[2];
            state.Expect = ExpectReturnType;
        }

        private void ExpectReturnType(State state, string line)
        {
            var index = line.IndexOf("_mediator.Send", StringComparison.CurrentCulture);
            if (index == -1)
            {
                ExpectActionName(state, line);
                return;
            }

            index += "_mediator.Send(".Length;
            var objectName = line.Substring(index).Trim();
            if (!objectName.StartsWith("new "))
            {
                state.Lookup.Add(state.ActionName, UseParameterTypeKey);
                state.Expect = ExpectActionName;
                return;
            }

            // creates a new request object
            objectName = objectName.Substring("new ".Length);
            index = objectName.IndexOfAny(new []{ '(' , '{'}); // end of Request object name
            if (index == -1)
            {
                if (!objectName.EndsWith(".Request"))
                {
                    Console.Error.WriteLine("Can't find mediator name in line: "+ line);
                }
                else
                {
                    index = objectName.Length;
                }
            }
            objectName = objectName.Substring(0, index).Trim();
            state.Lookup.Add(state.ActionName, objectName);
            state.Expect = ExpectActionName;
        }

        private static IEnumerable<MethodInfo> GetActions(Type type)
        {
            var actions = type.GetMethods().Where(x=>x.ReturnType == typeof(ActionResult) || x.ReturnType == typeof(JsonResult)).ToList();
            return actions;
        }

        private static ParameterInfo[] GetParameters(MethodInfo x)
        {
            var parameters = x.GetParameters();
            return parameters;
        }
    }
}