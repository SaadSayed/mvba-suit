using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Helpers;
using System.Web.Mvc;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TypeScript
{
    [TestFixture, Ignore("File not used")]
    public class When_asked_to_generate_the_controller_action_permission_file : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)][Ignore("File not used")]
        public void Should_be_able_to_generate_the_file()
        {
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, "..\\SuitSystem.Ui");
            Directory.CreateDirectory(outputDir);

            var permissions = new List<ActionPermission>();
            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var controllerPermissions = GetPermissions(controller);
                permissions.AddRange(controllerPermissions);
            }

            var filePath = Path.Combine(outputDir, "action_permissions.json");
            using (var stream = File.OpenWrite(filePath))
            {
                using (var writer = new StreamWriter(stream))
                {
                    Json.Write(permissions, writer);
                    writer.Flush();
                }
            }
        }

        private static IEnumerable<ActionPermission> GetPermissions(Type controllerType)
        {
            var results = new List<ActionPermission>();
            var actions = controllerType.GetMethods();
            actions = actions.Where(x => null != x.GetCustomAttribute(typeof(AcceptVerbsAttribute))).ToArray();
            foreach (var action in actions)
            {
                var url = "/" + controllerType.Name.Replace("Controller", "") + "/" + action.Name;
                var permissionAttributes = action.GetCustomAttributes().Where(x => x is IAmPermissionAttribute).ToList();
                if (permissionAttributes.Count == 0)
                {
                    results.Add(new ActionPermission(url, ""));
                    continue;
                }

                var permissionString = permissionAttributes.Cast<IAmPermissionAttribute>().Single().GetPermissionNameForJavaScript();
                results.Add(new ActionPermission(url, permissionString));
            }

            return results;
        }
    }

    [Serializable]
    public class ActionPermission
    {
        [System.Diagnostics.DebuggerStepThrough]
        public ActionPermission(string action, string permission)
        {
            Action = action;
            Permission = permission;
        }

        public string Action { get; set; }
        public string Permission { get; set; }
    }

}