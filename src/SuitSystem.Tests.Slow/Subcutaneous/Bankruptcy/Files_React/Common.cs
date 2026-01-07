using System;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    public static class Common
    {

        private const string TestFileName = "test";

        private static DocumentType SetupLegalDocument([CanBeNull] DocumentType documentType = null)
        {
            // ensure we have legal documents for the file type
            if (documentType is null)
            {
                documentType = DocumentType.Disclaimer;
            }

            var legalDocument = TestObjects.GetOrCreateLegalDocument(documentType);
            legalDocument.IsBankruptcyCaseType = true;
            return documentType;
        }

        private static string SetupTestFile()
        {
            var partialPath = $".\\{TestFileName}.pdf";
            // ReSharper disable once AssignNullToNotNullAttribute
            var testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            var path = new FileInfo(testFile).FullName;

            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            if (fileSystemService.FileExists(path))
            {
                return path;
            }
            fileSystemService.Writefile(path, "this is a test");
            return path;
        }

        public static FileReactModel UploadFile(string bankruptcyCaseId, params Action<CreateUploadedDocumentAngular.Request>[] actions)
        {
            var testFilePath = SetupTestFile();

            var fileType = GetRandomFileType();
            var request = new CreateUploadedDocumentAngular.Request
            {
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                FileDescription = "it has spaces",
                FileName = testFilePath,
                FileType = new SelectedValueWithId
                {
                    Id = fileType.Key.ToInt32()
                },
                Id = bankruptcyCaseId
            };
            foreach (var action in actions)
            {
                action(request);
            }
            SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(request.FileName, request.FileDescription, request.IsPublic, request.Stamped, request.FileType.Id.ToString(), request.Id);

            return SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId).Single();
        }
        
        public static string CreateBankruptcyCase()
        {
            var model = new BankruptcyCaseReactModel();
            Case_React.Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            return saveResult.Id;
        }

        public static KeyAndDescriptionReactModel GetRandomFileType()
        {
            var setupInfo = SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.GetSetup();
            var documentTypeKeys = setupInfo.DocumentTypes.Select(x => x.Key).ToList();
            var documentTypes = documentTypeKeys.Select(DocumentType.GetFor).ToList();
            foreach (var documentType in documentTypes)
            {
                SetupLegalDocument(documentType);
            }

            var fileTypes = SubcutaneousListsControllerWrapper.GetBankruptcyFileTypes();
            var fileType = fileTypes[new Random().Next(fileTypes.Count)];
            return fileType;
        }

        public static void SetRequiredFields(UpdateBankruptcyFileReact.Request model)
        {
            model.BankruptcyCaseId = CreateBankruptcyCase();

            UploadFile(model.BankruptcyCaseId);
            var files = SubcutaneousBankruptcyFilesReactControllerWrapper.List(model.BankruptcyCaseId);
            var file = files.Single();

            model.FileDescription = file.FileDescription;
            model.Key = file.Key;
            model.FileTypeId = file.FileType.Key;
            model.IsStamped = file.IsStamped;
        }

        public static FileReactModel SetRequiredFields(GetBankruptcyFileDetailsReact.Request model)
        {
            model.BankruptcyCaseId = CreateBankruptcyCase();

            UploadFile(model.BankruptcyCaseId);
            var files = SubcutaneousBankruptcyFilesReactControllerWrapper.List(model.BankruptcyCaseId);
            var file = files.Single();

            model.Key = file.Key;
            return file;
        }
    }
}
