using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Tests.TypeScript
{
    [TestFixture]
    public class When_asked_to_check_TypeScript_attributes : SubcutaneousIntegrationTestBase
    {
        private const string SuitsystemUiSrcTypescript = "..\\SuitSystem.Ui\\src\\TypeScript";

        [Test][Retry(2)]
        public void Controller_actions_that_have_Requests_marked_with_ExportTsInterface_should_use_AsReactJson()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);
            var controllerDir = Path.Combine(webDir, "Controllers");

            var errors = new StringBuilder();
            var webAssembly = typeof(SaleController).Assembly;
            var coreAssembly = typeof(AddEntryToSession).Assembly;
            var typeList = webAssembly.GetTypes().Concat(coreAssembly.GetTypes()).ToList(); // due to duplicate keys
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

                var actionLookup = new ControllerFileReader().ReadControllerFile(controllerFile);
                var actions = When_asked_to_generate_TypeScript_files_for_controller_action_objects.GetActions(controller);
                foreach (var detail in When_asked_to_generate_TypeScript_files_for_controller_action_objects.KeepActionsWhereRequestObjectIsMarkedExportTsInterface(actions, controller, actionLookup, typeList))
                {
                    if (!actionLookup.TryGetValue(detail.Action.Name, out var actionInfo))
                    {
                        continue;
                    }

                    if (actionInfo.JsonReturnName == "AsReactJson") // nameof(MvbaControllerBase.AsReactJson))
                    {
                        continue;
                    }

                    if (detail.ResponseType.Name == nameof(RouteInfo))
                    {
                        continue; // files, redirects, etc
                    }

                    errors.AppendLine(controller.Name + "." + detail.Action.Name + " - should use AsReactJson()");
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Controller_actions_that_use_AsReactJson_should_have_Requests_marked_with_ExportTsInterface()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);
            var controllerDir = Path.Combine(webDir, "Controllers");

            var errors = new StringBuilder();
            var webAssembly = typeof(SaleController).Assembly;
            var coreAssembly = typeof(AddEntryToSession).Assembly;
            var typeList = webAssembly.GetTypes().Concat(coreAssembly.GetTypes()).ToList(); // due to duplicate keys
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

                var actionLookup = new ControllerFileReader().ReadControllerFile(controllerFile);
                var actions = When_asked_to_generate_TypeScript_files_for_controller_action_objects.GetActions(controller);
                foreach (var detail in When_asked_to_generate_TypeScript_files_for_controller_action_objects.GetActionDetails(actions, controller, actionLookup, typeList))
                {
                    if (!actionLookup.TryGetValue(detail.Action.Name, out var actionInfo))
                    {
                        continue;
                    }

                    if (actionInfo.JsonReturnName != "AsReactJson")
                    {
                        continue;
                    }

                    if ((detail.RequestType is null || detail.RequestType.GetCustomAttributes(typeof(ExportTsInterfaceAttribute), false).Any()) &&
                        detail.ResponseType.GetCustomAttributes(typeof(ExportTsInterfaceAttribute), false).Any())
                    {
                        continue;
                    }

                    errors.AppendLine(controller.Name + "." + detail.Action.Name + " - should use AsReactJson() but the Request/Response objects aren't marked with ExportTsInterface");
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Should_add_ExportTsInterface_attribute_to_classes_that_have_a_TypeScript_file()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            var errors = new StringBuilder();

            ReportFilesThatShouldContainInterfaceDefinitions(outputDir, errors);

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        private static void ReportFilesThatShouldContainInterfaceDefinitions(string outputDir, StringBuilder errors)
        {
            var files = Directory.GetFiles(outputDir, "*.ts");
            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file).Where(x => x.Contains("export class")).ToList();
                if (!lines.Any())
                {
                    continue;
                }

                var parts = lines.Single().Split(' ');
                var className = parts[2];
                if (className == nameof(ActionResult) ||
                    className == nameof(EnterprisePropertyAccount) ||
                    className == nameof(Notification) ||
                    className == nameof(NotificationBase) ||
                    className == nameof(NotificationMessage) ||
                    className == nameof(StringBuilder))
                {
                    continue;
                }

                errors.AppendLine("class " + className + " in file " + Path.GetFileName(file) + " should be marked with [" + nameof(ExportTsInterfaceAttribute).Replace("Attribute", "") + "]");
            }
        }

        [Test][Retry(2)]
        public void Should_remove_ExportTsInterface_attribute_from_classes_that_do_not_have_a_matching_TypeScript_file()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            var errors = new StringBuilder();

            ReportFilesThatShouldNotContainInterfaceDefinitions(outputDir, errors);

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }


        private static void ReportFilesThatShouldNotContainInterfaceDefinitions(string outputDir, StringBuilder errors)
        {
            var classNameLookup = new HashSet<string>();
            var files = Directory.GetFiles(outputDir, "*.ts");
            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file).Where(x => x.Contains("export interface")).ToList();
                if (!lines.Any())
                {
                    continue;
                }

                var parts = lines.Single().Split(' ');
                var className = parts[2];
                if (className == nameof(ActionResult) ||
                    className == nameof(EnterprisePropertyAccount) ||
                    className == nameof(Notification) ||
                    className == nameof(NotificationBase) ||
                    className == nameof(NotificationMessage) ||
                    className == nameof(StringBuilder))
                {
                    continue;
                }

                var idx = className.IndexOf('<');
                if (idx != -1)
                {
                    className = className.Substring(0, idx) + "<T>";
                }

                classNameLookup.Add(className);
            }

            // find types that are marked that shouldn't be
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (type.GetCustomAttributes(typeof(ExportTsInterfaceAttribute), true).Length == 0)
                    {
                        continue;
                    }

                    var genericName = type.Name.Replace("`1", "<T>");
                    if (classNameLookup.Contains(genericName))
                    {
                        continue;
                    }

                    errors.AppendLine(genericName + " should NOT have " + nameof(ExportTsInterfaceAttribute).Replace("Attribute", "") + "");
                }
            }
        }

        [Test][Retry(2)]
        public void Should_not_export_interfaces_to_TypeScript()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);

            var files = Directory.GetFiles(outputDir, "*.ts").Select(Path.GetFileNameWithoutExtension).ToList();
            var lookLikeInterfaceNames = files
                .Where(x => x.StartsWith("I"))
                .Where(x=>x != nameof(IHaveAlert))
                .Where(x=>x != nameof(IUIModel))
                .ToList();
            if (!lookLikeInterfaceNames.Any())
            {
                return;
            }

            var webAssembly = typeof(SaleController).Assembly;
            var coreAssembly = typeof(AddEntryToSession).Assembly;

            var allTypes = webAssembly.GetTypes().Concat(coreAssembly.GetTypes()).ToList();
            var knownInterfaces = allTypes.Where(x => x.IsInterface).Select(x=>x.Name).ToHashSet();

            var interfaces = lookLikeInterfaceNames.Where(x => knownInterfaces.Contains(x)).ToList();
            if (!interfaces.Any())
            {
                return;
            }

            var errors = new StringBuilder();
            // at this point we know some interfaces were exported, to make it easier to fix we'll try to find the class that
            // inherits from the interface and has ExportTsInterface attribute
            foreach (var interfaceName in interfaces)
            {
                var classes = allTypes.Where(t => t.IsClass && t.GetInterfaces().Any(i => i.Name == interfaceName)).ToList();
                var classesWithExportTsAttribute = classes
                    .Where(x => x.GetCustomAttributes(typeof(ExportTsInterfaceAttribute), false).Any())
                    .ToList();
                var classesWithoutTsIgnoreBaseAttribute = classesWithExportTsAttribute
                    .Where(x => !x.GetCustomAttributes(typeof(TsIgnoreBaseAttribute), false).Any())
                    .ToList();
                if (!classesWithoutTsIgnoreBaseAttribute.Any())
                {
                    errors.AppendLine("Interface " + interfaceName + " should not be exported, one of the classes that implements it needs [TsIgnoreBase]");
                    continue;
                }
                errors.AppendLine("Interface " + interfaceName + " should not be exported, the following need [TsIgnoreBase] - "+ classesWithoutTsIgnoreBaseAttribute.Select(x=>x.FullName).ToList().CombineAsEnglishSentence());
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
    }
}