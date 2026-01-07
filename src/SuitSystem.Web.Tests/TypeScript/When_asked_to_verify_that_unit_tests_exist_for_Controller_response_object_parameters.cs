using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TypeScript
{
    [TestFixture]
    public class When_asked_to_verify_that_unit_tests_exist_for_Controller_response_object_parameters : SubcutaneousIntegrationTestBase
    {
        private const string SuitsystemUiSrcTypescript = @"..\SuitSystem.Ui\src\TypeScript";

        [Test][Retry(2)]
        public void Should_have_tests_for_each_field_on_objects_returned_by_React_endpoints()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // this is a utility test, it should only run on dev box
            }

            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var testsDir = Path.Combine(webDir, @"..\SuitSystem.Tests.Slow");

            var slowTestsWithControllerPropertyAssertions = new UnitTestReader().ReadFrom(testsDir)
                .Where(x => x.Lines.Any(y => y.Contains("ControllerWrapper")))
                .Where(HasCheckedControllerActionResponseModelFields)
                .SelectMany(GetCheckedControllerActionResponseModelFields)
                .Select(x=>x.Replace("Subcutaneous","").Replace("ControllerWrapper","Controller"))
                .ToHashSet();

            var controllerActionPropertiesFromTypeScript = ReadTypeScriptProperties().ToList();

            var missing = controllerActionPropertiesFromTypeScript.Where(x => !slowTestsWithControllerPropertyAssertions.Contains(x)).ToList();
            if (missing.Any())
            {
                Assert.Fail("Tests are needed for the following "+missing.Count+" API response object properties:\n"+missing.Join("\n"));
            }
        }

        private static IEnumerable<string> ReadTypeScriptProperties()
        {
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var typescriptDir = Path.Combine(webDir, SuitsystemUiSrcTypescript);
            var files = Directory.GetFiles(typescriptDir, "*Controller*response.ts");
            foreach (var file in files)
            {
                var controllerAction = Path.GetFileNameWithoutExtension(file).Replace(".response","");
                if (controllerAction.StartsWith("UsersController") || // also used by angular
                    controllerAction.StartsWith("WorkingSetsController") ||
                    controllerAction.StartsWith("MenuController") ||
                    controllerAction.StartsWith("BatchesController"))
                {
                    continue;
                }
                if (controllerAction.Contains(".Download")) // file
                {
                    continue;
                }
                foreach (var p in ReadTypeScriptProperties(file, controllerAction))
                {
                    yield return p;
                }
            }
        }

        private static IEnumerable<string> ReadTypeScriptProperties(string file, string controllerAction)
        {
            var lines = File.ReadAllLines(file);
            if (!lines.Any())
            {
                yield break;
            }
            var dir = Path.GetDirectoryName(file);

            var baseTypes = new[] { "string", "int", "double", "float", "boolean", "Date", "number", "Object" }.ToHashSet();

            var classLines = lines.Where(x => x.Contains("export interface")).ToList();
            if (classLines.Count != 1)
            {
                yield break;
            }

            var classLine = classLines.Single();
            if (classLine.Contains("interface Alert {"))
            {
                yield break;
            }
            if (classLine.Contains(" ReactResponseListModel"))
            {
                yield break;
            }
            if (classLine.Contains(" ListModel {"))
            {
                yield break;
            }
            if (classLine.Contains(" RouteInfo {")) // file
            {
                yield break;
            }
            if (classLine.Contains(" StringListModel {"))
            {
                yield break;
            }
            if (classLine.Contains("ReactResponseModel"))
            {
                var itemLine = lines.Where(x => x.Contains(':') && !x.Contains("readonly ")).First(x => x.Contains("Item"));
                var parts = itemLine.Trim().Split(':');
                var type = parts.Last().TrimEnd(';').Split('|')[0].Trim();

                if (type != "string")
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    var typeDefinitionFile = Path.Combine(dir, type + ".ts");
                    var subProperties = ReadTypeScriptProperties(typeDefinitionFile, controllerAction).ToList();
                    foreach (var subProperty in subProperties)
                    {
                        yield return subProperty;
                    }
                }

                yield break;
            }

            foreach (var line in lines.Where(x => x.Contains(':') && !x.Contains("readonly ")))
            {
                var parts = line.Trim().Split(':');
                var propertyName = parts.First();
                if (propertyName == nameof(IHaveAlert.Alert) ||
                    propertyName == "Validation")
                {
                    continue;
                }

                var type = parts.Last().TrimEnd(';').Split('|')[0].Trim();
                if (type.Contains("["))
                {
                    yield return controllerAction + "." + propertyName;
                    continue; // don't descend into arrays
                }
                if (baseTypes.Contains(type))
                {
                    yield return controllerAction + "." + propertyName;
                    continue;
                }

                // ReSharper disable once AssignNullToNotNullAttribute
                var typeDefinitionFile = Path.Combine(dir, type + ".ts");
                if (!File.Exists(typeDefinitionFile))
                {
                    Assert.Fail("Could not find file "+typeDefinitionFile);
                }

                var subProperties = ReadTypeScriptProperties(typeDefinitionFile, controllerAction + "." + propertyName).ToList();
                foreach (var subProperty in subProperties)
                {
                    yield return subProperty;
                }
            }

            var extends = lines.Where(x => x.Contains("export interface") && x.Contains("extends")).ToList();
            if (extends.Count == 1)
            {
                var parts = extends.Single().Trim().Split(new []{'{', ' '}, StringSplitOptions.RemoveEmptyEntries);
                var extendedType = parts.Last();
                // ReSharper disable once AssignNullToNotNullAttribute
                var typeDefinitionFile = Path.Combine(dir, extendedType + ".ts");
                if (!File.Exists(typeDefinitionFile))
                {
                    Assert.Fail("Could not find type file for "+extendedType);
                }

                var subProperties = ReadTypeScriptProperties(typeDefinitionFile, controllerAction).ToList();
                foreach (var subProperty in subProperties)
                {
                    yield return subProperty;
                }
            }
        }

        private static IEnumerable<string> GetCheckedControllerActionResponseModelFields(UnitTestLines unitTestLines)
        {
            var controllerVariableLines = unitTestLines.Lines.Where(x => x.Contains("ControllerWrapper") && x.StartsWith("var ")).ToList();
            var variableNames = controllerVariableLines.Select(x => x.Split(' ')[1]).Distinct().ToList();
            var assertionLines = unitTestLines.Lines.Where(x => x.Contains(".Should")).ToList();
            var propertyAssertionLines = assertionLines.Where(x => variableNames.Any(y => x.StartsWith(y + "."))).ToList();

            var controllerActionAssignments = controllerVariableLines.Select(x => x.Split('(')[0]).ToList();
            foreach (var assignment in controllerActionAssignments)
            {
                var parts = assignment.Split(' ');
                var variableName = parts[1];
                var controllerAndAction = parts.Last();
                var itsPropertyAssertionLines = propertyAssertionLines.Where(x => x.StartsWith(variableName + ".")).ToList();
                foreach (var assertion in itsPropertyAssertionLines)
                {
                    parts = assertion.Split(' ');
                    var line = parts[0];
                    var dotIdx = line.IndexOf('.');
                    var propertyName = line.Substring(dotIdx + 1);
                    var shouldIndex = propertyName.IndexOf(".Should", StringComparison.CurrentCulture);
                    if (propertyName.Length == 0|| shouldIndex < 0)
                    {
                        continue; // object test -- i.e. getResult.ShouldNotBeNull()
                    }
                    propertyName = propertyName.Substring(0, shouldIndex);
                    if (propertyName.EndsWith(".Length"))
                    {
                        propertyName = propertyName.Replace(".Length", "");
                    }
                    if (propertyName.EndsWith(".Count"))
                    {
                        propertyName = propertyName.Replace(".Count", "");
                    }

                    var isAddress = propertyName.Contains("Address");
                    var isPhone = propertyName.Contains("Phone") || propertyName.Contains("Fax");
                    var isOffice = propertyName.Contains("Office");
                    if (propertyName.EndsWith("()")) // .Any(), .Count()
                    {
                        dotIdx = propertyName.LastIndexOf('.');
                        if (dotIdx == -1)
                        {
                            continue; // "IsSuccess()"
                        }

                        // var isAddress = propertyName.Contains("Address") && (propertyName.EndsWith("FormatUsingCommaSeparator()") || propertyName.Contains(nameof(Extensions.ReactUsAddressModelExtensions.ShouldBeEqualTo)));
                        propertyName = propertyName.Substring(0, dotIdx);
                    }

                    if (isAddress && (assertion.Contains(nameof(ReactUsAddressModelExtensions.ShouldBeEqualToAddress)) || assertion.Contains("FormatUsingCommaSeparator().ShouldBeEqualTo"))) 
                    {
                        foreach (var addressProperty in typeof(ReactUsAddressModel).GetProperties())
                        {
                            if (addressProperty.PropertyType == typeof(KeyAndDescriptionReactModel))
                            {
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name + ".Key";
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name + ".Description";
                            }
                            else
                            {
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name;
                            }
                        }
                    }

                    if (isAddress && assertion.Contains(nameof(ReactGlobalAddressModelWithCountyExtensions.ShouldBeEqualToAddress)))
                    {
                        foreach (var addressProperty in typeof(ReactGlobalAddressModelWithCounty).GetProperties())
                        {
                            if (addressProperty.PropertyType == typeof(KeyAndDescriptionReactModel))
                            {
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name + ".Key";
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name + ".Description";
                            }
                            else
                            {
                                yield return controllerAndAction + "." + propertyName + "." + addressProperty.Name;
                            }
                        }
                    }

                    if (isPhone && assertion.Contains(nameof(ReactPhoneModelExtensions.ShouldBeEqualToPhone))) 
                    {
                        foreach (var property in typeof(ReactPhoneModel).GetProperties())
                        {
                            yield return controllerAndAction + "." + propertyName + "." + property.Name;
                        }
                    }

                    if (isOffice && assertion.Contains(nameof(OfficeReactModelExtensions.ShouldBeEqualToOffice))) 
                    {
                        foreach (var officeProperty in typeof(OfficeReactModel).GetProperties())
                        {
                            if (officeProperty.PropertyType == typeof(ReactUsAddressModel))
                            {
                                foreach (var addressProperty in typeof(ReactUsAddressModel).GetProperties())
                                {
                                    if (addressProperty.PropertyType == typeof(KeyAndDescriptionReactModel))
                                    {
                                        yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + "." + addressProperty.Name + ".Key";
                                        yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + "." + addressProperty.Name + ".Description";
                                    }
                                    else
                                    {
                                        yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + "." + addressProperty.Name;
                                    }
                                }
                            }
                            else if (officeProperty.PropertyType == typeof(ReactPhoneModel))
                            {
                                foreach (var phoneProperty in typeof(ReactPhoneModel).GetProperties())
                                {
                                    yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + "." + phoneProperty.Name;
                                }
                            }
                            else if (officeProperty.PropertyType == typeof(KeyAndDescriptionReactModel))
                            {
                                yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + ".Key";
                                yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name + ".Description";
                            }
                            else
                            {
                                yield return controllerAndAction + "." + propertyName + "." + officeProperty.Name;
                            }
                        }
                    }


                    yield return controllerAndAction + "." + propertyName;
                }
            }
        }

        private static bool HasCheckedControllerActionResponseModelFields(UnitTestLines unitTestLines)
        {
            var controllerVariableLines = unitTestLines.Lines.Where(x => x.Contains("ControllerWrapper") && x.StartsWith("var ")).ToList();
            if (!controllerVariableLines.Any())
            {
                return false;
            }

            var variableNames = controllerVariableLines.Select(x => x.Split(' ')[1]).Distinct().ToList();

            var assertionLines = unitTestLines.Lines.Where(x => x.Contains(".Should")).ToList();
            var propertyAssertionLines = assertionLines.Where(x => variableNames.Any(y => x.StartsWith(y + "."))).ToList();
            return propertyAssertionLines.Any();
        }
    }
}