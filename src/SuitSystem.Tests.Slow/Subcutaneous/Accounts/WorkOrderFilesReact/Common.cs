using System;
using System.Linq;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderFilesReact
{
    public static class Common
    {
        public static void SetRequiredFields(UpdateWorkOrderFileReact.Request model)
        {
            model.WorkOrderNumber = CreateWorkOrder().Id;

            UploadFile(model.WorkOrderNumber);
            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(model.WorkOrderNumber);
            var file = files.Single();

            model.FileDescription = file.FileDescription;
            model.FileId = file.FileId;
            model.IsPublic = file.IsPublic;
        }

        public static string GetRandomYear()
        {
            return WorkOrders.Common.GetRandomYear();
        }

        public static WorkOrderFileListItemModel UploadFile(string workOrderNumber, params Action<WorkOrderFileListItemModel>[] actions)
        {
            var testFilePath = SetupTestFile();

            var request = new WorkOrderFileListItemModel
            {
                FileDescription = "it has spaces",
                FileName = testFilePath,
                WorkOrderNumber = workOrderNumber
            };
            foreach (var action in actions)
            {
                action(request);
            }
            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(request.FileName, request.FileDescription, request.IsPublic, request.WorkOrderNumber);

            return SubcutaneousWorkOrderFilesReactControllerWrapper.List(workOrderNumber).Single();
        }


        public static string SetupTestFile(string fileName = "Bob.docx")
        {
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            if (fileSystemService.FileExists(fileName))
            {
                return fileName;
            }
            fileSystemService.Writefile(fileName, "this is a test");
            return fileName;
        }

        public static WorkOrderModel CreateWorkOrder(string subjurisdictionKey=null)
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction(subjurisdictionKey??"CWO"+new Random().Next(1000,10000), jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);
            return createWorkOrderResult;
        }
    }
}