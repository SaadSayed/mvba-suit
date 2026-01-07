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
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class All_controller_actions_marked_with_RequiresPermissionToChangeSaleComments
    {
        [Test][Retry(2)]
        public void Should_have_PathToSaleCaseEventId_matching_the_action_parameter_name()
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
                    foreach (var action in GetActionsWithRequiresPermissionToChangeSaleCommentsAttribute(controller))
                    {
                        var parameters = action.GetParameters();
                        if (parameters.Length == 0)
                        {
                            continue;
                        }

                        var parameterNamesInOrder = SubcutaneousControllerTools.GetActionParameterNames(action.Name, controllerFile);
                        var attributes = action.GetCustomAttributes<RequiresPermissionToChangeSaleCommentsWithRedirectOnError>();
                        foreach (var attribute in attributes)
                        {
                            var pathToId = attribute.PathToSaleEventId;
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

        private static IEnumerable<MethodInfo> GetActionsWithRequiresPermissionToChangeSaleCommentsAttribute(Type type)
        {
            var actions = type.GetMethods().Where(x=>x.GetCustomAttributes<RequiresPermissionToChangeSaleCommentsWithRedirectOnError>().Any()).ToList();
            return actions;
        }
    }
}