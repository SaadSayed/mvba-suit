using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions.Dataload;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class When_a_MediatR_is_in_the_Actions_namespace : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void It_should_only_be_referenced_by_a_controller()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // don't run this on the build box
            }

            var coreWebActionsNamespace = typeof(UserNotFoundAngular).Namespace;
            var webControllerActionsNamespace = typeof(ReVerifyAngular).Namespace;

            var hadError = false;
            var mediatorCalls = GatherMediatorCalls();
            var calleeToCallers = GetCalleeToCallers(mediatorCalls);
            foreach (var callee in calleeToCallers.Keys.OrderBy(x => x.FullName))
            {
                Debug.Assert(callee.Namespace != null, "callee.Namespace != null");
                if (callee.Namespace.EndsWith(".Mediator"))
                {
                    continue; // only want the ones called by controllers
                }

                var callers = calleeToCallers[callee];
                var calledByController = callers.Any(x => x.Name.EndsWith("Controller"));
                if (calledByController)
                {
                    continue;
                }

                var nonControllers = callers.Where(x => !x.Name.EndsWith("Controller")).ToList();
                var nonControllersStr = nonControllers.Select(x => x.FullName).ToList().Join("\n\t-");
                if (nonControllersStr.Length == 0)
                {
                    continue;
                }

                if (nonControllers.Any(x =>
                    {
                        Debug.Assert(x.Namespace != null, "x.Namespace != null");
                        // ReSharper disable AssignNullToNotNullAttribute
                        return !x.Namespace.StartsWith(coreWebActionsNamespace) && !x.Namespace.StartsWith(webControllerActionsNamespace);
                        // ReSharper restore AssignNullToNotNullAttribute
                    }))
                {
                    continue;
                }

                // ReSharper disable once AssignNullToNotNullAttribute
                if (callee.Namespace.StartsWith(webControllerActionsNamespace))
                {
                    continue;
                }
                
                var commonNameSpace = GetCommonNameSpace(nonControllers, coreWebActionsNamespace, webControllerActionsNamespace);
                if (commonNameSpace == callee.Namespace)
                {
                    continue;
                }

                Console.Error.WriteLine(callee.FullName + " is only called by non-Controllers:\n\t-" + nonControllersStr + "\n- move it to: " + commonNameSpace);
                hadError = true;
            }

            Assert.That(hadError, Is.False);
        }

        public static string GetCommonNameSpace(IList<Type> nonControllers, string coreWebActionsNamespace, string webControllerActionsNamespace)
        {
            var namespaces = nonControllers
                .Select(x => x.Namespace)
                .Where(x => !string.IsNullOrEmpty(x))
                // ReSharper disable once AssignNullToNotNullAttribute
                .Where(x => x.StartsWith(coreWebActionsNamespace) || x.StartsWith(webControllerActionsNamespace))
                .Select(x => x.StartsWith(coreWebActionsNamespace) // remove namespace prefix so Web project sub-paths align with Core project sub-paths
                    ? x.Substring(coreWebActionsNamespace.Length - "Actions".Length) 
                    : x.Substring(webControllerActionsNamespace.Length - "Actions".Length))
                .Select(x => x.StartsWith(".") ? x.Substring(1) : x)
                .Where(x => x.Length > 0)
                .Select(x => x.Split('.').ToList())
                .ToList();
            var result = coreWebActionsNamespace.Substring(0, coreWebActionsNamespace.IndexOf(".Actions", StringComparison.CurrentCulture));
            if (namespaces.Any())
            {
                while (namespaces.All(x => x.Count > 0) && namespaces.Select(x => x[0]).Where(x=>x != "Mediator").Distinct().Count() == 1)
                {
                    if (result.Length > 0)
                    {
                        result += ".";
                    }

                    result += namespaces[0][0];

                    var nonMediator = namespaces.Where(x => x.First() != "Mediator").ToList();
                    if (nonMediator.Any())
                    {
                        namespaces = nonMediator;
                    }
                    foreach (var lst in namespaces)
                    {
                        lst.RemoveAt(0);
                    }
                }
            }

            Debug.Assert(null != result, nameof(result) + " should not be null");
            if (!result.EndsWith(".Mediator"))
            {
                result += ".Mediator";
            }

            return result;
        }

        public static Dictionary<Type, HashSet<Type>> GetCalleeToCallers(Dictionary<Type, IList<Type>> mediatorCalls)
        {
            var calleeToCallers = new Dictionary<Type, HashSet<Type>>();

            foreach (var type in mediatorCalls.Keys)
            {
                var calledTypes = mediatorCalls[type];
                foreach (var calledType in calledTypes)
                {
                    if (calleeToCallers.ContainsKey(calledType))
                    {
                        calleeToCallers[calledType].Add(type);
                        continue;
                    }

                    calleeToCallers.Add(calledType, new HashSet<Type>(new[] { type }));
                }
            }

            return calleeToCallers;
        }

        public static Dictionary<Type, IList<Type>> GatherMediatorCalls()
        {
            var mergedDictionary = new Dictionary<Type, IList<Type>>();
            var mediators = new Dictionary<string, Type>();
            AddMediatorsFromSuitSystemWeb(mediators);
            AddMediatorsFromSuitSystemCore(mediators);

            foreach (var dictionary in new[] 
                     { 
                         GatherMediatorCallsFromSuitSystemWeb(mediators), 
                         GatherMediatorCallsFromSuitSystemCore(mediators)
                     })
            {
                foreach (var kvp in dictionary)
                {
                    if (!mergedDictionary.ContainsKey(kvp.Key))
                    {
                        mergedDictionary[kvp.Key] = kvp.Value;
                    }
                }
            }

            return mergedDictionary;
        }

        private static void AddMediatorsFromSuitSystemWeb(IDictionary<string, Type> mediators)
        {
            var webAssembly = typeof(SaleController).Assembly;
            GatherMediatorTypes(webAssembly, mediators);
        }

        private static void AddMediatorsFromSuitSystemCore(IDictionary<string, Type> mediators)
        {
            var webAssembly = typeof(Case).Assembly;
            GatherMediatorTypes(webAssembly, mediators);
            mediators.Remove(nameof(ConvertCaseToCivilCaseFiling)); // has public static func that is called elsewhere
            mediators.Remove(nameof(ConvertTheSoftwareGroupToMapoutFile)); // has public static func that is called elsewhere
            mediators.Remove(nameof(ConvertSpindleMediaToMapoutFile)); //  has public static field that is used elsewhere
            mediators.Remove(nameof(GetCityStateZipList)); // has public static func that is called elsewhere
            mediators.Remove(nameof(EncryptString)); // has public static func that is called elsewhere
            mediators.Remove(nameof(GetFileDetails)); // has public static field that is used elsewhere

            mediators.Remove(nameof(RunDataUpdaters)); // instantiated in DatabaseBuilder
            mediators.Remove(nameof(PopulateEFileTexasCodeCache)); // called by heartbeat

            mediators.Remove(nameof(ConvertToDelinquentTaxStatementTemplateData)); // keep with Xpertdoc stuff
            mediators.Remove(nameof(ConvertToWorksheetTemplateData)); // keep with Xpertdoc stuff
        }

        private static void GatherMediatorTypes(Assembly assembly, IDictionary<string, Type> mediatorTypeLookup)
        {
            var allTypes = assembly.GetTypes();
            foreach (var type in allTypes
                         .Where(x => null != x.BaseType && x.BaseType.IsGenericType)
                         .Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) || x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>)))
            {
                if (type.Name.EndsWith("Async"))
                {
                    continue; // needs to be accessible from message processor
                }
                if (mediatorTypeLookup.ContainsKey(type.Name))
                {
                    Console.Error.WriteLine("Duplicate type: " + type.Name);
                    continue;
                }

                mediatorTypeLookup[type.Name] = type;
            }
        }

        private static Dictionary<Type, IList<Type>> GatherMediatorCallsFromSuitSystemWeb(IDictionary<string, Type> mediators)
        {
            var webAssembly = typeof(SaleController).Assembly;
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            return GatherMediatorCalls(mediators, webAssembly, webDir);
        }

        private static Dictionary<Type, IList<Type>> GatherMediatorCallsFromSuitSystemCore(IDictionary<string, Type> mediators)
        {
            var coreAssembly = typeof(Case).Assembly;
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var coreDir = Path.Combine(webDir, "..", "SuitSystem.Core");
            return GatherMediatorCalls(mediators, coreAssembly, coreDir);
        }

        private static Dictionary<Type, IList<Type>> GatherMediatorCalls(IDictionary<string, Type> mediatorTypeLookup, Assembly assembly, string sourceFilePath)
        {
            var allTypes = assembly.GetTypes();

            var mediatorCalls = new Dictionary<Type, IList<Type>>();

            var files = When_a_controller_calls_a_MediatR.GetAllSourceFilesRecursive(sourceFilePath);
            foreach (var file in files)
            {
                var isController = file.EndsWith("Controller.cs");
                string className = null;
                var called = new List<Type>();
                foreach (var line in File.ReadAllLines(file))
                {
                    if (line.TrimStart().StartsWith("//"))
                    {
                        continue;
                    }

                    if (className is null && line.Contains(" class "))
                    {
                        className = GetClassName(line);
                        continue;
                    }

                    if (isController && line.Contains("public ") && line.Contains(".Request "))
                    {
                        var calledName = When_a_controller_calls_a_MediatR.TryGetParameterMediatorName(line);
                        if (calledName is null)
                        {
                            continue;
                        }

                        if (mediatorTypeLookup.TryGetValue(calledName, out var calledType))
                        {
                            called.Add(calledType);
                        }
                    }

                    if (line.Contains("mediator.Send(new "))
                    {
                        var calledName = When_a_controller_calls_a_MediatR.TryGetCalledMediatorName(line);
                        if (calledName is null)
                        {
                            continue;
                        }

                        if (mediatorTypeLookup.TryGetValue(calledName, out var calledType))
                        {
                            called.Add(calledType);
                        }
                    }
                }

                if (!(className is null))
                {
                    var classType = allTypes.FirstOrDefault(x => x.Name == className);
                    if (classType is null)
                    {
                        Console.Error.WriteLine("Can't find type: '" + className + "' in file: " + file);
                        continue;
                    }

                    if (called.Count > 0)
                    {
                        if (mediatorCalls.TryGetValue(classType, out var lst))
                        {
                            lst.AddRange(called);
                        }
                        else
                        {
                            mediatorCalls.Add(classType, called);
                        }
                    }
                    else
                    {
                        if (!mediatorCalls.ContainsKey(classType))
                        {
                            mediatorCalls.Add(classType, called);
                        }
                    }
                }
            }

            return mediatorCalls;
        }

        [CanBeNull]
        private static string GetClassName(string line)
        {
            // input looks like the following
            // public sealed class GenerateMassMailDefaultsCsvFile : RequestHandler<GenerateMassMailDefaultsCsvFile.Request, Alert>
            // public class SubstantialListController : AuditControllerBase
            var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => x != "public" && x != "private" && x != "internal" &&
                            x != "sealed" && x != "static" && x != "abstract" &&
                            x != "partial" && x != "class")
                .ToList();
            if (parts[0].Contains("<"))
            {
                return null; // ignore generics, those are not supported by MediatR anyway, so it can't be one
            }

            return parts[0];
        }
    }
}