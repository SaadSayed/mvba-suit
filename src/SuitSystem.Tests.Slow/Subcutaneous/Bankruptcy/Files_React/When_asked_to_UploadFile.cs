using System;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_UploadFile : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_no_file_extension___should_return_an_error_alert()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId, expectSuccess: false);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(0);
        }
        
        [Test][Retry(2)]
        public void Given_success___should_populate_FileName()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            
            uploadResult.FileName.ShouldBeEqualTo(fileName);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileType()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.FileType.Key.ShouldBeEqualTo(fileType.Key);
            uploadResult.FileType.Description.ShouldBeEqualTo(fileType.Description);
        }

        [Test][Retry(2)]
        public void Given_success___should_appear_in_the_list_if_IsPublic()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_FileDescription_that_contains_illegal_characters___should_return_an_error_alert()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();
        
            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");
        
            var fileType = Common.GetRandomFileType();
        
            foreach(var ch in UploadBankruptcyFileReact.ForbiddenFileSystemChars)
            {
                var fileDescription = "Bob"+ch+"q";
                SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, fileDescription, true, false, fileType.Key, bankruptcyCaseId, expectSuccess:false);
        
                var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
                listResult.Count.ShouldBeEqualTo(0, "with file description: "+fileDescription);
            }
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileDescription()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            const string fileDescription = "Bob";
            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, fileDescription, true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            
            uploadResult.FileDescription.ShouldBeEqualTo(fileDescription);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_Key()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.Key.ShouldNotBeNullOrEmpty();

        }

        [Test][Retry(2)]
        public void Given_success___should_populate_IsStamped()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, true, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            
            uploadResult.IsStamped.ShouldBeTrue();

            uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob2", true, false, fileType.Key, bankruptcyCaseId);

            listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(2);
            
            uploadResult.IsStamped.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_LastUpdatedAt()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));
            
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.LastUpdatedAt.ShouldNotBeNullOrEmpty();
            
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            uploadResult.LastUpdatedAt.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_LastUpdatedBy()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var fileType = Common.GetRandomFileType();

            var uploadResult = SubcutaneousBankruptcyFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, false, fileType.Key, bankruptcyCaseId);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.LastUpdatedBy.ShouldNotBeNull();
            
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            uploadResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            uploadResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

    }
}