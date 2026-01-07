using System;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendantFiles_React
{
    [TestFixture]
    public class When_asked_to_Upload : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonDefendantFilesReactController>(x => x.Upload());
        }

        [Test][Retry(2)]
        public void Given_no_file_extension___should_return_an_error_alert()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId, expectSuccess: false);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(0);
        }
        
        [Test][Retry(2)]
        public void Given_success___should_populate_FileName()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");
            
            var uploadResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            
            uploadResult.FileName.ShouldBeEqualTo(fileName);
        }

        [Test][Retry(2)]
        public void Given_success___should_appear_in_the_list_if_IsPublic()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_Description_that_contains_illegal_characters___should_return_an_error_alert()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();
        
            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");
        
            foreach(var ch in UploadBankruptcyFileReact.ForbiddenFileSystemChars)
            {
                var fileDescription = "Bob"+ch+"q";
                SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, fileDescription, true, commonDefendantCaseId, expectSuccess:false);
        
                var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
                listResult.Count.ShouldBeEqualTo(0, "with file description: "+fileDescription);
            }
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileDescription()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            const string fileDescription = "Bob";
            var uploadResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, fileDescription, true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            
            uploadResult.Description.ShouldBeEqualTo(fileDescription);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_Id()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var uploadResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.Id.ShouldNotBeNullOrEmpty();

        }
        
        [Test][Retry(2)]
        public void Given_success___should_populate_LastUpdatedAt()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));
            
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var uploadResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.LastUpdatedAt.ShouldNotBeNullOrEmpty();
            
            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            uploadResult.LastUpdatedAt.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_LastUpdatedBy()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            var uploadResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(fileName, "Bob", true, commonDefendantCaseId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            listResult.Count.ShouldBeEqualTo(1);

            uploadResult.LastUpdatedBy.ShouldNotBeNull();
            
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            uploadResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            uploadResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

    }
}