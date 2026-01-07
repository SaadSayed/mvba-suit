using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Tests.Fakes;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public static class Subcutaneous
    {
        private static IMediator _mediator;
        private static ISaveService _saveService;
        internal static BankruptcyCaseController BankruptcyCaseController => IoCUtility.GetInstance<BankruptcyCaseController>();
        internal static CaseController CaseController => IoCUtility.GetInstance<CaseController>();

        public static ITestFileSystem FileSystem => (FileSystemServiceShim)IoCUtility.GetInstance<IFileSystemService>();

        public static IMediator Mediator => _mediator ?? (_mediator = IoCUtility.GetInstance<IMediator>());

        public static IRepository Repository => IoCUtility.GetInstance<IRepository>();

        public static ISaveService SaveService => _saveService ?? (_saveService = IoCUtility.GetInstance<ISaveService>());

        public static ITestSystemService SystemService => (ITestSystemService)IoCUtility.GetInstance<ISystemService>();

        public static SubcutaneousBankruptcyCaseWrapper NewBankruptcy()
        {
            var attorney = TestObjects.AnyBankruptcySigningAttorney;
            attorney.IsDefaultBankruptcyAttorney = true;
            IoCUtility.GetInstance<IRepository>().Save(attorney);

            var caseModel = new BankruptcyCaseEditAngularModel
            {
                CaseNumber = "11-12345",
                DateFiled = new DateTime(2012, 2, 1),
                ChapterType =
                {
                    SelectedValue = GetChapterTypesDropDownList.GetItem(ChapterType.Chapter9)
                },
                SigningAttorney =
                {
                    SelectedValue = new KeyValue(attorney.Id, attorney.Name)
                }
            };
            var state = TestObjects.AnyBankruptcyCourt.State;
            caseModel.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state);
            var district = TestObjects.AnyBankruptcyCourt.District;
            caseModel.CourtDistrict.SelectedValue = new DropDownListItemModel(district, district);
            var division = TestObjects.AnyBankruptcyCourt.Division;
            caseModel.CourtDivision.SelectedValue = new KeyValue(division, division);
            return new SubcutaneousBankruptcyCaseWrapper(caseModel);
        }

        public static SubcutaneousSuitCaseNewPageWrapper NewIntervention()
        {
            var caseModel = SubcutaneousCaseControllerWrapper.New(SuitType.Intervention);
            caseModel.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(TestObjects.AnyLegalAssistant);
            var anyCounty = TestObjects.AnyCounty;
            caseModel.County.SelectedValue = new KeyValue(anyCounty.Id, anyCounty.Key);
            return new SubcutaneousSuitCaseNewPageWrapper(caseModel);
        }

        public static SubcutaneousWorkingSetListWrapper NewNormalWorkingSet()
        {
            return new SubcutaneousWorkingSetListWrapper().NewNormalWorkingSet();
        }

        public static SubcutaneousWorkingSetListWrapper NewSaleWorkingSet()
        {
            return new SubcutaneousWorkingSetListWrapper().NewSaleWorkingSet();
        }

        public static SubcutaneousWorkingSetListWrapper NewSaleWorkingSet(DateTime saleDate, County county, string name = "Name")
        {
            return new SubcutaneousWorkingSetListWrapper().NewSaleWorkingSet(saleDate, county, name);
        }

        public static SubcutaneousWorkingSetListWrapper NewSettingWorkingSet()
        {
            return new SubcutaneousWorkingSetListWrapper().NewSettingWorkingSet();
        }

        public static SubcutaneousWorkingSetListWrapper NewSettingWorkingSet(string name)
        {
            return new SubcutaneousWorkingSetListWrapper().NewSettingWorkingSet(new DateTime(2012, 1, 17), name);
        }

        public static SubcutaneousWorkingSetListWrapper NewSettingWorkingSet(DateTime settingDate, County county, string name = "Name")
        {
            return new SubcutaneousWorkingSetListWrapper().NewSettingWorkingSet(SettingType.Mvba, settingDate, county, SettingLocationType.IndividualCourt, null, name);
        }

        public static SubcutaneousSuitCaseNewPageWrapper NewSuit()
        {
            var caseModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            caseModel.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(TestObjects.AnyLegalAssistant);
            caseModel.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment);
            caseModel.SigningAttorney = TestObjects.AnyAttorney.Key;
            var anyCounty = TestObjects.AnyCounty;
            caseModel.County.SelectedValue = new KeyValue(anyCounty.Id, anyCounty.Key);
            return new SubcutaneousSuitCaseNewPageWrapper(caseModel);
        }

        public static SubcutaneousSuitCaseNewPageWrapper NewTaxWarrant()
        {
            var caseModel = SubcutaneousCaseControllerWrapper.New(SuitType.TaxWarrant);
            caseModel.LegalAssistant.SelectedValue = GetActiveSuitLegalAssistantsDropDownList.GetItem(TestObjects.AnyLegalAssistant);
            var anyCounty = TestObjects.AnyCounty;
            caseModel.County.SelectedValue = new KeyValue(anyCounty.Id, anyCounty.Key);
            return new SubcutaneousSuitCaseNewPageWrapper(caseModel);
        }

        public static void ProcessMessages()
        {
            ProcessMessages(Array.Empty<MessagePriority>(), null);
        }

        public static void ProcessMessages(params Type[] additionalMessageRequestTypes)
        {
            ProcessMessages(null, additionalMessageRequestTypes);
        }

        public static void ProcessMessages(params MessagePriority[] additionalMessagePriorities)
        {
            ProcessMessages(additionalMessagePriorities, null);
        }

        private static void ProcessMessages([CanBeNull] MessagePriority[] additionalMessagePriorities, [CanBeNull] Type[] additionalMessageRequestTypes)
        {
            var messageHandlers = new IMessageHandler[]
            {
                IoCUtility.GetInstance<SuitStatisticRequestMessageHandler>(),
                IoCUtility.GetInstance<SuitCoPlaintiffStatisticRequestMessageHandler>(),
                IoCUtility.GetInstance<DocumentGenerationMessageHandler>(),
            };
            var messageRequestTypesToHandle = new[]
            {
                typeof(AddCommentToMultipleAccountsAsync.Request),
                typeof(AddDefendantCitationAsync.Request),
                typeof(AddHoldToEnterprisePropertyAccountAsync.Request),
                typeof(DeleteHoldFromEnterprisePropertyAccountAsync.Request),
                typeof(SaveStatisticsAsync.Request),
                typeof(UpdateCaseEventRecordAsync.Request),
                typeof(UpdateSuitLastActionAsync.Request),
            }.Concat(additionalMessageRequestTypes ?? Type.EmptyTypes).ToArray();
            var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
            var priorities = new[]
            {
                MessagePriority.AddHoldToEnterprisePropertyAccountAsync,
                MessagePriority.AddHoldToOneOffPropertyAccountAsync,
                MessagePriority.DeleteHoldFromEnterprisePropertyAccountAsync,
                MessagePriority.DeleteHoldFromOneOffPropertyAccountAsync,
                MessagePriority.SaveStatistic,
                MessagePriority.SuitStatisticRecord,
                MessagePriority.SuitCoPlaintiffStatisticRecord,
                MessagePriority.MediatRSlow,
                MessagePriority.MediatRRegular,
                MessagePriority.MediatRFast,
                MessagePriority.UpdateCaseEventRecordAsync
            }.Concat(additionalMessagePriorities ?? Array.Empty<MessagePriority>()).ToArray();
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(priorities).ToList();
            while (messages.Any())
            {
                foreach (var message in messages)
                {
                    if (fileSystemService.FileExists(message.Data))
                    {
                        if (message.TaskType == (int)MessageTaskType.MediatR)
                        {
                            var messageObjectType = Type.GetType(message.TypeOfData);
                            if (messageRequestTypesToHandle.Contains(messageObjectType) || priorities.Contains((MessagePriority)message.Priority))
                            {
                                IRequest<Notification<ResultType>> messageObject;
                                using (var stream = fileSystemService.OpenRead(message.Data))
                                {
                                    messageObject = (IRequest<Notification<ResultType>>)JsonReaderWriter.DeserializeFromJsonStream(stream, messageObjectType);
                                }

                                _ = Mediator.Send(messageObject).Result;
                            }
                        }
                        else
                        {
                            var handler = messageHandlers.FirstOrDefault(x => x.CanHandle(message));
                            if (!(handler is null))
                            {
                                if (handler is DocumentGenerationMessageHandler documentHandler)
                                {
                                    var baseDir = Path.GetDirectoryName(SuitSystem.Core.Utilities.PathUtility.SuitSystemWeb);
                                    // ReSharper disable once AssignNullToNotNullAttribute
                                    var template = Directory.EnumerateFiles(baseDir, "*SubTemplate.dll", SearchOption.AllDirectories).First();
                                    var templateDir = Path.GetDirectoryName(template);
                                    var templateDataType = Type.GetType(message.TypeOfData);
                                    var templateData = (IXpertdocTemplateData)new JsonReaderWriter().DeserializeFromJsonFile(message.Data, templateDataType);
                                    // ReSharper disable once AssignNullToNotNullAttribute
                                    templateData.TemplateDllPath = Path.Combine(templateDir, templateData.TemplateDllPath);
                                    documentHandler.GenerateDocument(templateData);
                                }
                                else
                                {
                                    handler.Handle(message, message.Data);
                                }
                            }
                        }
                    }

                    ravenDbMessageRepository.Delete(message);
                }

                messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(priorities).ToList();
            }
        }

        public static void SetCurrentDateTime(DateTime? dateTime)
        {
            SystemService.SetCurrentDateTime(dateTime);
        }
    }
}