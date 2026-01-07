using System;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_Angular
{
    public static class Common
    {
        private const string TestFileName = "test";

        public static DocumentType SetupLegalDocument([CanBeNull] DocumentType documentType = null)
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

        public static string SetupTestFile()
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

        public static void UploadFile(string bankruptcyCaseId, DocumentType documentType = null, params Action<CreateUploadedDocumentAngular.Request>[] actions)
        {
            var testFilePath = SetupTestFile();
            documentType = SetupLegalDocument(documentType);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.ShowUploadFiles(bankruptcyCaseId);

            var request = new CreateUploadedDocumentAngular.Request
            {
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                FileDescription = "foo",
                FileName = testFilePath,
                FileType = model.FileType.Values.First(x => x.Value == documentType.Description),
                Id = bankruptcyCaseId
            };
            foreach (var action in actions)
            {
                action(request);
            }
            SubcutaneousFilesUploadControllerWrapper.Save(request);
        }
    }
}