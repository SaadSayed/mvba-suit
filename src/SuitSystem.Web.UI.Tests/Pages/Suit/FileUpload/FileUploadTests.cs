using System;
using System.IO;
using System.Linq;
using System.Reflection;

using FluentAssert;

using FluentBrowserAutomation;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.FileUpload
{
    [TestFixture]
    public class FileUploadTests2 : BaseBrowserTestWithCanDeleteFilePermission
    {
        public const string NewFileName = "NewFileName";
        private const string TestFileName = "test";
        private string _path;
        private string _testFile;

        [Test][Retry(2)]
        public void Given_an_uploaded_file__should_be_able_to_delete_the_file_if_the_user_is_permitted_to_delete_the_file()
        {
            var v = Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_path)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(NewFileName),
                    x => x.WaitForPendingRequests(500)
                )
                .Start()
                .WaitForUploadToFinish()
                // .UiState(x => x.RefreshPage())
                .DeleteFile();

            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileDelete);
            if (caseEvent?.Details?.Contains(NewFileName) == true)
            {
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
                // ReSharper disable once AssignNullToNotNullAttribute
                v.UiState(
                    x => x.WaitUntil(y =>
                    {
                        var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                        if (!(file is null) && File.Exists(file))
                        {
                            Assert.Fail("File " + file + " was not deleted");
                        }

                        return true;
                    })
                );
            }
        }

        protected override void AfterEachTest()
        {
            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileUpload || @event.Event == SuitCaseEventType.FileEdit);
            if (caseEvent?.Details?.Contains(TestFileName) == true)
            {
                var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
                // ReSharper disable once AssignNullToNotNullAttribute
                var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                if (!(file is null) && fileSystemService.FileExists(file))
                {
                    fileSystemService.DeleteFile(file);
                }
            }

            caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileUpload || @event.Event == SuitCaseEventType.FileEdit);
            if (caseEvent?.Details?.Contains(NewFileName) == true)
            {
                var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
                // ReSharper disable once AssignNullToNotNullAttribute
                var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                if (!(file is null) && fileSystemService.FileExists(file))
                {
                    fileSystemService.DeleteFile(file);
                }
            }

            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }

            AfterLastTest();
        }

        protected override void BeforeEachTest()
        {
            var partialPath = $".\\{TestFileName}.pdf";
            // ReSharper disable once AssignNullToNotNullAttribute
            _testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _path = new FileInfo(_testFile).FullName;
            File.WriteAllText(_testFile, "this is a test");
            base.BeforeEachTest();
        }
    }

    [TestFixture]
    public class FileUploadTests : BaseBrowserTestWithCanDeleteFilePermission
    {
        private const string NewFileName = "NewFileName";
        private const string SpecialCharactersErrorMessage = "Special characters \\ / : * ? \" < > | % are not allowed.";
        private const string TestFileName = "test";
        private string _pdfPath;
        private string _testPdfFile;
        private string _testJpgFile;
        private string _jpgPath;

        protected override void BeforeEachTest()
        {
            base.BeforeEachTest();
            var partialPath = $".\\{TestFileName}.pdf";
// ReSharper disable once AssignNullToNotNullAttribute
            _testPdfFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _pdfPath = new FileInfo(_testPdfFile).FullName;
            File.WriteAllText(_testPdfFile, "this is a test");

            partialPath = $".\\{TestFileName}.jpg";
// ReSharper disable once AssignNullToNotNullAttribute
            _testJpgFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _jpgPath = new FileInfo(_testJpgFile).FullName;
            File.WriteAllText(_testJpgFile, "this is a test");
            WithPermissionToUploadStampedDocuments(true);
        }

        protected override void AfterEachTest()
        {
            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileUpload || @event.Event == SuitCaseEventType.FileEdit);
            if (caseEvent?.Details?.Contains(TestFileName) == true)
            {
                var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
// ReSharper disable once AssignNullToNotNullAttribute
                var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                if (!(file is null) && fileSystemService.FileExists(file))
                {
                    fileSystemService.DeleteFile(file);
                }
            }

            caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileUpload || @event.Event == SuitCaseEventType.FileEdit);
            if (caseEvent?.Details?.Contains(NewFileName) == true)
            {
                var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
// ReSharper disable once AssignNullToNotNullAttribute
                var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                if (!(file is null) && fileSystemService.FileExists(file))
                {
                    fileSystemService.DeleteFile(file);
                }
            }

            if (File.Exists(_testPdfFile))
            {
                File.Delete(_testPdfFile);
            }

            if (File.Exists(_testJpgFile))
            {
                File.Delete(_testJpgFile);
            }

            AfterLastTest();
        }

        [Test][Retry(2)]
        public void Given_a_pdf__should_be_able_to_upload_the_file()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation")
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.LinkWithText("test.pdf").ShouldBeVisible()
                );

            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(x => x.Event == SuitCaseEventType.FileUpload);
            if (caseEvent?.Details?.Contains(TestFileName) != true)
            {
                Assert.Fail("Failed to add a case event for the file uploaded");
            }
        }

        [Test][Retry(2)]
        public void Given_a_jpg__should_be_able_to_upload_the_file()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_jpgPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation")
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.LinkWithText("test.jpg").ShouldBeVisible()
                );

            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(x => x.Event == SuitCaseEventType.FileUpload);
            if (caseEvent?.Details?.Contains(TestFileName) != true)
            {
                Assert.Fail("Failed to add a case event for the file uploaded");
            }
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type__should_display_error_if_the_FileDescription_begins_with_special_characters()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo("*/")
                )
                .Start()
                .UiState(x => x.get_error_message_angular(SpecialCharactersErrorMessage));
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type__should_display_error_if_the_FileDescription_contains_percent()
        {
            const string fileName = "Test%test";
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(fileName)
                )
                .Start()
                .UiState(x => x.get_error_message_angular(SpecialCharactersErrorMessage));
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type__should_display_error_if_the_FileDescription_ends_with_special_characters()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo("document*/")
                )
                .Start()
                .UiState(x => x.get_error_message_angular(SpecialCharactersErrorMessage));
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type__should_display_error_if_the_FileType_field_is_empty()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .Start()
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => x.InputWithLabel("File Type:").SetTo("Select"),
                    x => x.NavigationControlWithText("Save").Click(),
                    x => x.SpansWithClassName("error-block").Any(y => y.Text().Contains("File Type is required.").IsTrue).ShouldBeTrue()
                );
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type__should_store_the_file_using_name_provided_in_fileDescription()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(NewFileName)
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.LinkWithText($"{NewFileName}.pdf").ShouldBeVisible()
                );
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type_with_ampersand_in_the_file_name__should_store_the_file_using_name_provided_in_fileDescription()
        {
            const string fileName = "Test&test";
            var partialPath = $".\\{fileName}.pdf";
            // ReSharper disable once AssignNullToNotNullAttribute
            _testPdfFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _pdfPath = new FileInfo(_testPdfFile).FullName;
            File.WriteAllText(_testPdfFile, "this is a test");
            var fileNameWithoutAmpersand = fileName.Replace("&", " ");

            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => { FileUploadPageWrapper.Controls.FileDescription(x).SetTo(fileNameWithoutAmpersand); })
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.LinkWithText($"{fileNameWithoutAmpersand}.pdf").ShouldBeVisible()
                );
        }

        [Test][Retry(2)]
        public void Given_a_supported_file_type_with_ampersand_in_the_file_description__should_display_error_that_the_FileDescription_ends_with_special_characters()
        {
            const string fileName = "Test%test";
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(fileName)
                )
                .Start()
                .UiState(x => x.get_error_message_angular(SpecialCharactersErrorMessage));
        }

        [Test][Retry(2)]
        public void Given_an_unsupported_file_type__should_display__file_type_not_allowed__error()
        {
            const string unSupportedFile = ".\\test.png";
// ReSharper disable once AssignNullToNotNullAttribute
            var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), unSupportedFile);

            File.WriteAllText(fullPath, "this is a test");

            var unSupportedFilePath = new FileInfo(fullPath).FullName;
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(unSupportedFilePath)
                .Start()
                .UiState(x => x.get_error_message_angular("Only pdf, jpg, and jpeg are allowed"));
        }

        [Test][Retry(2)]
        public void Given_an_uploaded_file__should_rename_the_file_by_changing_file_type_and_fileDescription()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(NewFileName)
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.RefreshPage(),
                    x => x.WaitForSpinnerToHide(),
                    x => x.ButtonsWithClassName("edit").First().ClickAndWaitForAngular(),
                    x => x.WaitUntil(y => y.ButtonsWithClassName("close_edit").Any()),
                    x => x.WaitUntil(y => y.InputWithClassName("editFileType").IsVisible().IsTrue, errorMessage:"wait for file type to be visible")
                )
                .UiState(
                    x => x.GetWebElementsWithClassName("editFileType").First().SendKeys("Petition"),
                    x => x.InputWithClassName("editFileDescription").SetTo(TestFileName),
                    x => x.ButtonsWithClassName("save").First().ClickAndWaitForAngular(),
                    x => x.WaitUntil(y => !(y.get_success_message_angular($"New File Details {TestFileName}(Petition) was successfully saved.") is null), errorMessage:"wait for success message")
                );
        }

        [Test][Retry(2)]
        public void Given_an_uploaded_file__should_change_the_file_from_stamped_to_normal_file()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_pdfPath)
                .UiState(
                    x => x.InputWithLabel("File Type:").SetTo("Citation"),
                    x => FileUploadPageWrapper.Controls.FileDescription(x).SetTo(NewFileName),
                    x => FileUploadPageWrapper.Controls.FileStamped(x).CheckIt()
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.RefreshPage(),
                    x => x.WaitForSpinnerToHide(),
                    x => x.ButtonsWithClassName("edit").First().ClickAndWaitForAngular(),
                    x => x.WaitUntil(y => y.ButtonsWithClassName("close_edit").Any()),
                    x => x.WaitUntil(y => y.InputWithClassName("editFileDescription").IsVisible().IsTrue, errorMessage:"wait for file type to be visible")
                )
                .UiState(
                    x => x.GetWebElementsWithClassName("editFileType").First().SendKeys("Petition"),
                    x => x.InputWithClassName("editFileDescription").SetTo(TestFileName),
                    x => x.CheckBoxesWithName("stamped").First().CheckIt(),
                    x => x.ButtonsWithClassName("save").First().ClickAndWaitForAngular(),
                    x => x.WaitUntil(y => !(y.get_success_message_angular($"New File Details {TestFileName}(Petition) was successfully saved.") is null), errorMessage:"wait for success message")
                );
        }
    }

    [TestFixture]
    public class FileUploadDeletePermissionDeniedTests : BaseBrowserTestWithoutCanDeleteFilePermission
    {
        private const string TestFileName = "test";
        private string _path;
        private string _testFile;

        protected override void BeforeEachTest()
        {
            var partialPath = $".\\{TestFileName}.pdf";
// ReSharper disable once AssignNullToNotNullAttribute
            _testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            _path = new FileInfo(_testFile).FullName;
            File.WriteAllText(_testFile, "this is a test");
            base.BeforeEachTest();
        }

        protected override void AfterEachTest()
        {
            var repository = IoCUtility.GetInstance<IRepository>();
            var caseEvent = repository.GetAll<CaseEvent>().FirstOrDefault(@event => @event.Event == SuitCaseEventType.FileUpload);
            if (caseEvent?.Details?.Contains(TestFileName) == true)
            {
                var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
                var sourceFilePath = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Constants.FilePaths.TestUploadSuitDocumentSourceDirectory);
// ReSharper disable once AssignNullToNotNullAttribute
                var file = Directory.GetFiles(sourceFilePath, caseEvent.Details, SearchOption.AllDirectories).FirstOrDefault();
                if (!(file is null) && fileSystemService.FileExists(file))
                {
                    fileSystemService.DeleteFile(file);
                }
            }

            if (File.Exists(_testFile))
            {
                File.Delete(_testFile);
            }

            AfterLastTest();
        }

        [Test][Retry(2)]
        public void Given_a_uploaded_file__should_be_not_able_to_delete_the_file_if_the_user_is_not_permitted_to_delete_the_file()
        {
            Start.OnHomePage()
                .Suits()
                .CreateNewCase().FillMinimalFields().Save()
                .ReturnToCaseDetail()
                .Files()
                .UiState(x => FileUploadPageWrapper.Controls.New(x).Click())
                .SelectFile(_path)
                .UiState(
                    x => x.InputWithValue("Select").SetTo("Citation"),
                    x => x.InputWithId("fileDescription").SetTo(TestFileName)
                )
                .Start()
                .WaitForUploadToFinish()
                .UiState(
                    x => x.RefreshPage(),
                    x =>
                    {
                        foreach (var cb in x.CheckBoxesWithName("files"))
                        {
                            cb.IsVisible().ShouldBeFalse();
                        }
                    }
                );
        }
    }
}