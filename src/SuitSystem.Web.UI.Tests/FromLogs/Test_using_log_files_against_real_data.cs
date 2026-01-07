using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using Newtonsoft.Json;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.Service.Mediator;
using SuitSystem.Core.Web.Service.NamedConstant;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.Actions;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.Actions.Dataload;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous.Logs;

namespace SuitSystem.Web.UI.Tests.FromLogs
{
    [TestFixture]
    public class Test_using_log_files_against_real_data
    {
        private static Dictionary<string, Type> _controllers;
        private static readonly HashSet<string> UnmatchedTypesSeen = new HashSet<string>();
        private static readonly HashSet<string> EndpointsSeenMissingType = new HashSet<string>();
        private static readonly Dictionary<string, Type> Mappings = new Dictionary<string, Type>();

        [SetUp]
        public void BeforeFirstTest()
        {
            Bootstrapper.Bootstrap();
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return;
            }

            var coreAssembly = Assembly.Load("SuitSystem.Core");
            var webAssembly = Assembly.Load("SuitSystem.Web");

            // Find all types in the "SuitSystem.Core.Web.Actions" namespace or its child namespaces
            var webAssemblyTypes = webAssembly.GetTypes();
            var types = coreAssembly.GetTypes().Concat(webAssemblyTypes)
                .Where(t => null != t.Namespace)
                .Where(t => t.Namespace.StartsWith("SuitSystem.Core.Web.Actions") || 
                            t.Namespace.StartsWith("SuitSystem.Web.Controllers.Actions"))
                .Where(t => t.Name == "Request")
                .ToList();
            foreach (var type in types)
            {
                var typeName = GetTypeNameFromQualifiedTypeName(type.FullName);
                Mappings.Add(typeName, type);
            }
            
            // handle Angular and React variants
            foreach (var type in types)
            {
                var typeName = GetTypeNameFromQualifiedTypeName(type.FullName);
                if (typeName.Contains("Angular+"))
                {
                    AddOrReplaceMapping(typeName.Replace("Angular+","+"), type);
                }
            }

            _controllers = webAssemblyTypes
                .Where(t => null != t.Namespace)
                .Where(t => t.Name.EndsWith("Controller"))
                .ToDictionary(x => x.Name);

