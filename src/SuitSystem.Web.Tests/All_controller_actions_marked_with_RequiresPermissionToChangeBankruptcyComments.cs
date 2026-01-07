using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class All_controller_actions_marked_with_RequiresPermissionToChangeBankruptcyComments
    {
        [Test][Retry(2)]
        public void Should_have_PathToBankruptcyCaseEventId_matching_the_action_parameter_name()
        {
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var controllerDir = Path.Combine(webDir, "Controllers");

            var errors = new StringBuilder();
            var webAssembly = typeof(SaleController).Assembly;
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

                try
                {
                    foreach (var action in GetActionsWithRequiresPermissionToChangeBankruptcyCommentsAttribute(controller))
                    {
                        var parameters = action.GetParameters();
                        if (parameters.Length == 0)
                        {
                            continue;
                        }

                        var parameterNamesInOrder = GetActionParameterNames(action, controllerFile);
                        var attributes = action.GetCustomAttributes<RequiresPermissionToChangeBankruptcyCommentsWithRedirectOnError>();
                        foreach (var attribute in attributes)
                        {
                            var pathToId = attribute.PathToBankruptcyCaseEventId;
                            var pathParts = pathToId.Split('.');
                            var parameterIndex = parameterNamesInOrder.IndexOf(pathParts[0]);
                            if (parameterIndex == -1)
                            {
                                errors.Append(controller.Name + "/" + action.Name + " - parameter name does not match " + pathToId);
                                continue;
                            }

                            if (pathParts.Length < 2)
                            {
                                continue;
                            }

                            var parameter = parameters[parameterIndex];
                            var parameterProperties = parameter.ParameterType.GetProperties().ToDictionary(x=>x.Name);
                            if (!parameterProperties.ContainsKey(pathParts[1]))
                            {
                                errors.Append(controller.Name + "/" + action.Name + " - parameter property name does not match " + pathToId);
                                continue;
                            }

                            var parameterChild = parameterProperties[pathParts[1]];
                            for (var i = 2; i < pathParts.Length; i++)
                            {
                                if (pathParts.Length < i+1)
                                {
                                    break;
                                }

                                parameterProperties = parameterChild.PropertyType.GetProperties().ToDictionary(x => x.Name);
                                if (!parameterProperties.ContainsKey(pathParts[i]))
                                {
                                    errors.Append(controller.Name + "/" + action.Name + " - parameter property names do not match " + pathToId);
                                }
                                parameterChild = parameterProperties[pathParts[i]];
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine(controller.Name + " --" + exception.Message);
                    throw;
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        private static List<string> GetActionParameterNames(MethodInfo action, string controllerFile)
        {
            var lines = File.ReadAllLines(controllerFile);
            var actionLine = lines.Single(x => x.Contains(" "+action.Name + "("));

            var start = actionLine.IndexOf(action.Name + "(", StringComparison.CurrentCulture) + (action.Name + "(").Length;
            var parameters = actionLine.Substring(start).Trim().Split(new []{'(', ',', ')'}, StringSplitOptions.RemoveEmptyEntries);
            var parameterNames = parameters.Select(x => x.Split(' ').Last()).ToList();
            return parameterNames;
        }

        private static IEnumerable<MethodInfo> GetActionsWithRequiresPermissionToChangeBankruptcyCommentsAttribute(Type type)
        {
            var actions = type.GetMethods().Where(x=>x.GetCustomAttributes<RequiresPermissionToChangeBankruptcyCommentsWithRedirectOnError>().Any()).ToList();
            return actions;
        }
    }
}