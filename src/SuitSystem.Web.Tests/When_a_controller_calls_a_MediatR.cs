using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class When_a_controller_calls_a_MediatR : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void The_MediatR_should_be_located_under_the_Actions_namespace()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // don't run this on the build box
            }

            var hadError = false;
            var controllerCalledMediators = GatherControllerMediatorCalls();
            foreach (var key in controllerCalledMediators.Keys)
            {
                var calledTypes = controllerCalledMediators[key];
                foreach (var calledType in calledTypes)
                {
                    Debug.Assert(calledType.Namespace != null, "calledType.Namespace != null");
                    if (calledType.Namespace.StartsWith("SuitSystem.Web.Controllers.Actions"))
                    {
                        continue;
                    }
                    if (calledType.Namespace.StartsWith("SuitSystem.Core.Web.Actions"))
                    {
                        continue;
                    }

                    if (calledType.Namespace.StartsWith("SuitSystem.Web"))
                    {
                        Console.Error.WriteLine(calledType.FullName + " should be moved to SuitSystem.Web.Controllers.Actions");
                    }
                    else
                    {
                        Console.Error.WriteLine(calledType.FullName + " should be moved to SuitSystem.Core.Web.Actions");
                    }
                    hadError = true;
                }
            }
            Assert.That(hadError, Is.False);
        }

        private static Dictionary<string, IList<Type>> GatherControllerMediatorCalls()
        {
            var webAssembly = typeof(SaleController).Assembly;
            var mediatorTypeLookup = new Dictionary<string, Type>();
            foreach(var type in webAssembly.GetTypes()
                .Where(x => null != x.BaseType && x.BaseType.IsGenericType)
                .Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) || x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>)))
            {
                if (mediatorTypeLookup.ContainsKey(type.Name))
                {
                    Console.Error.WriteLine("Duplicate type: "+type.Name);
                    continue;
                }

                mediatorTypeLookup[type.Name] = type;
            }

            var coreAssembly = typeof(ExportWorkOrdersAngular).Assembly;
            foreach(var type in coreAssembly.GetTypes()
                .Where(x => null != x.BaseType && x.BaseType.IsGenericType)
                .Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) || x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>)))
            {
                if (mediatorTypeLookup.ContainsKey(type.Name))
                {
                    Console.Error.WriteLine("Duplicate type: "+type.Name);
                    continue;
                }

                mediatorTypeLookup[type.Name] = type;
            }

            var controllerCalledMediators = new Dictionary<string, IList<Type>>();

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var files = GetAllSourceFilesRecursive(webDir);
            foreach (var file in files)
            {
                var isController = file.EndsWith("Controller.cs");
                if (!isController)
                {
                    continue;
                }
                var called = new List<Type>();
                foreach (var line in File.ReadAllLines(file))
                {
                    if (line.Contains("public ") && line.Contains(".Request "))
                    {
                        var calledName = TryGetParameterMediatorName(line);
                        if (calledName is null)
                        {
                            continue;
                        }

                        if (mediatorTypeLookup.TryGetValue(calledName, out var calledType))
                        {
                            called.Add(calledType);
                        }
                    }

                    if (line.Contains("_mediator.Send(new "))
                    {
                        if (line.Contains(nameof(GetAllDeedTracts)))
                        {
                            Console.WriteLine();
                        }
                        var calledName = TryGetCalledMediatorName(line);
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

                if (called.Count > 0)
                {
                    controllerCalledMediators.Add(Path.GetFileNameWithoutExtension(file), called);
                }
            }

            return controllerCalledMediators;
        }

        public static string TryGetParameterMediatorName(string line)
        {
            // input looks like one of
            // public ActionResult PrintLabels(GenerateMultipleClerkAddressLabelsInOneFile.Request request)
            // public JsonResult DeleteMultiple(DeleteMultipleClerksById.Request request)
            var parts = line.Split(new[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            var requestName = parts[1];
            parts = requestName.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            var name = parts[0];
            return name;
        }

        [CanBeNull]
        public static string TryGetCalledMediatorName(string callLine)
        {
            // input looks like one of
            // _result = mediator.Send(new ConvertToAddressModel.Request(_address)).Result;
            // _result = _mediator.Send(new ConvertToSuitCaseDefendantCitation.Request(
            // var phoneModel = _mediator.Send(new ConvertToPhoneModel.Request(phoneNumber)).Result;
            // return _mediator.Send(new Service.ControllerService.Service.GenerateDelinquentTaxStatementForMultipleAccounts.Request(enterprisePropertyAccounts, calculationDate, request.BatchId)).Result;
            // return Json(TryCatch(() => _mediator.Send(new ShowBankruptcyUploadFiles.Request { Id = id, OrderByDescending = sortModel.OrderByDescending, SortBy = sortModel.SortBy }).Result
            var sendLocIdx = callLine.IndexOf(".Send(", StringComparison.CurrentCulture);
            callLine = callLine.Substring(sendLocIdx + ".Send(new ".Length);
            var requestIdx = callLine.IndexOf(".Request", StringComparison.CurrentCulture);
            if (requestIdx == -1)
            {
                return null;
            }
            callLine = callLine.Substring(0, requestIdx);
            var parts = callLine.Split('.');

            var name = parts[parts.Length - 1];
            return name;
        }

        public static IList<string> GetAllSourceFilesRecursive(string path)
        {
            var files = Directory.GetFiles(path, "*.cs").ToList();
            var directories = Directory.GetDirectories(path);
            foreach (var dir in directories)
            {
                files.AddRange(GetAllSourceFilesRecursive(dir));
            }

            return files;
        }
    }
}