            // ------ alphabetical special cases
            AddOrReplaceMapping("ConvertToSuitCaseTractModel+Request", typeof(ConvertToSuitCaseTractModel3.Request));
            AddOrReplaceMapping("CreateCaseFromSelectedPropertyAccountsAction+Request", typeof(CreateCaseFromSelectedPropertyAccountsAngular.Request));
            AddOrReplaceMapping("CreateLeadDocumentAction+Request", typeof(CreateLeadDocumentAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromAct1Action+Request", typeof(CreateMapoutFromAct1Angular.Request));
            AddOrReplaceMapping("CreateMapoutFromCapitalAppraisalGroupAction+Request", typeof(CreateMapoutFromCapitalAppraisalGroupAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromGdsAction+Request", typeof(CreateMapoutFromGdsAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromMavsiAction+Request", typeof(CreateMapoutFromMavsiAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromPAndAAction+Request", typeof(CreateMapoutFromPAndAAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromSouthwestDataAction+Request", typeof(CreateMapoutFromSouthwestDataAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromSpindleMediaAction+Request", typeof(CreateMapoutFromSpindleMediaAngular.Request));
            AddOrReplaceMapping("CreateMapoutFromTheSoftwareGroupAction+Request", typeof(CreateMapoutFromTheSoftwareGroupAngular.Request));
            AddOrReplaceMapping("CreateNonLeadDocumentAction+Request", typeof(CreateNonLeadDocumentAngular.Request));
            AddOrReplaceMapping("CreateOrUpdateCitationView+Request", typeof(CreateOrUpdateCitationAngular.Request));
            AddOrReplaceMapping("CreateParty+Request", typeof(CreateSuitCasePartyAngular.Request));
            AddOrReplaceMapping("CreateSuitCaseTractAction+Request", typeof(CreateSuitCaseTractAngular.Request));
            AddOrReplaceMapping("CreateSuitDocumentAction+Request", typeof(CreateUploadedDocumentAngular.Request));
            AddOrReplaceMapping("CreateTractCoPlaintiff+Request", typeof(CreateSuitCaseTractCoPlaintiffAngular.Request));
            AddOrReplaceMapping("CreateTracts+Request", typeof(CreateSuitCaseTractsAngular.Request));
            AddOrReplaceMapping("DeleteBatchAccount+Request", typeof(DeleteBatchAccountsAngular.Request));
            AddOrReplaceMapping("DeleteDefendantByIdAction+Request", typeof(DeleteDefendantByIdAngular.Request));
            AddOrReplaceMapping("DeleteTractByIdAction+Request", typeof(DeleteTractByIdAngular.Request));
            AddOrReplaceMapping("DeleteTractPropertyAccountByIdAction+Request", typeof(DeleteTractPropertyAccountByIdAngular.Request));
            AddOrReplaceMapping("DeleteTractCoPlaintiffAmountForYear+Request", typeof(DeleteSuitCaseTractCoPlaintiffAmountForYearAngular.Request));
            AddOrReplaceMapping("DeleteTractTaxRecordByIdAction+Request", typeof(DeleteTractTaxRecordByIdAngular.Request));
            AddOrReplaceMapping("EditSale+Request", typeof(GetSaleAngular.Request));
            AddOrReplaceMapping("GenerateNewAccountsListAction+Request", typeof(GenerateNewAccountsListAngular.Request));
            AddOrReplaceMapping("GenerateYearTotalsReportAction+Request", typeof(GenerateYearTotalsReportAngular.Request));
            AddOrReplaceMapping("GetCourtsForCounty3+Request", typeof(GetCourtsForCountyAngular.Request));
            AddOrReplaceMapping("GetDataloadList+Request", typeof(ListDataloadsAngular.Request));
            AddOrReplaceMapping("GetEFileTexasDocumentTypesAction+Request", typeof(GetEFileTexasDocumentTypesAngular.Request));
            AddOrReplaceMapping("GetEnterprisePropertyAccountModel+Request", typeof(GetEnterprisePropertyAccountDetailsAngular.Request));
            AddOrReplaceMapping("GetSaleCasesSaleModel+Request", typeof(ListSaleCasesAngular.Request));
            AddOrReplaceMapping("MergeTracts+Request", typeof(MergeSuitTractsAngular.Request));
            AddOrReplaceMapping("NormalizeSuitPlaintiffDisplayOrderNumbers+Request", typeof(NormalizeSuitCasePlaintiffDisplayOrderNumbersAngular.Request));
            AddOrReplaceMapping("OrderTracts+Request", typeof(OrderSuitTractsAngular.Request));
            AddOrReplaceMapping("PopulateBankruptcyCaseEditModel+Request", typeof(ConvertPacerTextToBankruptcyCaseAngular.Request));
            AddOrReplaceMapping("PopulateTractFromBatchPropertyAccountAction+Request", typeof(PopulateTractFromBatchPropertyAccountAngular.Request));
            AddOrReplaceMapping("PutDataloadOnlineAction+Request", typeof(PutDataloadOnlineAngular.Request));
            AddOrReplaceMapping("SaveCaseHistoryComment+Request", typeof(CreateCaseHistoryCommentAngular.Request));
            AddOrReplaceMapping("SaveNewJurisdiction+Request", typeof(CreateJurisdictionAngular.Request));
            AddOrReplaceMapping("SaveNewSubjurisdiction+Request", typeof(CreateSubjurisdictionAngular.Request));
            AddOrReplaceMapping("SaveNewWorkingSet+Request", typeof(CreateWorkingSetAngular.Request));
            AddOrReplaceMapping("ShowWorkingSetInfo+Request", typeof(ListWorkingSetsAngular.Request));
            AddOrReplaceMapping("SortTracts+Request", typeof(SortSuitTractsAngular.Request));
            AddOrReplaceMapping("SplitTracts+Request", typeof(SplitSuitTractsAngular.Request));
            AddOrReplaceMapping("UpdateParty+Request", typeof(UpdateSuitCasePartyAngular.Request));
            AddOrReplaceMapping("UpdateSuitCaseTractAction+Request", typeof(UpdateSuitCaseTractAngular.Request));
            AddOrReplaceMapping("UpdateTract+Request", typeof(UpdateSuitCaseTractAngular.Request));
            AddOrReplaceMapping("UpdateTractCoPlaintiff+Request", typeof(UpdateSuitCaseTractCoPlaintiffAngular.Request));
            AddOrReplaceMapping("UpdateTractCoPlaintiffAmounts+Request", typeof(UpdateSuitCaseTractCoPlaintiffAmountsAngular.Request));

            // ------ alphabetical models
            Mappings.Add("AddAttachmentModel", typeof(AddAttachmentModel));
            Mappings.Add("CourtsForCountyByIdModel", typeof(CourtsForCountyByIdModel));
            Mappings.Add("CustomServiceContactModel", typeof(CustomServiceContactModel));
            Mappings.Add("DataloadAct1VerifyModel", typeof(DataloadAct1VerifyModel));
            Mappings.Add("DataloadCapitalAppraisalGroupVerifyModel", typeof(DataloadCapitalAppraisalGroupVerifyModel));
            Mappings.Add("DataloadGdsVerifyModel", typeof(DataloadGdsVerifyModel));
            Mappings.Add("DataloadMavsiVerifyModel", typeof(DataloadMavsiVerifyModel));
            Mappings.Add("DataloadSouthwestDataVerifyModel", typeof(DataloadSouthwestDataVerifyModel));
            Mappings.Add("DataloadSpindleMediaVerifyModel", typeof(DataloadSpindleMediaVerifyModel));
            Mappings.Add("DataloadTheSoftwareGroupVerifyModel", typeof(DataloadTheSoftwareGroupVerifyModel));
            Mappings.Add("DeleteModelWithIntId", typeof(DeleteModelWithIntId));
            Mappings.Add("DocumentGenerationRequestModel", typeof(DocumentGenerationRequestModel));
            Mappings.Add("DocumentSelectorComponentModel", typeof(DocumentSelectorComponentModel));
            Mappings.Add("DocumentSelectorModel2", typeof(DocumentSelectorModel2));
            Mappings.Add("EFileTexasFilingRequestModel", typeof(EFileTexasFilingRequestModel));
            Mappings.Add("EFilingAttorneyModel", typeof(EFilingAttorneyModel));
            Mappings.Add("EFilingConfigurationModel", typeof(EFilingConfigurationModel));
            Mappings.Add("EFilingPartyModel", typeof(EFilingPartyModel));
            Mappings.Add("ErrorReport", typeof(ErrorReport));
            Mappings.Add("FileDownloadModel2", typeof(FileDownloadModel2));
            Mappings.Add("ModelWithIntId", typeof(ModelWithIntId));
            Mappings.Add("ModelWithSuitCaseIdentifier", typeof(RefreshEFileTexasFilingEnvelopeAngular.Request));
            Mappings.Add("NewEFilingModel", typeof(NewEFilingModel));
            Mappings.Add("NoticeOfTrialDocumentGenerationModel", typeof(NoticeOfTrialDocumentGenerationModel));
            Mappings.Add("NoticeOfTrialDocumentGenerationComponentModel", typeof(NoticeOfTrialDocumentGenerationComponentModel));
            Mappings.Add("SaleDocumentGenerationComponentModel", typeof(SaleDocumentGenerationComponentModel));
            Mappings.Add("SaleDocumentGenerationModel", typeof(SaleDocumentGenerationModel));
            Mappings.Add("SelectedEFilingCodes", typeof(SelectedEFilingCodes));
            Mappings.Add("StatisticRequestComponentModel", typeof(StatisticRequestComponentModel));
            Mappings.Add("StatisticRequestModel", typeof(StatisticRequestModel));
            Mappings.Add("SubstantialListRequestModel", typeof(SubstantialListRequestModel));
            Mappings.Add("SuitCaseIdentifier", typeof(string));
            Mappings.Add("SuitCaseSearchModel", typeof(SuitCaseSearchModel));

            // ------ built in
            Mappings.Add("Int32", typeof(int));
            Mappings.Add("String", typeof(string));

            "ignore-user-is-waiting-for-real-data-test".TryGetBoolFromSessionStorage(true);
        }

        private void AddOrReplaceMapping(string key, Type type)
        {
            Mappings[key] = type;
        }

        [CanBeNull]
        private static Type GetNewType(LogAction logAction, LogFileUtility.LogInfo logInfo)
        {
            // ----- normal cases
            var oldTypeName = logAction.ModelType;
            var typeName = GetTypeNameFromQualifiedTypeName(oldTypeName);
            if (Mappings.TryGetValue(typeName, out var type))
            {
                return type;
            }

            if (!UnmatchedTypesSeen.Contains(oldTypeName))
            {
                Console.Error.WriteLine("No match configured for: " + oldTypeName + " for action " + logInfo.Action);
                var newType = Type.GetType(oldTypeName);
                Mappings.Add(typeName, newType);
                return newType;
            }

            return null;
        }

        private static string GetTypeNameFromQualifiedTypeName(string oldTypeName)
        {
            return oldTypeName.Split(',')[0].Split('.').Last();
        }

        private static readonly HashSet<string> tooSlow = new HashSet<string>();

        [Test]
        [Ignore("manual")]
        public void Smoke_test()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return;
            }

            if (!USE_MEDIATOR)
            {
                if (IoCUtility.HasNestedContainer)
                {
                    IoCUtility.Container.Dispose();
                    IoCUtility.SetNestedContainer(null);
                }

                IoCUtility.MainContainer?.Dispose();
                IoCUtility.SetMainContainer(null);
            }

            // tooSlow.Add("BankruptcyCase/ShowTaxes"); // can query lots of data from RavenDB if the account isn't found by load
            tooSlow.Add("BankruptcyCase/UpdateTaxes"); // can query lots of data from RavenDB if the account isn't found by load
            tooSlow.Add("BankruptcySearch/GenerateAllAdvancedCasesSearchCsvFile"); // queries lots of data from RavenDB
            tooSlow.Add("BTotals/Generate"); // queries lots of data from RavenDB
            // tooSlow.Add("Case/ShowTaxes"); // can query lots of data from RavenDB if the account isn't found by load
            // tooSlow.Add("Case/UpdateTaxes"); // can query lots of data from RavenDB if the account isn't found by load
            tooSlow.Add("EFileTexasFilingEnvelopes/Edit"); // calls efiletexas
            tooSlow.Add("EFileTexasFilingEnvelopes/New"); // calls efiletexas
            tooSlow.Add("EFileTexasFilingEnvelopes/Refresh"); // calls efiletexas
            tooSlow.Add("EFileTexasFilingEnvelopes/SubmitEnvelope"); // calls efiletexas
            tooSlow.Add("JudgmentDocumentGeneration/Generate"); // can query lots of data from RavenDB
            tooSlow.Add("Search/GenerateAdvancedCaseSearchLinePerCaseCsvFile"); // can query lots of data from RavenDB
            tooSlow.Add("Search/GenerateAdvancedCaseSearchWordFile"); // can query lots of data from RavenDB
            tooSlow.Add("Search/Search"); // can query lots of data from RavenDB
            tooSlow.Add("Statistics/DisplaySummary"); // can query lots of data from RavenDB
            tooSlow.Add("SubstantialList/GenerateAccountExport"); // can query lots of data from RavenDB
            // tooSlow.Add("Statistics/GenerateBankruptcyStatusStatistics"); // can query lots of data from RavenDB
            tooSlow.Add("Statistics/GenerateMassMailDetailStatistics"); // can query lots of data from RavenDB
            tooSlow.Add("Statistics/GenerateMassMailSummaryStatistics"); // can query lots of data from RavenDB
            tooSlow.Add("Statistics/GenerateSuitSummaryStatistics"); // can query lots of data from RavenDB
            // tooSlow.Add("StateCourts/Configure"); // has a 2nd field not saved in the log file
            tooSlow.Add("SubstantialList/GenerateSubstantialList"); // can query lots of data from RavenDB
            tooSlow.Add("SubstantialList/GenerateTaxRecordsInMapoutFormat"); // can query lots of data from RavenDB
            tooSlow.Add("SubstantialList/Search"); // can query lots of data from RavenDB
            tooSlow.Add("TaxWarrantDocumentGeneration/Generate"); // can query lots of data from RavenDB
            tooSlow.Add("TeaReport/ListErrors"); // can query lots of data from RavenDB

            // pick a date and restore the end-of-day ravendb and sql server backups
            // then get the suitsystem.log files for that date and put them in a known location
            const string logFileDirectory = @"c:\temp\logs";
            // LogInfo
            
            // read the log files in date order - easy to do since the file names start with: yyyyMMdd_HHmmss_tic
            var files = Directory.GetFiles(logFileDirectory, "*.log")
                .Where(x=> Path.GetFileNameWithoutExtension(x).StartsWith("2"))
                .OrderBy(x=>x)
                .ToList();
            Console.Error.WriteLine("Found "+files.Count+" log files");
            
            var numExecuted = 0;
            var seen = new HashSet<string>();
            
            foreach (var file in files)
            {
                if (file.EndsWith(".error.log"))
                {
                    DeleteFile(file); // critical error log
                    continue;
                }
                // Console.Error.WriteLine("- "+file);
                var logInfo = new LogFileUtility.LogInfo(file);
                var content = File.ReadAllText(file);
                var logAction = (LogAction)new JsonReaderWriter().DeserializeFromString(content, typeof(LogAction));
                if (string.IsNullOrEmpty(logAction.ModelType))
                {
                    DeleteFile(file);
                    if (!EndpointsSeenMissingType.Add(logInfo.Action))
                    {
                        continue;
                    }

                    // Console.Error.WriteLine("ModelType missing in "+ Path.GetFileNameWithoutExtension(file));
                    continue;
                }

                if (logAction.ControllerName == "Dashboard")
                {
                    DeleteFile(file); // developer functions - modifies ravendb data, exports, imports, etc
                    continue;
                }

                if (logAction.ControllerName.StartsWith("Litigation"))
                {
                    DeleteFile(file); // functionality removed in 2024
                    continue;
                }

                if (!_controllers.TryGetValue(logAction.ControllerName + "Controller", out var controllerType))
                {
                    if (logAction.ControllerName == "case")
                    {
                        logAction.ControllerName = "Case";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else if (logAction.ControllerName == "bankruptcyAttorneys")
                    {
                        logAction.ControllerName = "BankruptcyAttorneys";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else if (logAction.ControllerName == "bankruptcyCase")
                    {
                        logAction.ControllerName = "BankruptcyCase";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else if (logAction.ControllerName == "BankruptcyClaimAgents")
                    {
                        logAction.ControllerName = "CommonClaimsAgentsReact";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else if (logAction.ControllerName == "massMail")
                    {
                        logAction.ControllerName = "MassMail";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else if (logAction.ControllerName == "workOrders")
                    {
                        logAction.ControllerName = "WorkOrders";
                        _controllers.TryGetValue(logAction.ControllerName + "Controller", out controllerType);
                    }
                    else
                    {
                        Console.Error.WriteLine("** error: No controller named " + logAction.ControllerName + "Controller" + " for " + file);
                        continue;
                    }
                }
                if (logAction.ControllerName == "CommentsReact" && logAction.ActionName == "List")
                {
                    DeleteFile(file); // incorrectly complains about: no index with 'DomainEntityCommentSearchIndex' name.
                    continue;
                }
                if (logAction.ControllerName == "ErrorReporting" && logAction.ActionName == "Report")
                {
                    DeleteFile(file);
                    continue;
                }

                if (logAction.ActionDate.ToDateTime() < new DateTime(2025, 8, 7))
                {
                    if (logAction.ControllerName == "BankruptcyCaseReact" && // method renamed to RemoveMultipleSuitsFromBankruptcyCase and fields changed
                        logAction.ActionName == "RemoveSuitFromBankruptcyCase")
                    {
                        DeleteFile(file);
                        continue;
                    }

                    if (logAction.ControllerName == "UpdateBankruptcyClaimAgent" && logAction.ActionName == "Create")
                    {
                        DeleteFile(file);
                        continue;
                    }
                    if (logAction.ControllerName == "UpdateBankruptcyClaimAgent" && logAction.ActionName == "Update")
                    {
                        DeleteFile(file);
                        continue;
                    }
                }

                if (logAction.ActionDate.ToDateTime() < new DateTime(2024, 11, 13))
                {
                    if (logAction.ControllerName == "LetterTemplates" ||
                        logAction.ControllerName == "MassMail" ||
                        logAction.ControllerName == "MassMailDefaults" ||
                        logAction.ControllerName == "WorkOrders" ||
                        logAction.ControllerName == "WorkOrderEvents")
                    {
                        DeleteFile(file); // api has changed
                        continue;
                    }

                    if (logAction.ControllerName == "LetterDocumentGeneration" && // known bug in release -- Error converting value 0 to type
                        logAction.ActionName == "Generate")
                    {
                        DeleteFile(file);
                        continue;
                    }
                    
                    if (logAction.ControllerName == "BankruptcyPropertyAccount" &&  // known bug in release -- is not valid for Property Type
                        logAction.ActionName == "Save")
                    {
                        DeleteFile(file);
                        continue;
                    }
                }

                var matchingAction = controllerType.GetMethods().FirstOrDefault(x => x.Name == logAction.ActionName);
                if (matchingAction is null)
                {
                    if (logAction.ControllerName == "BankruptcyClaimantsReact" && logAction.ActionName == "GetClaimantJurisdictionsForBankruptcy")
                    {
                        matchingAction = controllerType.GetMethods().FirstOrDefault(x => x.Name == "GetPotentialClaimantJurisdictionsForBankruptcy");
                    }
                    if (logAction.ControllerName == "Case" && logAction.ActionName == "updateParties")
                    {
                        matchingAction = controllerType.GetMethods().FirstOrDefault(x => x.Name == "UpdateParties");
                    }

                    if (matchingAction is null)
                    {
                        Console.Error.WriteLine("** error: No controller " + logAction.ControllerName + "Controller" + " does not have action " + logAction.ActionName + " for " + file);
                        continue;
                    }
                }

                var actionParameters = matchingAction.GetParameters();
                if (actionParameters.Length == 0)
                {
                    DeleteFile(file); // no parameters, nothing to do here
                    continue;
                }

                var modelJson = GetModelJson(content);
                var type = GetNewType(logAction, logInfo);
                if (type is null)
                {
                    DeleteFile(file);
                    continue;
                }

                object model;
                if (type.Name == "Request")
                {
                    try
                    {
                        model = new JsonReaderWriter().DeserializeFromString(modelJson, type);
                    }
                    catch (Exception exception)
                    {
                        if (!seen.Add(logAction.ControllerName + "/" + logAction.ActionName))
                        {
                            continue;
                        }
                        Console.Error.WriteLine("** error: " + file);
                        // Console.Error.WriteLine("** modelJson: "+modelJson);
                        Console.Error.WriteLine(exception);
                        continue;
                    }
                }
                else
                {

                    model = GetAlternateModel(modelJson, logAction, logInfo, content);
                    if (model is null)
                    {
                        if (!seen.Add(logAction.ControllerName + "/" + logAction.ActionName))
                        {
                            continue;
                        }

                        Console.Error.WriteLine("** could not get model for: " + file);
                        continue;
                    }
                }

                numExecuted++;

                // for slow actions just perform the validation check
                if (tooSlow.Contains(logAction.ControllerName+"/"+logAction.ActionName))
                {
                    if (model is IRequest request)
                    {
                        if (!request.IsValidRequest(out var alert))
                        {
                            Console.Error.WriteLine("** error: " + alert.Text+" -- " + file);
                        }
                    }
                    DeleteFile(file); // waits for mp to generate a word doc
                    continue;
                }

                try
                {
                    model.ShouldNotBeNull();

                    CallMediator(model, modelJson, actionParameters.Length == 1 && actionParameters.First().ParameterType == typeof(string), file, logAction);
                }
                catch (Exception exception)
                {
                    if (!seen.Add(logAction.ControllerName + "/" + logAction.ActionName))
                    {
                        continue;
                    }

                    if (logAction.ControllerName == "MassMail" && logAction.ActionName == "Generate")
                    {
                        if (exception.Message.Contains("Path cannot be the empty string or all whitespace."))
                        {
                            // happens because the test environment does not define _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.MassMailDirectory);
                            DeleteFile(file);
                            continue;
                        }
                    }
                    
                    Console.Error.WriteLine("** error: "+file);
                    // Console.Error.WriteLine("** modelJson: "+modelJson);
                    Console.Error.WriteLine(exception);
                    // throw;
                }

                if (0 == numExecuted % 1000)
                {
                    Console.Error.WriteLine("Executed " + numExecuted);
                }
            }

            Console.Error.WriteLine("Executed "+numExecuted);
        }

        [CanBeNull]
        private static object GetAlternateModel(string modelJson, LogAction logAction, LogFileUtility.LogInfo logInfo, string content)
        {
            // case where model object was replaced with a mediator request
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "SendLastAction")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SendBankruptcyLastActionsAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetCaseCategories")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasCaseCategoriesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetCaseTypes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasCaseTypesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetDamageAmountTypes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasDamageAmountTypesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetDocumentTypes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasDocumentTypesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetFilerTypeCodes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasFilerTypeCodesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetFilingCodes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasFilingCodesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetPartyTypes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasPartyTypesAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasCodes" && logAction.ActionName == "GetRemedyTypes")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetEFileTexasRemedyTypesAngular.Request));
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "CopyEFilingConfiguration")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(CopyEFilingConfigurationAngular.Request));
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "ClearFilingCodeConfiguration")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(ClearFilingCodeConfigurationAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "AddServiceContact")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(AddCustomServiceContactAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "Cancel")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(CancelEFileTexasFilingEnvelopeAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "ChangeStatusToCancelled")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "DeleteEnvelope")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DeleteEFileTexasCaseFilingEnvelopeByIdAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "SaveLeadDocument")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(CreateLeadDocumentAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "SaveNonLeadDocument")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(CreateNonLeadDocumentAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "SubmitEnvelope")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SubmitEFileTexasFilingEnvelopeAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "UpdateFilingComment")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(UpdateEFileTexasFilingEnvelopeCommentAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "UpdateServiceAttorney")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(UpdateEFileTexasFilingEnvelopeServiceContactAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "UpdateSubsequentFilingParticipant")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilings" && logAction.ActionName == "GetCourtsForCounty")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(GetCourtsForCountyAngular.Request));
            }
            if (logAction.ControllerName == "EFileTexasFilings" && logAction.ActionName == "Search")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SearchEFileTexasFilingsAngular.Request));
            }
            if (logAction.ControllerName == "Search" && logAction.ActionName == "SearchCases")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(AdvancedSearchSuitCases.Request));
            }
            if (logAction.ControllerName == "Search" && logAction.ActionName == "SearchCitations")
            {
                return new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SearchSuitCaseDefendantCitations.Request));
            }


            // places where the json is a raw string or int and the controller action wraps it
            if (logAction.ControllerName == "Answers" && logAction.ActionName == "Delete")
            {
                return new DeleteAnswerByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Answers" && logAction.ActionName == "Edit")
            {
                return new GetAnswerAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Answers" && logAction.ActionName == "New")
            {
                return new SetupAnswerAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneys" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyAttorneyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneys" && logAction.ActionName == "GetCommonBankruptcyAttorney")
            {
                return new GetCommonBankruptcyAttorneyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneys" && logAction.ActionName == "Delete")
            {
                return new DeleteBankruptcyAttorneyByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneys" && logAction.ActionName == "New")
            {
                return new SetupBankruptcyAttorneyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneysReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyAttorneyReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyAttorneysReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyAttorneysReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "Delete")
            {
                return new DeleteBankruptcyCaseByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "Details")
            {
                return new GetBankruptcyCaseViewModelAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyCaseAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "ShowTaxes")
            {
                return new SetupUpdateBankruptcyTaxesAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCase" && logAction.ActionName == "ShowUploadFiles")
            {
                return new ShowBankruptcyUploadFilesAngular.Request { Id = modelJson, SortBy = new SortModel().SortBy};
            }
            if (logAction.ControllerName == "BankruptcyCaseHistory" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyCaseHistoryAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCaseHistoryReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyCaseHistoryReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCaseReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyCaseReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCaseReact" && logAction.ActionName == "ListLinkedSuits")
            {
                return new ListSuitCasesLinkedToBankruptcyCaseReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyCaseReact" && logAction.ActionName == "SendLastAction")
            {
                return new SendBankruptcyLastActionsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyClaimantsReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyClaimantReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyClaimantsReact" && logAction.ActionName == "GetClaimantJurisdictionsForBankruptcy")
            {
                return new GetBankruptcyPotentialClaimantJurisdictionsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyClaimantsReact" && logAction.ActionName == "GetPotentialClaimantJurisdictionsForBankruptcy")
            {
                return new GetBankruptcyPotentialClaimantJurisdictionsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyClaimantsReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyClaimantsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyClaimsAgentsReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyClaimsAgentReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyDebtorOtherBusinessNamesReact" && logAction.ActionName == "Get")
            {
                return new GetDebtorOtherBusinessNamesReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyFilesReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyFilesReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyParticipantsReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyParticipantReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyParticipantsReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyParticipantsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyPropertyAccount" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyPropertyAccountAngularModel.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyPropertyAccount" && logAction.ActionName == "New")
            {
                return new GetNewBankruptcyTractPropertyAccountViewModelAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyPropertyAccountsReact" && logAction.ActionName == "DeleteTaxRecord")
            {
                return new DeleteBankruptcyPropertyAccountTaxRecordReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyPropertyAccountsReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyPropertyAccountReactModel.Request(modelJson, new CalculationDate(08, 2025));
            }
            if (logAction.ControllerName == "BankruptcyPropertyAccountsReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyTractPropertyAccountsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTract" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTract" && logAction.ActionName == "List")
            {
                return new GetBankruptcyActiveTractListViewAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTract" && logAction.ActionName == "ListCaseAccounts")
            {
                return new GetBankruptcyTractsMergeViewAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTract" && logAction.ActionName == "ListTractAccounts")
            {
                return new GetBankruptcyTractSplitViewAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTract" && logAction.ActionName == "New")
            {
                return new SetupBankruptcyCaseTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTractsReact" && logAction.ActionName == "Get")
            {
                return new GetBankruptcyTractReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTractsReact" && logAction.ActionName == "GetBatchAccountsNotOnBankruptcy")
            {
                return new GetBatchAccountsNotOnBankruptcyReact.Request(modelJson);
            }
            if (logAction.ControllerName == "BankruptcyTractsReact" && logAction.ActionName == "List")
            {
                return new ListBankruptcyCaseTractsReact.Request(modelJson);
            }
            if (logAction.ControllerName == "Batches" && logAction.ActionName == "Edit")
            {
                return new GetBatchAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Case" && logAction.ActionName == "Details")
            {
                return new GetSuitCaseDetailsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Case" && logAction.ActionName == "Edit")
            {
                return new GetSuitCaseAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Case" && logAction.ActionName == "New")
            {
                return new SetupSuitCaseAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Case" && logAction.ActionName == "ShowTaxes")
            {
                return new SetupUpdateSuitTaxesAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Case" && logAction.ActionName == "ShowUploadFiles")
            {
                return new ShowSuitCaseFilesAngular.Request { Id = modelJson };
            }
            if (logAction.ControllerName == "CaseFee" && logAction.ActionName == "Edit")
            {
                return new GetCaseFeeAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CaseFee" && logAction.ActionName == "New")
            {
                return new SetupCaseFeeAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CaseHistory" && logAction.ActionName == "Edit")
            {
                return new GetCaseHistoryAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CaseSet" && logAction.ActionName == "Edit")
            {
                return new GetNormalWorkingSetAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CaseSet" && logAction.ActionName == "ShowTaxes")
            {
                return new ShowCaseSetUpdateTaxes.Request(modelJson);
            }
            if (logAction.ControllerName == "Citations" && logAction.ActionName == "Delete")
            {
                return new DeleteCitationByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Citations" && logAction.ActionName == "Edit")
            {
                return new GetCitationAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Claimant" && logAction.ActionName == "Delete")
            {
                return new DeleteBankruptcyClaimantByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Claimant" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyClaimantAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Claimant" && logAction.ActionName == "GetRelatedJurisdictions")
            {
                return new GetBankruptcyClaimantJurisdictionsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Claimant" && logAction.ActionName == "New")
            {
                return new SetupNewBankruptcyCaseClaimant.Request(modelJson);
            }
            if (logAction.ControllerName == "Clerks" && logAction.ActionName == "Get")
            {
                return new GetClerk.Request(modelJson);
            }
            if (logAction.ControllerName == "CommentsReact" && logAction.ActionName == "List")
            {
                return new ListDomainEntityComments.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonClaimsAgentsReact" && logAction.ActionName == "Get")
            {
                return new GetCommonClaimsAgentReact.Request(modelJson);
            }
            if (logAction.ControllerName == "CauseList" && logAction.ActionName == "List")
            {
                return new ListCauseLists.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonBankruptcyTrustees" && logAction.ActionName == "Get")
            {
                return new GetEditCommonBankruptcyTrusteeViewModel.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonBankruptcyTrustees" && logAction.ActionName == "GetInfoToPopulateNewTrustee")
            {
                return new GetEditCommonBankruptcyTrusteeViewModel.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonDefendants" && logAction.ActionName == "Edit")
            {
                return new GetCommonDefendantAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonDefendants" && logAction.ActionName == "GetCommonServicePartyInfo")
            {
                return new GetCommonServicePartyInfoAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "CommonDefendants" && logAction.ActionName == "PrepareDefendantFileToDownload")
            {
                var model = (FileDownloadModel2)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(FileDownloadModel2));
                model.ShouldNotBeNull();
                return new PrepareToDownloadFile.Request(nameof(CommonDefendantFile), model);
            }
            if (logAction.ControllerName == "CommonDefendants" && logAction.ActionName == "ListFiles")
            {
                return new ListCommonDefendantFilesAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Counties" && logAction.ActionName == "ConfigureCourts")
            {
                return new GetConfigureCourtsForCountyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Counties" && logAction.ActionName == "Edit")
            {
                return new GetCountyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Counties" && logAction.ActionName == "EditEFilingConfig")
            {
                return new GetEFilingConfigAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "Edit")
            {
                return new GetDataloadAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "GenerateTheSoftwareGroupSplits")
            {
                var model = (DataloadTheSoftwareGroupVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadTheSoftwareGroupVerifyModel));
                model.ShouldNotBeNull();
                return new GenerateSplitAccountsFileForTheSoftwareGroupAngular.Request(model.FileName, model.JurisdictionKey);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "GetSpindleMediaSplitAccountsFileList")
            {
                var model = (DataloadSpindleMediaVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadSpindleMediaVerifyModel));
                return new GetSpindleMediaSplitAccountsFileDropDownListAngular.Request(model.SplitAccountsFile?.SelectedValue?.Key);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "GetTheSoftwareGroupSplitAccountsFileList")
            {
                var model = (DataloadSpindleMediaVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadSpindleMediaVerifyModel));
                return new GetTheSoftwareGroupSplitAccountsFileDropDownListAngular.Request(model.SplitAccountsFile?.SelectedValue?.Key);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "NewAccounts")
            {
                return new GetDataloadFileNewAccountsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "PropertyTypeBaseTaxDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var propertyTypeCode = parts[1];
                return new GetPropertyTypeBaseTaxDifferencesAngular.Request(fileName, propertyTypeCode, false);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "PropertyTypeBaseTaxIncreases")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var propertyTypeCode = parts[1];
                return new GetPropertyTypeBaseTaxDifferencesAngular.Request(fileName, propertyTypeCode, true);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "PropertyTypeOwnerDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var propertyTypeCode = parts[1];
                return new GetPropertyTypeOwnerDifferencesAngular.Request(fileName, propertyTypeCode);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "PropertyTypeLegalDescriptionDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var propertyTypeCode = parts[1];
                return new GetPropertyTypeLegalDescriptionDifferencesAngular.Request(fileName, propertyTypeCode);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "ReVerify")
            {
                return new ReVerifyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "SubjurisdictionBaseTaxIncreases")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
                return new GetSubjurisdictionBaseTaxDifferencesAngular.Request(fileName, subjurisdictionCode, true);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "SubjurisdictionLegalDescriptionDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
                return new GetSubjurisdictionLegalDescriptionDifferences.Request(fileName, subjurisdictionCode);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "SubjurisdictionOwnerDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
                return new GetSubjurisdictionOwnerDifferencesAngular.Request(fileName, subjurisdictionCode);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "TaxYearBaseTaxDifferences")
            {
                var parts = modelJson.Split('|');
                var fileName = parts[0];
                var taxYear = parts[1];
                return new GetTaxYearBaseTaxDifferencesAngular.Request(fileName, taxYear, false);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "Verify")
            {
                return new VerifyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyAct1")
            {
                var model = (DataloadCapitalAppraisalGroupVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadCapitalAppraisalGroupVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyAct1DataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyCapitalAppraisalGroup")
            {
                var model = (DataloadCapitalAppraisalGroupVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadCapitalAppraisalGroupVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyCapitalAppraisalGroupDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyGds")
            {
                var model = (DataloadGdsVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadGdsVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyGdsDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyMavsi")
            {
                var model = (DataloadMavsiVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadMavsiVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyMavsiDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyPAndA")
            {
                var model = (DataloadAct1VerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadAct1VerifyModel));
                model.ShouldNotBeNull();
                return new VerifyPAndADataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifySouthwestData")
            {
                var model = (DataloadSouthwestDataVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadSouthwestDataVerifyModel));
                model.ShouldNotBeNull();
                return new VerifySouthwestDataDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.MapYear9999To?.SelectedValue?.Key);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifySpindleMedia")
            {
                var model = (DataloadSpindleMediaVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadSpindleMediaVerifyModel));
                model.ShouldNotBeNull();
                return new VerifySpindleMediaDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.SplitAccountsFile?.SelectedValue?.Key);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifySpindleMediaSplitAccountsFile")
            {
                var model = (DataloadSpindleMediaVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadSpindleMediaVerifyModel));
                model.ShouldNotBeNull();
                return new VerifySpindleMediaSplitAccountsFileAngular.Request(model.SplitAccountsFile);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyTheSoftwareGroup")
            {
                var model = (DataloadTheSoftwareGroupVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadTheSoftwareGroupVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyTheSoftwareGroupDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.SplitAccountsFile?.SelectedValue?.Key);
            }
            if (logAction.ControllerName == "Dataload" && logAction.ActionName == "VerifyTheSoftwareGroupSplitAccountsFile")
            {
                var model = (DataloadTheSoftwareGroupVerifyModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DataloadTheSoftwareGroupVerifyModel));
                model.ShouldNotBeNull();
                return new VerifyTheSoftwareGroupSplitAccountsFileAngular.Request(model.SplitAccountsFile);
            }
            if (logAction.ControllerName == "DebtorOtherBusinessNames" && logAction.ActionName == "Edit")
            {
                return new GetDebtorOtherBusinessNameAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Defendants" && logAction.ActionName == "Edit")
            {
                return new GetSuitCaseDefendantAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Defendants" && logAction.ActionName == "ListActive")
            {
                return new ListActiveDefendantsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Defendants" && logAction.ActionName == "ListInactive")
            {
                return new ListInactiveDefendantsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Defendants" && logAction.ActionName == "New")
            {
                return new SetupSuitDefendantAngularModel.Request(modelJson);
            }
            if (logAction.ControllerName == "DismissalAndReleaseDocumentGeneration" && logAction.ActionName == "Generate")
            {
                var model = (DocumentGenerationRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DocumentGenerationRequestModel));
                model.ShouldNotBeNull();
                return new GenerateDismissalDocument.Request(model);
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "PasteFilingCodeConfigurations")
            {
                var model = (SelectedEFilingCodes)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SelectedEFilingCodes));
                model.ShouldNotBeNull();
                return new PasteFilingCodeConfigurationsAngular.Request(model);
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "PastePartyConfigurations")
            {
                var model = (SelectedEFilingCodes)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SelectedEFilingCodes));
                model.ShouldNotBeNull();
                return new PastePartyConfigurationsAngular.Request(model);
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "SaveFilingCodeConfiguration")
            {
                var model = (SelectedEFilingCodes)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SelectedEFilingCodes));
                model.ShouldNotBeNull();
                return new SaveFilingCodeConfigurationAngular.Request(model);
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "SaveEFilingConfiguration")
            {
                var model = (EFilingConfigurationModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(EFilingConfigurationModel));
                model.ShouldNotBeNull();
                return new SaveEFilingConfigurationAngular.Request(model);
            }
            if (logAction.ControllerName == "EFilingConfigurations" && logAction.ActionName == "SavePartyConfiguration")
            {
                var model = (SelectedEFilingCodes)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SelectedEFilingCodes));
                model.ShouldNotBeNull();
                return new SavePartyConfigurationAngular.Request(model);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "DeleteDocumentFiling")
            {
                var model = (DeleteModelWithIntId)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DeleteModelWithIntId));
                model.ShouldNotBeNull();
                return new DeleteEFileTexasFilingEnvelopeDocumentFilingAngular.Request(model);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "DownloadFile")
            {
                var model = (ModelWithIntId)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(ModelWithIntId));
                model.ShouldNotBeNull();
                return new TriggerDownloadEFilingFileAngular.Request(model);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "DeleteNonLeadDocument")
            {
                var model = (ModelWithIntId)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(ModelWithIntId));
                model.ShouldNotBeNull();
                return new DeleteEFileTexasFilingEnvelopeNonLeadDocumentAngular.Request(model);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "Edit")
            {
                return new EditEFileTexasCaseFilingEnvelopeAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "List")
            {
                return new ConvertToEFilingEnvelopesOfCaseModel.Request(modelJson);
            }
            if (logAction.ControllerName == "EFileTexasFilingEnvelopes" && logAction.ActionName == "New")
            {
                return new SetupEFileTexasCaseFilingEnvelopeAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "EFileTexasFilings" && logAction.ActionName == "GenerateEFilingCsv")
            {
                var model = (EFileTexasFilingRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(EFileTexasFilingRequestModel));
                model.ShouldNotBeNull();
                return new GenerateEFilingCsvAngular.Request(model);
            }
            if (logAction.ControllerName == "Entities" && logAction.ActionName == "Edit")
            {
                return new GetEntityAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "FilesUpload" && logAction.ActionName == "DownloadFile")
            {
                var model = (FileDownloadModel2)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(FileDownloadModel2));
                model.ShouldNotBeNull();
                return new TriggerDownloadSuitFileAngular.Request(model);
            }
            if (logAction.ControllerName == "Holds" && logAction.ActionName == "Get")
            {
                return new EditHold.Request(modelJson);
            }
            if (logAction.ControllerName == "Intervenors" && logAction.ActionName == "Delete")
            {
                return new DeleteSuitCasePartyByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Intervenors" && logAction.ActionName == "Edit")
            {
                return new GetSuitCasePartyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Intervenors" && logAction.ActionName == "New")
            {
                return new SetupSuitCasePartyAngular.Request(modelJson, SuitCaseEntityType.Intervenor);
            }
            if (logAction.ControllerName == "Intervenors" && logAction.ActionName == "List")
            {
                return new ListSuitCasePartiesAngular.Request(modelJson, SuitCaseEntityType.Intervenor);
            }
            if (logAction.ControllerName == "JurisdictionDataloadCodeMappers" && logAction.ActionName == "MappingCodeTypeList")
            {
                var options = ClientSoftwareType.GetAll().Select(x=>x.Key).ToList();
                return new ListJurisdictionDataloadMapperCodesAngular.Request(modelJson, options[new Random().Next(options.Count)], null);
            }
            if (logAction.ControllerName == "JurisdictionDefaults" && logAction.ActionName == "Get")
            {
                return new GetJurisdictionDefault.Request(modelJson);
            }
            if (logAction.ControllerName == "JurisdictionLetterDefaults" && logAction.ActionName == "Delete")
            {
                return new DeleteJurisdictionLetterDefault.Request(modelJson);
            }
            if (logAction.ControllerName == "JurisdictionLetterDefaults" && logAction.ActionName == "Get")
            {
                return new GetJurisdictionLetterDefault.Request(modelJson);
            }
            if (logAction.ControllerName == "JurisdictionLetterDefaults" && logAction.ActionName == "GetForJurisdiction")
            {
                return new GetJurisdictionLetterDefaultsForJurisdiction.Request(modelJson);
            }
            if (logAction.ControllerName == "Jurisdictions" && logAction.ActionName == "Edit")
            {
                return new GetJurisdictionAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "LawOfficers" && logAction.ActionName == "Edit")
            {
                return new GetLawOfficerAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "LegalDocuments" && logAction.ActionName == "Edit")
            {
                return new GetLegalDocumentAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "LetterTemplates" && logAction.ActionName == "Get")
            {
                return new GetLetterTemplate.Request(modelJson);
            }
            if (logAction.ControllerName == "MiscellaneousDocumentGeneration" && logAction.ActionName == "Generate")
            {
                var model = (DocumentGenerationRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DocumentGenerationRequestModel));
                model.ShouldNotBeNull();
                return new GenerateMiscellaneousDocument.Request(model);
            }
            if (logAction.ControllerName == "NewCaseDocumentGeneration" && logAction.ActionName == "Generate")
            {
                var model = (DocumentGenerationRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DocumentGenerationRequestModel));
                model.ShouldNotBeNull();
                return new GenerateNewCaseDocument.Request(model);
            }
            if (logAction.ControllerName == "Newspapers" && logAction.ActionName == "Get")
            {
                return new GetNewspaper.Request(modelJson);
            }
            if (logAction.ControllerName == "NoticeOfTrialDocumentGeneration" && logAction.ActionName == "Generate")
            {
                var model = (NoticeOfTrialDocumentGenerationComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(NoticeOfTrialDocumentGenerationComponentModel));
                model.ShouldNotBeNull();
                return new GenerateNoticeOfTrialDocument.Request(model);
            }
            if (logAction.ControllerName == "Offices" && logAction.ActionName == "Edit")
            {
                return new GetOfficeAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Participants" && logAction.ActionName == "Delete")
            {
                return new DeleteBankruptcyParticipantByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Participants" && logAction.ActionName == "Edit")
            {
                return new GetBankruptcyParticipantAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Participants" && logAction.ActionName == "New")
            {
                return new SetupBankruptcyParticipantAngular.Request(modelJson, BankruptcyParticipantType.Debtor.Key);
            }
            if (logAction.ControllerName == "Plaintiffs" && logAction.ActionName == "Delete")
            {
                return new DeleteSuitCasePartyByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Plaintiffs" && logAction.ActionName == "Edit")
            {
                return new GetSuitCasePartyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Plaintiffs" && logAction.ActionName == "New")
            {
                return new SetupSuitCasePartyAngular.Request(modelJson, SuitCaseEntityType.Plaintiff);
            }
            if (logAction.ControllerName == "Plaintiffs" && logAction.ActionName == "List")
            {
                return new ListSuitCasePartiesAngular.Request(modelJson, SuitCaseEntityType.Plaintiff);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "Edit")
            {
                return new GetSaleAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "EditSaleTract")
            {
                return new GetSaleTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "GetDeputy")
            {
                return new GetDeputyAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "ListTracts")
            {
                var options = SaleTractAction.GetAll().ToList();
                return new GetSaleTractsAngular.Request(modelJson, options[new Random().Next(options.Count)].Key);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "ListCases")
            {
                return new ListSaleCasesAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Sale" && logAction.ActionName == "Query")
            {
                return new SetupSaleAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "SaleDocumentGeneration" && logAction.ActionName == "Edit")
            {
                var model = (DocumentSelectorComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(DocumentSelectorComponentModel));
                model.ShouldNotBeNull();
                return new EditSaleDocument.Request(model);
            }
            if (logAction.ControllerName == "SaleDocumentGeneration" && logAction.ActionName == "Generate2")
            {
                var model = (SaleDocumentGenerationComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SaleDocumentGenerationComponentModel));
                model.ShouldNotBeNull();
                return new GenerateSaleDocument.Request(model);
            }
            if (logAction.ControllerName == "SaleHistory" && logAction.ActionName == "Edit")
            {
                return new EditSaleHistory.Request(modelJson);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "Delete")
            {
                return new DeleteSettingByIdAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "Edit")
            {
                return new GetSettingAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "EditSettingCases")
            {
                return new SetupSettingCasesAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "ListCases")
            {
                var options = SettingOperation.GetAll().ToList();
                return new ListSettingCasesAngular.Request(modelJson, options[new Random().Next(options.Count)].Key);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "Query")
            {
                return new SetupSettingAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Setting" && logAction.ActionName == "ShowTaxes")
            {
                return new SetupSettingUpdateTaxesAngular.Request(modelJson, null);
            }
            if (logAction.ControllerName == "SettingHistory" && logAction.ActionName == "Edit")
            {
                return new EditSettingHistory.Request(modelJson);
            }
            if (logAction.ControllerName == "StateCourts" && logAction.ActionName == "Configure")
            {
                return new GetConfigureStateCourtEFilingAngular.Request(modelJson, null);
            }
            if (logAction.ControllerName == "StateCourts" && logAction.ActionName == "Edit")
            {
                return new GetStateCourtAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "DisplayDetails")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new DisplayStatisticsDetailsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "DisplaySummary")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new DisplayStatisticsSummaryAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateBankruptcyDocumentStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateBankruptcyDocumentDetailsStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateBankruptcyStatusStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateBankruptcyStatusDetailsStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateBankruptcySummaryStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateBankruptcySummaryStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateMassMailDetailStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateMassMailDetailStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateMassMailSummaryStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateMassMailSummaryStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateSuitDetailsStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateSuitDetailsStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Statistics" && logAction.ActionName == "GenerateSuitSummaryStatistics")
            {
                var model = (StatisticRequestComponentModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(StatisticRequestComponentModel));
                model.ShouldNotBeNull();
                return new GenerateSuitSummaryStatisticsAngular.Request(model);
            }
            if (logAction.ControllerName == "Subjurisdictions" && logAction.ActionName == "Edit")
            {
                return new GetSubjurisdictionAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Subjurisdictions" && logAction.ActionName == "New")
            {
                return new SetupSubjurisdictionAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Subjurisdictions" && logAction.ActionName == "List")
            {
                return new ListSubjurisdictionsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "SubstantialList" && logAction.ActionName == "GenerateAccountExport")
            {
                var model = (SubstantialListRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SubstantialListRequestModel));
                model.ShouldNotBeNull();
                return new ExportSubstantialListToExcelAngular.Request(model);
            }
            if (logAction.ControllerName == "SubstantialList" && logAction.ActionName == "GenerateSubstantialList")
            {
                var model = (SubstantialListRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SubstantialListRequestModel));
                model.ShouldNotBeNull();
                return new ExportSubstantialListToWordAngular.Request(model);
            }
            if (logAction.ControllerName == "SubstantialList" && logAction.ActionName == "GenerateTaxRecordsInMapoutFormat")
            {
                var model = (SubstantialListRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SubstantialListRequestModel));
                model.ShouldNotBeNull();
                return new GenerateSubstantialListTaxRecordsInMapoutFormatAngular.Request(model);
            }
            if (logAction.ControllerName == "SubstantialList" && logAction.ActionName == "OwnerRequest")
            {
                return new SetupSubstantialListOwnerAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "SuitCoPlaintiffs" && logAction.ActionName == "Edit")
            {
                return new GetSuitCaseCoPlaintiffAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "SuitCoPlaintiffs" && logAction.ActionName == "New")
            {
                return new SetupSuitCoPlaintiffAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "SuitProcessingInstructions" && logAction.ActionName == "Edit")
            {
                var parts = modelJson.Split('|');
                return new GetSuitProcessingInstructionAngular.Request(parts[0], parts.Length > 1 ? parts[1] : null);
            }
            if (logAction.ControllerName == "TeaReport" && logAction.ActionName == "Edit")
            {
                var parts = modelJson.Split('_');
                var schoolDistrictId = parts.First();
                var fiscalYear = parts.Last();
                return new GetTeaSchoolDistrictAngular.Request(schoolDistrictId, fiscalYear);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "Edit")
            {
                return new EditSuitCaseTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "ListActive")
            {
                return new ListActiveSuitTractsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "ListCaseAccounts")
            {
                return new SetupMergeSuitTractsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "ListInactive")
            {
                return new ListInactiveSuitTractsAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "ListTractAccounts")
            {
                return new SetupSplitSuitTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Tract" && logAction.ActionName == "New")
            {
                return new SetupSuitCaseTractAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "TractCoPlaintiff" && logAction.ActionName == "Edit")
            {
                return new GetSuitCaseTractCoPlaintiffAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "TractCoPlaintiff" && logAction.ActionName == "New")
            {
                return new SetupSuitCaseTractCoPlaintiffAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "TractPropertyAccount" && logAction.ActionName == "Edit")
            {
                var calculationDate = IoCUtility.GetInstance<IMediator>().CurrentTaxCalculationDate();
                return new GetSuitCaseTractPropertyAccountAngular.Request(modelJson, calculationDate);
            }
            if (logAction.ControllerName == "TractPropertyAccount" && logAction.ActionName == "New")
            {
                return new SetupSuitTractPropertyAccountAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "Users" && logAction.ActionName == "Edit")
            {
                return new GetUserAngular.Request(modelJson);
            }
            if (logAction.ControllerName == "WorkOrders" && logAction.ActionName == "Delete")
            {
                return new DeleteWorkOrder.Request(modelJson);
            }
            if (logAction.ControllerName == "WorkOrders" && logAction.ActionName == "Get")
            {
                return new GetWorkOrder.Request(modelJson);
            }
            if (logAction.ControllerName == "WorkOrderEvents" && logAction.ActionName == "Get")
            {
                return new GetWorkOrderEventPageModel.Request(modelJson);
            }


            // special case where controller action has a splitter
            if (logAction.ControllerName == "SubstantialList" && logAction.ActionName == nameof(SubstantialListController.Search))
            {
                // SubstantialListRequestModel
                var model = (SubstantialListRequestModel)new JsonReaderWriter().DeserializeFromString(modelJson, typeof(SubstantialListRequestModel));
                model.ShouldNotBeNull();
                if (model.ReportBy == nameof(SubstantialListRequestModel.ReportByOwner))
                {
                    return new SearchSubstantialListPropertyOwnersAngular.Request(model);
                }

                return new SearchSubstantialListPropertyAccountsAngular.Request(model);
            }

            return null;
        }

        private static void DeleteFile(string file)
        {
            File.Delete(file);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void CallMediator(object model, string modelJson, bool actionHasStringParameter, string file, LogAction logAction)
        {
            var timer = new Stopwatch();
            timer.Start();
            var result = GetResult(model, logAction);
            if (timer.Elapsed.TotalSeconds > 30)
            {
                tooSlow.Add(logAction.ControllerName + "/" + logAction.ActionName);
                Console.Error.WriteLine("** "+logAction.ControllerName+"/"+logAction.ActionName+" took "+timer.Elapsed.TotalSeconds+" seconds for "+file);
                return;
            }
            if (!(result is Alert alert))
            {
                if (!(result is IHaveAlert haveAlert))
                {
                    if (logAction.ControllerName == "FilesUpload" && logAction.ActionName == "Update")
                    {
                        return;
                    }
                    Console.Error.WriteLine("** mediator result: No alert from " + file);
                    return;
                }

                alert = haveAlert.Alert;
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (alert is null)
            {
                Console.Error.WriteLine("** mediator result: returned null Alert from " + file);
                return;
            }

            if (string.IsNullOrEmpty(alert.Type))
            {

                Console.Error.WriteLine("** mediator result: returned empty Alert type " + file);
                return;
            }

            if (alert.IsSuccess())
            {
                DeleteFile(file);
                return;
            }

            if (string.IsNullOrEmpty(alert.Text))
            {
                Console.Error.WriteLine("** mediator result: non-success Alert returned empty text " + file);
                return;
            }

            var alertText = alert.Text;

            if (!(logAction.Alert is null))
            {
                if (logAction.Alert.Text == alertText)
                {
                    DeleteFile(file);
                    return; // expected failure
                }
            }

            // expected results

            if (alertText.StartsWith("Unable to find ") && actionHasStringParameter)
            {
                if (int.TryParse(modelJson, out _))
                {
                    DeleteFile(file); // item was deleted
                    return;
                }
            }

            // deletes && edits after delete
            if (logAction.ActionName.Contains("Delete") ||
                logAction.ActionName == "Edit" ||
                logAction.ActionName.Contains("Remove"))
            {
                if (alertText.StartsWith("Batch doesn't exist in the system") ||
                    alertText.Contains("cannot be removed from the Sale, as one or more tracts are associated with the Sale.") ||
                    alertText.StartsWith("Cannot delete a Party that has Tax Records in the case.") ||
                    alertText.StartsWith("Cannot delete as there are intervenor taxes associated with it") ||
                    alertText.StartsWith("Cannot find batch ") ||
                    alertText.StartsWith("Cannot generate letters because no defendants have mailing addresses.") ||
                    alertText.StartsWith("Case doesn't exist in the system.") ||
                    alertText.StartsWith("Case lookup failed because:") ||
                    alertText.StartsWith("Case not found in the eFiling system.") ||
                    alertText.StartsWith("Could not delete the intervenor as it has already been deleted.") ||
                    alertText.StartsWith("do not exist in the system. They may have been deleted by another user.") ||
                    alertText.StartsWith("Expected integer Defendant Id but received 'undefined'.") ||
                    alertText.Contains("is not a valid id for a Working Set") ||
                    alertText.Contains("may have been deleted by another user.") ||
                    alertText.StartsWith("Only Release of Lis Pendens can be generated at this point.") ||
                    alertText.StartsWith("Please remove judgment date before withdrawing Case") ||
                    alertText.StartsWith("Previously configured code doesn't match with the codes available.") ||
                    alertText.StartsWith("Select a Document Type.") ||
                    alertText.StartsWith("Setting doesn't exist in the system.") ||
                    alertText.StartsWith("Tax Warrant Working Set doesn't exist in the system.") ||
                    alertText.Contains("They may have been deleted by another user.") ||
                    alertText.StartsWith("Unable to find ") && alertText.Contains(" with id '") ||
                    alertText.StartsWith("Working Set doesn't exist in the system."))
                {
                    DeleteFile(file); // expected result
                    return;
                }
                Console.Error.WriteLine("** mediator result: " + alertText + " from " + file);
                return;
            }

            // ---------- alphabetical
            if (alertText.StartsWith("A Subjurisdiction with code") && alertText.Contains("already exists.") ||
                alertText.StartsWith("A tax record is required.") ||
                alertText.StartsWith("Account Number is required.") ||
                alertText.StartsWith("Adding a new Intervenor may require that the Petition be amended") ||
                alertText.StartsWith("Adding a new Plaintiff may require that the Petition be amended") ||
                alertText.StartsWith("Address Label file was not generated...") ||
                alertText.Contains("already has a return date.") ||
                alertText.Contains("already has code") ||
                alertText.Contains("already has login") ||
                alertText.Contains("Attorney information is required for Ad Litem answers.") ||
                alertText.Contains("Attorney information is required for General Denial answers.") ||
                alertText.StartsWith("Bankruptcy Attorney with same Bankruptcy Case, Name pair") ||
                alertText.StartsWith("Bankruptcy Case with same Case Number, Court pair already exists") ||
                alertText.StartsWith("Bankruptcy Property Account has already been deactivated") ||
                alertText.StartsWith("Bankruptcy Property Account with same Account Number, Bankruptcy Tract, Jurisdiction combination") ||
                alertText.StartsWith("Bankruptcy Tract has already been deactivated") ||
                alertText.StartsWith("Bankruptcy Tract has already been reactivated") ||
                alertText.StartsWith("Bankruptcy Tract with same Account Number, Bankruptcy Case pair") ||
                alertText.StartsWith("BankruptcyCase with same CaseNumber, Court pair already exists") ||
                alertText.StartsWith("BankruptcyTract with same AccountNumber, BankruptcyCase pair") ||
                alertText.StartsWith("Base Tax is required.") ||
                alertText.StartsWith("Base Taxes are all zero. No taxes are added.") ||
                alertText.StartsWith("Cannot add duplicate Property Accounts to the same case") ||
                alertText.Contains("cannot be added to the active working set") ||
                alertText.StartsWith("Cannot change a bankruptcy property account that has been deactivated.") ||
                alertText.StartsWith("Cannot change a Bankruptcy Property Account that has been deactivated.") ||
                alertText.StartsWith("Cannot find batch") || 
                alertText.StartsWith("Cannot find dataload file '") || 
                alertText.StartsWith("Cannot find dataload split accounts file '") || 
                alertText.StartsWith("Cannot find the batch, was it deleted?") ||
                alertText.StartsWith("Cannot generate letters because no defendants have mailing addresses") ||
                alertText.StartsWith("Cannot Merge property accounts within the same tract.") ||
                alertText.StartsWith("Cannot Merge Tracts that belong to a Sale.") ||
                alertText.StartsWith("Cannot Reactivate because the bankruptcy already has a Property Account with a Dataload Account Id from this Tract.") ||
                alertText.StartsWith("Cannot Reactivate because the suit already has a Property Account with a Dataload Account Id from this Tract.") ||
                alertText.StartsWith("Cannot Reactivate because the suit already has a Property Account with this Dataload Account Id.") ||
                alertText.StartsWith("Cannot reinstate Case") ||
                alertText.StartsWith("Cannot save a Bankruptcy Property Account to a Tract that has been dismissed.") ||
                alertText.StartsWith("Cannot save a defendant that has been dismissed.") ||
                alertText.StartsWith("Cannot save a tract property account that has been dismissed.") ||
                alertText.StartsWith("Cannot save a tract on a case that has been dismissed.") ||
                alertText.StartsWith("Cannot save a tract that has been dismissed.") ||
                alertText.StartsWith("Cannot save Property Account with Account Number") ||
                alertText.StartsWith("Cannot Split as the Tract is on a Sale.") ||
                alertText.StartsWith("Cannot submit an Envelope while waiting for the result of another Envelope.") ||
                alertText.StartsWith("Cannot submit the envelope.") ||
                alertText.StartsWith("Case is required.") ||
                alertText.StartsWith("Case lookup failed because:") ||
                alertText.StartsWith("Case not found in the e Filing system.") ||
                alertText.StartsWith("Case not found in the eFiling system.") ||
                alertText.StartsWith("Case Fee with same Case, Description, Type combination") ||
                alertText.StartsWith("CaseFee with same Case, Description, Type combination") ||
                alertText.StartsWith("Cause List doesn't exist. Please verify if the Cause List is valid.") ||
                alertText.Contains("Claimant with same BankruptcyCase, Jurisdiction pair") ||
                alertText.StartsWith("Comment is required.") ||
                alertText.StartsWith("Comment was not found.") ||
                alertText.StartsWith("Common Defendant with same Alias, Description, Information, Name, Service Address") ||
                alertText.StartsWith("CommonDefendant with same Alias, Description, Information, Name, ServiceAddress combination") ||
                alertText.StartsWith("Could not determine the Case Number") ||
                alertText.StartsWith("Could not determine the CaseNumber") ||
                alertText.StartsWith("Could not find case") && alertText.Contains("in RavenDB.") ||
                alertText.StartsWith("Could not find file mapout") ||
                alertText.StartsWith("Could not find matching Party Type for type '") ||
                alertText.StartsWith("Could not find the file with that key and bankruptcy case id.") ||
                alertText.StartsWith("Could not retrieve the search parameters. Please search again!") ||
                alertText.StartsWith("Country cannot be blank in mailing address") ||
                alertText.StartsWith("Date Filed cannot be blank when there is a Judgment Date") ||
                alertText.StartsWith("Deadline date is required") ||
                alertText.StartsWith("Defendant Business State cannot be Texas when Secretary of State Type is Out of State") ||
                alertText.StartsWith("Defendant Business State cannot be Unknown when Secretary of State Type is Out of State") ||
                alertText.StartsWith("Defendant Business State must be Texas when Secretary of State Type is Texas") ||
                alertText.StartsWith("Defendant of type Corporation cannot have Secretary Of State service type") ||
                alertText.StartsWith("Defendant of type Generic Business cannot have Secretary Of State service type") ||
                alertText.StartsWith("Defendant of type Individual cannot have Secretary Of State service type 4 ") ||
                alertText.StartsWith("Defendant of type Limited Liability Company cannot have Secretary Of State service type 1 - TEXAS – CORP – NO RA APPT") ||
                alertText.StartsWith("Defendant of type Limited Liability Company cannot have Secretary Of State service type 13") ||
                alertText.StartsWith("Defendant of type Limited Liability Company cannot have Secretary Of State service type 4 - OOS – CORP – NO RA APPT") ||
                alertText.StartsWith("Defendant with Personal Liability cannot have Service Type of Citation by Posting") ||
                alertText.StartsWith("Defendant with same Alias, Case, Information, Name, Service Address combination") ||
                alertText.StartsWith("Defendant with same Alias, Case, Information, Name, ServiceAddress combination") ||
                alertText.StartsWith("Defendant with same Name, Information, Alias and Service Address combination") ||
                alertText.StartsWith("Delinquent Tax Statement file was not generated") ||
                alertText.StartsWith("Description is required.") ||
                alertText.StartsWith("Document Type is required.") ||
                alertText.StartsWith("Expected integer Defendant Id but received 'undefined'") ||
                alertText.StartsWith("Email should contain at least one email address.") ||
                alertText.StartsWith("Error generating export - no matching Cases") ||
                alertText.StartsWith("Event Date range is invalid.") ||
                alertText.StartsWith("File 'mapout") ||
                alertText.StartsWith("File with that key does not exist.") ||
                alertText.Contains("file was not generated...") ||
                alertText.Contains(" has already been dismissed/released") ||
                alertText.StartsWith("Hold is required.") ||
                alertText.StartsWith("Invalid Amount ''") ||
                alertText.StartsWith("Invalid Notary County name.") ||
                alertText.Contains("is already a Claimant") ||
                alertText.Contains("is not a valid Ad Litem Appointment Date") ||
                alertText.Contains("is not a valid Status Date") ||
                alertText.Contains("is not a valid Time value - Not a valid time format!") ||
                alertText.Contains("Judgment date cannot be removed as the case is in one or more sales") ||
                alertText.StartsWith("Judgment Type cannot be empty as the case is in") ||
                alertText.StartsWith("Judgment date cannot be removed as the case is") ||
                alertText.StartsWith("Jurisdiction is required.") ||
                alertText.StartsWith("Key is required.") ||
                alertText.StartsWith("Legal Assistant is required.") ||
                alertText.StartsWith("Legal Document is required.") ||
                alertText.StartsWith("Legal Document with same Base File Name, Document Type, Inactive, Name combination already exists") ||
                alertText.StartsWith(" Name cannot be longer than 30 characters.") ||
                alertText.StartsWith("Name is required.") ||
                alertText.StartsWith("New Property Accounts cannot be added because the Case has a Judgment Date.") ||
                alertText.StartsWith("No ACT1 files found.") ||
                alertText.StartsWith("No Cases matched the search criteria.") ||
                alertText.StartsWith("No defendants were selected. Please select a defendant to save the answer") ||
                alertText.StartsWith("No matches for the selected options") ||
                alertText.StartsWith("No PAndA tax record files found.") ||
                alertText.StartsWith("No Property Accounts to merge") ||
                alertText.StartsWith("No Property Accounts to split") ||
                alertText.StartsWith("No SpindleMedia files found. Add one then reload.") ||
                alertText.StartsWith("Non Mvba Client Tract with same Party, Tract pair ") ||
                alertText.StartsWith("One or more cases have been added or removed from the working set.") ||
                alertText.StartsWith("Participant with same Address, Bankruptcy Case, Name, Participant Type combination") ||
                alertText.StartsWith("Party with same Case, Name, Party Type combination") ||
                alertText.StartsWith("Please configure the Document Type code for") ||
                alertText.StartsWith("Please enter a name, email, and/or firm name.") ||
                alertText.StartsWith("Please move the A K A from the Name to the Alias field.") ||
                alertText.StartsWith("Please move the AKA from the Name to the Alias field.") ||
                alertText.StartsWith("Please move the D B A from the Name to the Alias field.") ||
                alertText.StartsWith("Please pick at least one jurisdiction to save the claimant.") ||
                alertText.StartsWith("Please select a file type.") ||
                alertText.StartsWith("Please separate the surname from Jr. with a comma.") ||
                alertText.StartsWith("Previously configured code doesn't match with the codes available.") ||
                alertText.StartsWith("Property Type is required.") ||
                alertText.StartsWith("Reason is required.") ||
                alertText.StartsWith("Search found no matching accounts.") ||
                alertText.StartsWith("Select a Tax Record.") ||
                alertText.StartsWith("Selected batch was not found in the database.") ||
                alertText.StartsWith("Selected County is required.") ||
                alertText.StartsWith("Selected Setting Location is required.") ||
                alertText.StartsWith("Selected Setting Type is required.") ||
                alertText.StartsWith("Service can only be changed on Draft filings.") ||
                alertText.StartsWith("Service Email should contain at least one email address.") ||
                alertText.StartsWith("Service type can only be changed on Draft filings.") ||
                alertText.StartsWith("Setting Case with same Case, Setting pair already exists") ||
                alertText.StartsWith("Setting Date is required.") ||
                alertText.StartsWith("Signing Attorney is required.") ||
                alertText.StartsWith("Some Subjurisdictions failed to save") ||
                alertText.StartsWith("Some taxes failed to save:") ||
                alertText.StartsWith("StateCourt with same CourtNumber, CourtType pair") ||
                alertText.StartsWith("Status date cannot be earlier than 1939") ||
                alertText.StartsWith("Status date cannot be later than 2100") ||
                alertText.StartsWith("Street, city, state and zip code cannot be blank in mailing address") ||
                alertText.StartsWith("Subjurisdiction Collection Fee with same Effective Year, Subjurisdiction pair") ||
                alertText.StartsWith("Subsequent Filing Participants can only be changed on Draft filings.") ||
                alertText.StartsWith("Substantial List file was not generated...") ||
                alertText.StartsWith("Tax Records does not exist in the system.") ||
                alertText.StartsWith("Tax Records may have been deleted by another user.") ||
                alertText.StartsWith("Taxes already exist for all subjurisdictions for the") ||
                alertText.Contains("that the tract is associated with before you can reactivate the tract.") ||
                alertText.StartsWith("The account you selected is already in the batch.") ||
                alertText.StartsWith("The accounts you selected are already in the batch.") ||
                alertText.Contains("The clerk's system is unavailable.") ||
                alertText.StartsWith("The comment was deleted.") ||
                alertText.StartsWith("The first name of the defendant must also be in the Name field.") ||
                alertText.StartsWith("The jurisdiction's current dataload is not") ||
                alertText.StartsWith("The last name of the defendant must also be in the Name field.") ||
                alertText.StartsWith("The mapping code with Our Code:") ||
                alertText.StartsWith("The middle name of the defendant must also be in the Name field.") ||
                alertText.StartsWith("The name suffix of the defendant must also be in the Name field.") ||
                alertText.StartsWith("The property account you selected is already in this Case.") ||
                alertText.StartsWith("The requested file is not in the list of files for this Bankruptcy.") ||
                alertText.StartsWith("The specified path, file name, or both are too long.") ||
                alertText.StartsWith("There is already batch with name") ||
                alertText.StartsWith("There is only one Property Account. There is no need to split it.") ||
                alertText.StartsWith("There is only one property account. There is no need to split it.") ||
                alertText.StartsWith("There are active sales associated with this tract.") ||
                alertText.StartsWith("There are already cases in the system that contain") ||
                alertText.StartsWith("There are no") && alertText.Contains("taxes to use for estimation.") ||
                alertText.StartsWith("There are no co-plaintiff amounts to add") ||
                alertText.StartsWith("There were errors saving some or all the cases.") ||
                alertText.Contains("to Sale as it already in") ||
                alertText.StartsWith("Tract Co Plaintiff with same Account Number, Common Co Plaintiff, Tract combination") ||
                alertText.StartsWith("Tract is inactive.") ||
                alertText.StartsWith("Tract Property Account cannot be deactivated as it is in the following") ||
                alertText.StartsWith("Tract Property Account has already been deactivated") ||
                alertText.StartsWith("Tract Property Account with same Account Number, Inactive, Jurisdiction, Tract combination") ||
                alertText.StartsWith("Tract with same Account Number, Case pair already exists") ||
                alertText.StartsWith("Tract with same AccountNumber, Case pair already exists") ||
                alertText.StartsWith("TractCoPlaintiff with same AccountNumber, CommonCoPlaintiff, Tract combination") ||
                alertText.StartsWith("TractPropertyAccount with same AccountNumber, Inactive, Jurisdiction, Tract combination") ||
                alertText.StartsWith("Tract Tax Record with same Subjurisdiction, Tax Year, Tract Property Account combination") ||
                alertText.StartsWith("Unable to accumail the address.") ||
                alertText.StartsWith("Unable to find ") && alertText.Contains(" with id '") ||
                alertText.StartsWith("Unable to find a matching court.") ||
                alertText.StartsWith("Unable to load batch") ||
                alertText.StartsWith("Unable to load your batch. Was it deleted?") ||
                alertText.StartsWith("Unable to queue the filing due to an error building the civil case filing request:") ||
                alertText.StartsWith("When Cause Number is entered, Date Filed and Court Number cannot be blank") ||
                alertText.StartsWith("When Cause Number is entered, Date Filed cannot be blank") ||
                alertText.StartsWith("When Date Filed is entered, Cause Number cannot be blank") ||
                alertText.StartsWith("When Date Filed is entered, Court Number cannot be blank") ||
                alertText.StartsWith("Working Set with same Owner, Reference Id, Working Set Type combination") ||
                alertText.StartsWith("Worksheet Report file was not generated") ||
                alertText.StartsWith("You must select a Jurisdiction, or enter a value in one of the search fields."))
            {
                DeleteFile(file);
                return;
            }

            Console.Error.WriteLine("** mediator result: " + alertText + " from " + file);
        }

        public static bool USE_MEDIATOR = true;

        private static object GetResult(object model, LogAction logAction)
        {
            object result;

            if (USE_MEDIATOR)
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                result = mediator.Send(model).Result;
                return result;
            }

            var requestUri = $"{"http://localhost:8060"}/{logAction.ControllerName.Replace("Controller","")}/{logAction.ActionName}";
            var json = JsonConvert.SerializeObject(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            // 1. Determine the HTTP Verb using Reflection
            var httpMethod = GetHttpMethod(logAction.ControllerName, logAction.ActionName);

            using (var client = new HttpClient())
            {
                // Call the action over the network. 
                HttpResponseMessage response;
                switch (httpMethod)
                {
                    case "POST":
                        response = client.PostAsync(requestUri, content).Result;
                        break;

                    case "PUT":
                        response = client.PutAsync(requestUri, content).Result;
                        break;

                    case "DELETE":
                        // DELETE often doesn't use content, use the overload without it
                        // NOTE: If your DELETE expects content, you'd use SendAsync
                        response = client.DeleteAsync(requestUri + "/" + logAction.Model).Result;
                        break;

                    case "GET":
                    default:
                        response = client.GetAsync(requestUri + "/" + logAction.Model).Result;
                        break;
                }

                // Optionally: Read the response content (and block again)
                var jsonResponse = response.Content.ReadAsStringAsync().Result;
                var responseType = GetResponseTypeFromRequest(model);
                result = JsonConvert.DeserializeObject(jsonResponse, responseType);

            }
            return result;
        }

        /// <summary>
        /// Uses reflection to determine the type T from the IRequest[T] interface 
        /// implemented by the request object. This type is the expected response type.
        /// </summary>
        /// <param name="requestObject">An instance of a class that implements IRequest[T].</param>
        /// <returns>The Type of T (the expected response model).</returns>
        private static Type GetResponseTypeFromRequest(object requestObject)
        {
            if (requestObject is null)
            {
                throw new ArgumentNullException(nameof(requestObject));
            }

            // 1. Get the runtime Type of the request object.
            var requestType = requestObject.GetType();

            // 2. Find the IRequest<T> interface implemented by the request type.
            // We use GetInterfaces() and check if the interface is a generic type 
            // definition for IRequest<> and is fully constructed.
            var requestInterface = requestType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType &&
                                     i.GetGenericTypeDefinition() == typeof(IRequest<>));

            if (requestInterface is null)
            {
                throw new InvalidOperationException($"The request object of type '{requestType.FullName}' does not implement IRequest<T>.");
            }

            // 3. Extract the generic type argument T.
            // GetGenericArguments() returns an array of the generic type parameters.
            var responseType = requestInterface.GetGenericArguments().FirstOrDefault();

            if (responseType is null)
            {
                throw new InvalidOperationException("Could not extract generic argument T from IRequest<T>.");
            }

            return responseType;
        }

        // The default HTTP verb in ASP.NET MVC is GET if no attribute is specified.
        private const string DefaultVerb = "GET";

        private static string GetHttpMethod(string controllerName, string actionName)
        {
            // 1. Get the Controller Type (Assumes standard naming convention)
            // You might need to adjust the namespace based on your project structure.
            var controllerType = typeof(SaleController).Assembly.GetTypes()
                .FirstOrDefault(t => t.Name.Equals(controllerName + "Controller", StringComparison.OrdinalIgnoreCase) &&
                                     t.IsPublic &&
                                     t.Name.EndsWith("Controller"));

            if (controllerType is null)
            {
                throw new InvalidOperationException($"Controller '{controllerName}' not found.");
            }

            // 2. Get the MethodInfo for the Action
            // This is simplified and doesn't handle overloads well (e.g., two 'Create' methods).
            // For a robust solution, you'd need to check method parameters too.
            var actionMethod = controllerType.GetMethod(actionName, BindingFlags.Public | BindingFlags.Instance);

            if (actionMethod is null)
            {
                // Try to find the action using [ActionName] attribute if method name is different
                actionMethod = controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(m => m.GetCustomAttributes(true)
                                          .Any(attr => (attr.GetType().Name == "ActionNameAttribute" && ((dynamic)attr).Name == actionName)));
            }

            if (actionMethod is null)
            {
                return DefaultVerb; // Fallback if the action method isn't found
            }

            // 3. Check for specific verb attributes ([HttpGet], [HttpPost], etc.)
            // These attributes typically inherit from ActionMethodSelectorAttribute or implement IActionHttpMethodProvider.

            var httpAttributes = actionMethod.GetCustomAttributes(true)
                .Where(attr => attr.GetType().Name.EndsWith("Attribute", StringComparison.OrdinalIgnoreCase));

            // Note: Attribute type names might be 'HttpGetAttribute', 'HttpPostAttribute', etc.
            var verb = httpAttributes.Select(attr => attr.GetType().Name.Replace("Http", "").Replace("Attribute", "").ToUpper())
                .FirstOrDefault(name => name == "GET" || name == "POST" || name == "PUT" || name == "DELETE");

            if (!(verb is null))
            {
                return verb;
            }

            // 4. Check for [AcceptVerbs("VERB1", "VERB2")] or [AcceptVerbs(HttpVerbs.VERB)]
            var acceptVerbsAttribute = httpAttributes
                .FirstOrDefault(attr => attr.GetType().Name == "AcceptVerbsAttribute");

            // This part requires casting and dynamic or complex reflection, which is error-prone.
            // Simplified check based on common patterns:

            // For ASP.NET MVC (System.Web.Mvc):
            // It often has a 'Verbs' property or takes a string array/HttpVerbs enum in the constructor.
            var verbsProperty = acceptVerbsAttribute?.GetType().GetProperty("Verbs");
            if (verbsProperty?.GetValue(acceptVerbsAttribute) is string[] verbs && verbs.Length > 0)
            {
                return verbs.First().ToUpper();
            }
            // If we find the attribute but can't extract the list, we assume the most common one for the test.
            // This is a major limitation of this Reflection approach.

            // 5. Fallback: If no attribute, assume GET (the default for MVC)
            return DefaultVerb;
        }

        private static readonly string SuitIdentifierPattern = @"\{\s*""\$type"":\s*""SuitSystem\.Core\.Domain\.Raven\.SuitCaseIdentifier, SuitSystem\.Core"",[\s\S]*?""CaseId"":\s*(?<caseId>\d+),[\s\S]*?""ControlNumber"":\s*(?<controlNumber>[a-zA-Z0-9""]+)[\s\S]*?\}";

        private static string GetModelJson(string content)
        {
            content = Regex.Replace(content, SuitIdentifierPattern, match =>
            {
                var suitId = match.Groups["caseId"].Value;
                var controlNumber = match.Groups["controlNumber"].Value;

                return suitId != "0" ? suitId : controlNumber;
            });

            var rows = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var modelRows = rows
                .Where(x => !x.TrimStart().StartsWith(@"""$type"":"))
                .SkipWhile(x => !x.TrimStart().StartsWith(@"""Model"": {"))
                .Skip(1)
                .TakeWhile(x => !x.TrimStart().StartsWith(@"""ModelJson"":"))
                .ToList();
            if (modelRows.Count == 0)
            {
                var row = rows.First(x => x.TrimStart().StartsWith(@"""Model"":"));
                var rowParts = row.Split(new[] { '"' }, StringSplitOptions.RemoveEmptyEntries);
                return rowParts.Reverse().Skip(1).First();
            }

            modelRows[modelRows.Count - 1] = "}";

            var json = modelRows.CombineAsEnglishSentence("\r\n", lastDelimiter:"\r\n");
            json = "{"+json;
            
            return json;
        }
    }
}
