using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Tests.Subcutaneous;

using TypeGen.Core;
using TypeGen.Core.Converters;
using TypeGen.Core.Generator;
using TypeGen.Core.TypeAnnotations;

using MethodInfo = System.Reflection.MethodInfo;

namespace SuitSystem.Web.Tests.TypeScript
{
    [TestFixture]
    public class When_asked_to_generate_TypeScript_files_for_controller_action_objects : SubcutaneousIntegrationTestBase
    {
        private const string SuitsystemUiSrcTypescript = "..\\SuitSystem.Ui\\src\\TypeScript";

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            RemoveSupportFiles();
        }

        private static void RemoveSupportFiles()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);
            var existing = Directory.GetFiles(outputDir, "*.ts");
            foreach (var file in existing)
            {
                if (file.EndsWith(".request.ts") || file.EndsWith(".response.ts"))
                {
                    continue;
                }
                try
                {
                    File.Delete(file);
                }
                catch (IOException exception)
                {
                    if (exception.Message.Contains("it is being used"))
                    {
                        continue;
                    }
                    Console.WriteLine(exception);
                    throw;
                }
            }
        }

        private static void DeleteTypeScriptFilesWithSuffix(string suffix)
        {
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);
            var existing = Directory.GetFiles(outputDir, "*.ts");
            foreach (var file in existing)
            {
                if (!file.EndsWith(suffix))
                {
                    continue;
                }
                try
                {
                    File.Delete(file);
                }
                catch (IOException exception)
                {
                    if (exception.Message.Contains("it is being used"))
                    {
                        continue;
                    }
                    Console.WriteLine(exception);
                    throw;
                }
            }
        }

        [Test][Retry(2)]
        public void Given_controller_actions__Should_able_able_to_generate_request_object_files()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            DeleteTypeScriptFilesWithSuffix(".request.ts");
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);

            var errors = new StringBuilder();
            var checkedTypes = new HashSet<Type>();

            var actionsWithInfo = GetActionRequestDetails(webDir);

            var propertyTypesExported = new HashSet<Type>();

            foreach (var actionInfo in actionsWithInfo)
            {
                var requestType = actionInfo.RequestType;
                CheckAttributes(requestType, errors, checkedTypes, requestType.FullName, actionInfo.Action.GetParameters().Any());
                var generator = new Generator(new GeneratorOptions
                {
                    BaseOutputDirectory = outputDir,
                    FileNameConverters = new TypeNameConverterCollection(new FullNameConverter(actionInfo.Controller, actionInfo.Action, requestType, "request")),
                    PropertyNameConverters = new MemberNameConverterCollection(new UnderscoreCaseToPascalCaseConverter()),
                    CsNullableTranslation = StrictNullTypeUnionFlags.Null
                });

                {
                    try
                    {
                        generator.Generate(requestType);
                    }
                    catch (CoreException exception)
                    {
                        if (actionInfo.Controller == typeof(SaleController) && actionInfo.Action.Name == nameof(SaleController.Update))
                        {
                            continue; // problem with nullable
                        }
                        
                        errors.AppendLine(actionInfo.Controller.Name+"."+ actionInfo.Action.Name+" - "+ exception.Message.Replace("ExportAttribute", nameof(ExportTsInterfaceAttribute)));
                    }
#pragma warning disable CS0168
                    catch (Exception ignored)
#pragma warning restore CS0168
                    {
                        Console.Error.WriteLine(actionInfo.Controller.Name + "." + actionInfo.Action.Name + " ignored " + ignored);
                        Assert.Fail();
                    }

                    // make sure the type definitions for the properties get exported

                    generator = new Generator(new GeneratorOptions
                    {
                        BaseOutputDirectory = outputDir,
                        FileNameConverters = new TypeNameConverterCollection(new FullNameConverter(actionInfo.Controller, actionInfo.Action, null, "request")),
                        PropertyNameConverters = new MemberNameConverterCollection(new UnderscoreCaseToPascalCaseConverter()),
                        CsNullableTranslation = StrictNullTypeUnionFlags.Null
                    });
                    foreach (var property in requestType.GetProperties())
                    {
                        var propertyPropertyType = property.PropertyType;
                        var @namespace = propertyPropertyType.Namespace;
                        if (@namespace is null)
                        {
                            continue;
                        }

                        if (!propertyPropertyType.IsGenericType)
                        {
                            if (!@namespace.Contains("SuitSystem"))
                            {
                                continue;
                            }

                            if (propertyTypesExported.Contains(propertyPropertyType))
                            {
                                continue;
                            }

                            generator.Generate(propertyPropertyType);
                            propertyTypesExported.Add(propertyPropertyType);
                            continue;
                        }

                        // is generic
                        if (@namespace.Contains("SuitSystem"))
                        {
                            // it is one of our generic classes, export it
                            if (!propertyTypesExported.Contains(propertyPropertyType))
                            {
                                generator.Generate(propertyPropertyType);
                                propertyTypesExported.Add(propertyPropertyType);
                            }
                        }

                        // if the T in the generic type is ours, export it
                        var genericArgument = propertyPropertyType.GetGenericArguments().First();
                        @namespace = genericArgument.Namespace;
                        if (@namespace is null || !@namespace.Contains("SuitSystem"))
                        {
                            continue;
                        }
                        if (propertyTypesExported.Contains(genericArgument))
                        {
                            continue;
                        }

                        generator.Generate(genericArgument);
                        propertyTypesExported.Add(genericArgument);
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        private static List<ActionDetails> GetActionRequestDetails(string webDir)
        {
            var controllerDir = Path.Combine(webDir, "Controllers");

            var webAssembly = typeof(SaleController).Assembly;
            var actionLookup = GetActionLookup();

            var actionsWithInfo = new List<ActionDetails>();
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();

            // controllers = controllers.Where(x => x == typeof(ClerksController)).ToList(); // -------------------------- debug
            // var actionKeys = actionLookup.Keys.Where(x => x.Contains("Clerk")).ToList();  // -------------------------- debug

            foreach (var controller in controllers)
            {
                var controllerFile = Path.Combine(controllerDir, controller.Name + ".cs");
                var fileExists = File.Exists(controllerFile);
                if (!fileExists)
                {
                    Console.Error.WriteLine("Could not find file for controller " + controller.Name);
                    continue;
                }

                var controllerActionLookup = new ControllerFileReader().ReadControllerFile(controllerFile);
                foreach (var kvp in controllerActionLookup)
                {
                    var actionInfo = kvp.Value;
                    var actionName = kvp.Key;
                    var method = controller.GetMethod(actionName);
                    if (method is null)
                    {
                        continue;
                    }
                    var parameterInfos = method.GetParameters();
                    if (parameterInfos.Length != 1)
                    {
                        continue;
                    }
                    var parameter = parameterInfos.Single().ParameterType;
                    if (!typeof(IBaseRequest).IsAssignableFrom(parameter))
                    {
                        continue;
                    }

                    if (actionInfo.ObjectName is null)
                    {
                        if (!actionInfo.UseParameterTypeKey)
                        {
                            continue;
                        }

                        Debug.Assert(parameter.FullName != null, "parameter.FullName != null");
                        actionInfo.ObjectName = parameter.FullName.Replace(parameter.Namespace + ".", "").Replace("+", ".");
                    }
                    if (!actionLookup.TryGetValue(actionInfo.ObjectName, out var mediatorList))
                    {
                        continue;
                    }

                    var mediator = mediatorList.Single();
                    actionsWithInfo.Add(new ActionDetails(method, mediator, null, controller));
                }
            }

            return actionsWithInfo;
        }

        private static Dictionary<string, IGrouping<string, Type>> GetActionLookup()
        {
            var webAssembly = typeof(SaleController).Assembly;
            var coreAssembly = typeof(AddEntryToSession).Assembly;
            var typeList = webAssembly.GetTypes().Concat(coreAssembly.GetTypes()).ToList(); // due to duplicate keys

            var actionLookup = typeList
                .Where(x => null != x.Namespace)
                // ReSharper disable AssignNullToNotNullAttribute
                .Where(x => x.Namespace.StartsWith(typeof(AddCasesToWorkingSetAngular).Namespace) ||
                            x.Namespace.StartsWith(typeof(ListSaleCasesAngular).Namespace))
                // ReSharper restore AssignNullToNotNullAttribute
                .Where(x=>null != x.GetCustomAttribute<ExportTsInterfaceAttribute>())
                .Where(x=>typeof(IBaseRequest).IsAssignableFrom(x))
                .GroupBy(x=>
                {
                    Debug.Assert(x.FullName != null, "x.FullName != null");
                    return x.FullName.Replace(x.Namespace + ".", "").Replace("+", ".");
                })
                .ToDictionary(x=>x.Key);

            var duplicates = actionLookup.Where(x => x.Value.Count() > 1).Select(x => x.Key).ToList();
            if (duplicates.Any())
            {
                Console.Error.WriteLine("There multiple action mediators with the same name: "+duplicates.CombineAsEnglishSentence());
                Assert.Fail();
            }

            return actionLookup;
        }

        private static void CheckAttributes(Type parameterType, StringBuilder errors, ISet<Type> checkedTypes, string objectPath, bool controllerActionHasParameters)
        {
            Debug.Assert(parameterType.Namespace != null, "parameterType.Namespace != null");
            if (!parameterType.Namespace.StartsWith("SuitSystem"))
            {
                return;
            }

            if (!checkedTypes.Add(parameterType))
            {
                return;
            }
            if (typeof(IBaseRequest).IsAssignableFrom(parameterType))
            {
                // is a request object
                var isMarkedIgnoreBase = parameterType.GetCustomAttributes<TsIgnoreBaseAttribute>().Any();
                if (!isMarkedIgnoreBase)
                {
                    errors.AppendLine(parameterType.FullName + " needs " + nameof(TsIgnoreBaseAttribute).Replace("Attribute", ""));
                }
            }

            var isMarkedForExport = parameterType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any();
            if (!isMarkedForExport)
            {
                if (!parameterType.IsEnum && !parameterType.IsInterface)
                {
                    errors.AppendLine(parameterType.FullName + " needs " + nameof(ExportTsInterfaceAttribute).Replace("Attribute", "") + " via " + objectPath);
                }
            }
            else if (parameterType.IsInterface)
            {
                errors.AppendLine(parameterType.FullName + " should not have " + nameof(ExportTsInterfaceAttribute).Replace("Attribute", "") + " via " + objectPath);
            }

            if (!(parameterType.BaseType is null) && !parameterType.GetCustomAttributes<TsIgnoreBaseAttribute>().Any())
            {
                CheckAttributes(parameterType.BaseType, errors, checkedTypes, objectPath + " base-type " + parameterType.BaseType.Name, controllerActionHasParameters);
            }
            var interfaces = parameterType.GetInterfaces();
            foreach(var @interface in interfaces)
            {
                CheckAttributes(@interface, errors, checkedTypes, objectPath + " interface "+@interface.Name, controllerActionHasParameters);

                if (parameterType.IsInterface)
                {
                    continue;
                }

                // make sure interface Ts...Attributes on the object properties match those on the interface it inherits from
                var interfaceProperties = @interface.GetProperties();
                var objectProperties = parameterType.GetProperties().ToDictionary(x => x.Name);
                foreach (var property in interfaceProperties)
                {
                    var interfacePropertyAttributes = property.CustomAttributes.ToList();
                    if (interfacePropertyAttributes.Count == 0)
                    {
                        continue;
                    }

                    var objectProperty = objectProperties[property.Name];
                    var objectPropertyAttributes = objectProperty.CustomAttributes.Select(x=>x.AttributeType.Name).ToHashSet();
                    foreach (var attribute in interfacePropertyAttributes)
                    {
                        if (objectPropertyAttributes.Contains(attribute.AttributeType.Name))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationTypeAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(RequiresNonNullValueForPersistenceAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationRequireNonEmptyAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationReplaceEmptyStringWithNullAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationMapsToDomainObjectFieldAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationFieldLabelAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationIsPrimaryKeyForThisRequestAttribute))
                        {
                            continue;
                        }

                        if (attribute.AttributeType == typeof(ValidationIsNotPrimaryKeyForThisRequestAttribute))
                        {
                            continue;
                        }

                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should have " + attribute.AttributeType.Name.Replace("Attribute", "") + " see " + @interface.Name + "."+ property.Name + " via " + objectPath);
                    }
                }
            }

            if (!controllerActionHasParameters)
            {
                return;
            }

            foreach (var property in parameterType.GetProperties())
            {
                var propertyType = property.PropertyType;
                if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(IList<>))
                {

                    var itemType = propertyType.GetGenericArguments()[0];
                    CheckAttributes(itemType, errors, checkedTypes, objectPath + "." + property.Name, false);
                    continue;
                }

                if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                {

                    var itemType = propertyType.GetGenericArguments()[0];
                    CheckAttributes(itemType, errors, checkedTypes, objectPath + "." + property.Name, false);
                    continue;
                }

                if (propertyType.IsArray)
                {

                    var itemType = propertyType.GetElementType();
                    CheckAttributes(itemType, errors, checkedTypes, objectPath + "." + property.Name, false);
                    continue;
                }

                if (propertyType == typeof(string))
                {
                    var attributes = property.CustomAttributes;
                    if (attributes.Any(x => x.AttributeType == typeof(TsTypeUnionsAttribute)))
                    {
                        errors.AppendLine(parameterType.FullName + "."+property.Name+" should have [" + nameof(TsNullAttribute).Replace("Attribute", "") + "] not TsTypeUnions... via " + objectPath);
                    }
                    continue;
                }

                if (propertyType == typeof(bool))
                {
                    var attributes = property.CustomAttributes;
                    if (attributes.Any(x => x.AttributeType == typeof(TsNullAttribute)))
                    {
                        errors.AppendLine(parameterType.FullName + "."+property.Name+" should have [" + nameof(TsTypeUnionsAttribute).Replace("Attribute", "") + "(\"null\")] not [TsNull][CanBeNull] via " + objectPath);
                    }
                    continue;
                }

                if (!property.PropertyType.Namespace.StartsWith("SuitSystem"))
                {
                    return;
                }
                CheckAttributes(property.PropertyType, errors, checkedTypes, objectPath + "." + property.Name, false);
            }
        }



        [Test][Retry(2)]
        public void Given_controller_actions__Should_able_able_to_generate_response_object_files()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            DeleteTypeScriptFilesWithSuffix(".response.ts");

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var outputDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            Directory.CreateDirectory(outputDir);

            var controllerDir = Path.Combine(webDir, "Controllers");
            var errors = new StringBuilder();
            var checkedTypes = new HashSet<Type>();
            var actionLookup = GetActionLookup();
            var actionsWithInfo = new List<ActionDetails>();
            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();

            // controllers = controllers.Where(x => x == typeof(WorkOrdersController)).ToList(); // -------------------------- debug
            // var actionKeys = actionLookup.Keys.Where(x => x.Contains("Work")).ToList();  // -------------------------- debug

            foreach (var controller in controllers)
            {
                var controllerFile = Path.Combine(controllerDir, controller.Name + ".cs");
                var fileExists = File.Exists(controllerFile);
                if (!fileExists)
                {
                    Console.Error.WriteLine("Could not find file for controller " + controller.Name);
                    continue;
                }

                var controllerActionLookup = new ControllerFileReader().ReadControllerFile(controllerFile);
                foreach (var kvp in controllerActionLookup)
                {
                    var actionInfo = kvp.Value;
                    var actionName = kvp.Key;
                    var method = controller.GetMethod(actionName);
                    if (method is null)
                    {
                        continue;
                    }

                    var parameterInfos = method.GetParameters();

                    if (actionInfo.ObjectName is null)
                    {
                        if (!actionInfo.UseParameterTypeKey)
                        {
                            continue;
                        }

                        if (parameterInfos.Length != 1)
                        {
                            continue;
                        }

                        var parameter = parameterInfos.Single().ParameterType;
                        if (!typeof(IBaseRequest).IsAssignableFrom(parameter))
                        {
                            continue;
                        }

                        Debug.Assert(parameter.FullName != null, "parameter.FullName != null");
                        actionInfo.ObjectName = parameter.FullName.Replace(parameter.Namespace + ".", "").Replace("+", ".");
                    }

                    if (!actionLookup.TryGetValue(actionInfo.ObjectName, out var mediatorList))
                    {
                        continue;
                    }

                    var mediator = mediatorList.Single();
                    var requestParentType = mediator.DeclaringType;
                    // ReSharper disable PossibleNullReferenceException
                    var returnType = requestParentType.BaseType.GenericTypeArguments.Last();
                    actionsWithInfo.Add(new ActionDetails(method, mediator, returnType, controller));
                }
            }

            var exportedTypes = new HashSet<Type>();

            foreach (var detail in actionsWithInfo)
            {
                CheckAttributes(detail.ResponseType, errors, checkedTypes, detail.RequestType.FullName, detail.Action.GetParameters().Any());

                var controller = detail.Controller;
                var generator = new Generator(new GeneratorOptions
                {
                    BaseOutputDirectory = outputDir,
                        
                    FileNameConverters = new TypeNameConverterCollection(new FullNameConverter(controller, detail.Action, detail.ResponseType, "response")),
                    PropertyNameConverters = new MemberNameConverterCollection(new UnderscoreCaseToPascalCaseConverter()),
                    CsNullableTranslation = StrictNullTypeUnionFlags.Null
                });
                {
                    try
                    {
                        generator.Generate(detail.ResponseType);
                    }
                    catch (CoreException exception)
                    {
                        if (exception.Message.Contains("C# class or enum"))
                        {
                            Assert.Fail("can't convert nullable"); // if this happens there is a nullable property, like int? or List<DateTime?> change it to string, List<string>, etc
                        }

                        if (controller.Name == nameof(AddressController) && detail.Action.Name == nameof(AddressController.GetStatesForCountry))
                        {
                            continue; // KeyValue[], needs to be changed to object
                        }

                        if (controller.Name == nameof(CountiesController) && detail.Action.Name == nameof(CountiesController.GetCounties))
                        {
                            continue; // IList<string>, needs to be changed to object
                        }
                        
                        if (controller.Name == nameof(SaleController) && detail.Action.Name == nameof(SaleController.SearchHelp))
                        {
                            continue; // IEnumerable<string>, needs to be changed to object
                        }

                        if (controller.Name == nameof(SettingController) && detail.Action.Name == nameof(SettingController.SearchHelp))
                        {
                            continue; // IEnumerable<string>, needs to be changed to object
                        }

                        if (controller.Name == nameof(EFileTexasSettingsController) && detail.Action.Name == nameof(EFileTexasSettingsController.HasDefaultSettings))
                        {
                            continue; // boolean, needs to be changed to object
                        }

                        errors.AppendLine(controller.Name + "." + detail.Action.Name + " -- " + exception.Message.Replace("ExportAttribute", nameof(ExportTsInterfaceAttribute)));
                        errors.AppendLine(controller.Name + "." + detail.Action.Name + " -- " + exception);

                    }
#pragma warning disable CS0168
                    catch (Exception ignored)
#pragma warning restore CS0168
                    {
                        // todo: there's problems here that need to be resolved
                        // Console.WriteLine(controller.Name + "." + action.Name + " -- " + returnType.FullName + " had Null Reference Exception");
                    }

                    generator = new Generator(new GeneratorOptions
                    {
                        BaseOutputDirectory = outputDir,
                        FileNameConverters = new TypeNameConverterCollection(new FullNameConverter(controller, detail.Action, null, "response")),
                        PropertyNameConverters = new MemberNameConverterCollection(new UnderscoreCaseToPascalCaseConverter()),
                        CsNullableTranslation = StrictNullTypeUnionFlags.Null
                    });

                    // make sure the generic container class is written under its own name
                    if (!exportedTypes.Contains(detail.ResponseType))
                    {
                        generator.Generate(detail.ResponseType);
                        exportedTypes.Add(detail.ResponseType);
                    }

                    if (!detail.ResponseType.IsGenericType)
                    {
                        continue;
                    }

                    // it is generic, i.e. ReactResponseListModel<ClerkModel>

                    // also export the generic argument i.e. ClerkModel
                    var genericArgumentType = detail.ResponseType.GetGenericArguments().First();
                    if (exportedTypes.Contains(genericArgumentType))
                    {
                        continue;
                    }

                    if (genericArgumentType == typeof(string))
                    {
                        continue;
                    }
                    generator.Generate(genericArgumentType);
                    exportedTypes.Add(genericArgumentType);
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }


        private class FullNameConverter : ITypeNameConverter
        {
            private readonly Type _controller;
            private readonly MethodInfo _methodInfo;
            private readonly Type _parameterType;
            private readonly string _suffix;

            public FullNameConverter(Type controller, MethodInfo methodInfo, Type parameterType, string suffix)
            {
                _controller = controller;
                _methodInfo = methodInfo;
                _parameterType = parameterType;
                _suffix = suffix;
            }

            public string Convert(string name, Type type)
            {
                if (type == _parameterType)
                {
                    return _controller.Name+"."+_methodInfo.Name+"."+_suffix;
                }
                if (name == "Request")
                {
                    return type.DeclaringType.Name+"."+name;
                }

                return name;
            }
        }

        public static IEnumerable<MethodInfo> GetSingleParameterActions(Type type)
        {
            var actions = GetActions(type).Where(x => GetParameters(x).Length == 1).ToList();
            return actions;
        }

        public static IEnumerable<ActionDetails> GetActionDetails(IEnumerable<MethodInfo> actions, Type controllerType, IDictionary<string, ActionInfo> actionLookup, IList<Type> typeList)
        {
            foreach (var action in actions)
            {
                if (!actionLookup.TryGetValue(action.Name, out var actionInfo))
                {
                    if (controllerType.Name == nameof(ErrorReportingController) || controllerType.Name == nameof(UIController))
                    {
                        continue;
                    }

                    if (controllerType.Name == nameof(SubstantialListController) && action.Name == nameof(SubstantialListController.Search))
                    {
                        continue; // EnterprisePropertyAccount had nullable properties that can't be converted
                    }

                    Console.Error.WriteLine("Controller action " + controllerType.Name + "." + action.Name + " not found when parsing the controller cs file");
                    continue;
                }

                Type requestType;
                if (actionInfo.UseParameterTypeKey)
                {
                    requestType = action.GetParameters()[0].ParameterType;
                    // if (!requestType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any())
                    // {
                    //     continue; // Request is not marked
                    // }

                    var requestParentType = requestType.DeclaringType;
                    // ReSharper disable PossibleNullReferenceException
                    var returnType = requestParentType.BaseType.GenericTypeArguments.Last();
                    // ReSharper restore PossibleNullReferenceException
                    yield return new ActionDetails(action, requestType, returnType, controllerType); // parameter is not a Request object
                }
                else
                {
                    var matches = typeList.Where(x => x.Name == actionInfo.ObjectName.Split('.')[0]).ToList();
                    if (matches.Count == 0)
                    {
                        // todo: there's problems here that need to be resolved
                        // Console.Error.WriteLine("Controller action " + controller.Name + "." + action.Name + " type " + typeName+" not found");
                        continue;
                    }

                    if (matches.Count > 1)
                    {
                        Console.Error.WriteLine("Controller action " + controllerType.Name + "." + action.Name + " type " + actionInfo + " has multiple matches");
                        continue;
                    }

                    var requestParentType = matches.First();

                    Debug.Assert(requestParentType.BaseType != null, "requestParentType.BaseType != null");
                    requestType = requestParentType.BaseType.GenericTypeArguments.First();
                    // if (!requestType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any())
                    // {
                    //     continue; // Request is not marked
                    // }
                    var returnType = requestParentType.BaseType.GenericTypeArguments.Last();
                    yield return new ActionDetails(action, requestType, returnType, controllerType); // parameter is a Request object
                }
            }
        }

        public static IEnumerable<ActionDetails> KeepActionsWhereRequestObjectIsMarkedExportTsInterface(IEnumerable<MethodInfo> actions, Type controllerType, IDictionary<string, ActionInfo> actionLookup, IList<Type> typeList)
        {
            foreach (var detail in GetActionDetails(actions, controllerType, actionLookup, typeList))
            {
                if (!detail.RequestType.GetCustomAttributes<ExportTsInterfaceAttribute>().Any())
                {
                    continue;
                }

                yield return detail;
            }
        }

        public static IEnumerable<MethodInfo> GetActions(Type controllerType)
        {
            var actions = controllerType.GetMethods().Where(x=>x.ReturnType == typeof(ActionResult) || x.ReturnType == typeof(JsonResult)).ToList();
            return actions;
        }

        private static ParameterInfo[] GetParameters(MethodInfo x)
        {
            var parameters = x.GetParameters();
            return parameters;
        }

        private void ExpectActionName(ControllerFileReader.State state, string line)
        {
            if (!line.Contains(nameof(JsonResult)) && !line.Contains(nameof(ActionResult)))
            {
                return;
            }

            var parts = line.Trim().Split(' ', '(');
            state.ActionName = parts[2];
            state.Expect = ExpectReturnType;
        }

        private void ExpectReturnType(ControllerFileReader.State state, string line)
        {
            var mediatorIdx = line.IndexOf("_mediator.Send", StringComparison.CurrentCulture);
            if (mediatorIdx == -1)
            {
                ExpectActionName(state, line);
                return;
            }

            var startsWithReturn = line.TrimStart().StartsWith("return ");
            string jsonReturnName = null;
            if (startsWithReturn)
            {
                jsonReturnName = line.Split('(')[0].Split(' ').Last();
            }

            mediatorIdx += "_mediator.Send(".Length;
            var objectName = line.Substring(mediatorIdx).Trim();
            if (!objectName.StartsWith("new "))
            {
                state.Lookup.Add(state.ActionName, new ActionInfo { UseParameterTypeKey = true, JsonReturnName = jsonReturnName });
                state.Expect = ExpectActionName;
                return;
            }

            // creates a new request object
            objectName = objectName.Substring("new ".Length);
            mediatorIdx = objectName.IndexOfAny(new[] { '(', '{' }); // end of Request object name
            objectName = objectName.Substring(0, mediatorIdx).Trim();
            state.Lookup.Add(state.ActionName, new ActionInfo { ObjectName = objectName, JsonReturnName = jsonReturnName });
            state.Expect = ExpectActionName;
        }
    }

    public class UnitTestReader
    {
        public IEnumerable<UnitTestLines> ReadFrom(string testsDir)
        {
            var directories = Directory.GetDirectories(testsDir, "*", SearchOption.AllDirectories);
            foreach(var directory in directories)
            {
                var files = Directory.GetFiles(directory, "*.cs");
                if (files.Length == 0)
                {
                    continue;
                }

                foreach (var file in files)
                {
                    foreach (var test in ReadUnitTests(file))
                    {
                        yield return test;
                    }
                }
            }
        }

        private IEnumerable<UnitTestLines> ReadUnitTests(string file)
        {
            var lines = File.ReadAllLines(file);
            var interestingLines = KeepInterestingLines(lines).ToList();
            UnitTestLines test = null;
            foreach (var line in interestingLines)
            {
                if (line.Contains("[Test]"))
                {
                    if (!(test is null) && test.Lines.Any())
                    {
                        yield return test;
                    }

                    test = new UnitTestLines();
                    continue;
                }

                test?.Lines.Add(line.TrimStart());
            }
            if (!(test is null))
            {
                yield return test;
            }
        }

        private readonly Regex _controllerCallRegex = new Regex("var .* Subcutaneous[A-Za-z]+ControllerWrapper\\.");

        private IEnumerable<string> KeepInterestingLines(string[] lines)
        {
            foreach (var line in lines)
            {
                if (line.Contains("[Test") && !line.Contains("[TestFixture"))
                {
                    yield return line;
                    continue;
                }

                if (_controllerCallRegex.IsMatch(line))
                {
                    yield return line;
                    continue;
                }

                if (line.Contains(".Should"))
                {
                    yield return line;
                }
            }
        }
    }

    public class UnitTestLines
    {
        public IList<string> Lines { get; set; } = new List<string>();
    }

    public class ActionInfo
    {
        public string JsonReturnName { get; set; }
        public bool UseParameterTypeKey { get; set; }
        public string ObjectName { get; set; }
    }

    public class ControllerFileReader
    {
        public Dictionary<string, ActionInfo> ReadControllerFile([NotNull] string controllerFile)
        {
            var lines = File.ReadAllLines(controllerFile)
                .Where(x=> !x.Trim().StartsWith("//"))
                .Where(x => x.Contains(nameof(JsonResult)) || x.Contains(nameof(ActionResult)) || x.Contains("_mediator.Send") || x.Contains("return "))
                .ToList();
            var state = new State
            {
                Lookup = new Dictionary<string, ActionInfo>(),
                Expect = ExpectActionName
            };
            foreach (var line in lines)
            {
                state.Expect(state, line);
            }

            return state.Lookup;
        }

        public class State
        {
            public string ActionName { get; set; }
            public Dictionary<string, ActionInfo> Lookup { get; set; }
            public Action<State, string> Expect { get; set; }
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
            var mediatorIdx = line.IndexOf("_mediator.Send", StringComparison.CurrentCulture);
            if (mediatorIdx == -1)
            {
                ExpectActionName(state, line);
                return;
            }

            var startsWithReturn = line.TrimStart().StartsWith("return ");
            string jsonReturnName = null;
            if (startsWithReturn)
            {
                jsonReturnName = line.Split('(')[0].Split(' ').Last();
            }

            mediatorIdx += "_mediator.Send(".Length;
            var objectName = line.Substring(mediatorIdx).Trim();
            if (!objectName.StartsWith("new "))
            {
                if (!state.Lookup.ContainsKey(state.ActionName))
                {
                    state.Lookup.Add(state.ActionName, new ActionInfo { UseParameterTypeKey = true, JsonReturnName = jsonReturnName });
                }

                state.Expect = ExpectActionName;
                return;
            }

            // creates a new request object
            objectName = objectName.Substring("new ".Length);
            mediatorIdx = objectName.IndexOfAny(new[] { '(', '{' }); // end of Request object name
            if (mediatorIdx == -1)
            {
                if (!line.EndsWith(".Request"))
                {
                    Console.Error.WriteLine("Could not find mediator in line:" + line);
                }
                else
                {
                    mediatorIdx = objectName.Length;
                }
            }
            objectName = objectName.Substring(0, mediatorIdx).Trim();
            if (!state.Lookup.ContainsKey(state.ActionName))
            {
                // Console.Error.WriteLine("Action name "+state.ActionName+" already exists from line: "+line);
                state.Lookup.Add(state.ActionName, new ActionInfo { ObjectName = objectName, JsonReturnName = jsonReturnName });
            }
            state.Expect = ExpectActionName;
        }
    }

    public class ActionDetails
    {
        public ActionDetails(MethodInfo action, Type requestType, Type responseType, Type controller)
        {
            Action = action;
            RequestType = requestType;
            ResponseType = responseType;
            Controller = controller;
        }

        public MethodInfo Action { get; set; }
        public Type RequestType { get; set; }
        public Type ResponseType { get; set; }
        public Type Controller { get; set; }
    }
}