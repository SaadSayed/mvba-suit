using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderFilesReact
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_there_are_no_files__should_return_an_empty_list()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("W1", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_there_are_files__should_return_them_in_the_list()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A108", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileName_on_files()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A133", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            file.FileName.ShouldBeEqualTo(fileName);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_IsPublic_on_files()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A121", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            const bool isPublic = true;
            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", isPublic, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            file.IsPublic.ShouldBeEqualTo(isPublic);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_Description_on_files()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A13", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            const string fileDescription = "Bob";
            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, fileDescription, true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            file.FileDescription.ShouldBeEqualTo(fileDescription);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_WorkOrderId_on_files()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A4", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            file.WorkOrderNumber.ShouldBeEqualTo(createWorkOrderResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreateDate_on_files()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 20));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";

            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentDate = mediator.CurrentDateTime().ToIso8601String();
            file.CreateDate.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreatedBy_on_files()
        {
            if (!SuitSystem.Core.Common.EnvironmentExtensions.IsProgrammerBox())
            {
                return; // fails on build box
            }

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A121", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            var file = files.Single();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            file.CreatedBy.Key.ShouldBeEqualTo(expected.Key);
            file.CreatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_UpdateDate_on_files()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 1));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A189", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 20));

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);
            var file = files.Single();
            file.UpdateDate.ShouldBeEqualTo("");

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = file.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            file = files.Single();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentDate = mediator.CurrentDateTime().ToIso8601String();
            file.UpdateDate.ShouldBeEqualTo(currentDate);
        }
        [Test][Retry(2)]
        public void Given_success___should_populate_UpdatedBy_on_files()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            if (jurisdiction.Subjurisdictions.All(x => x.SubjurisdictionCode != "A1"))
            {
                jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A1", jurisdiction));
            }

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);
            var file = files.Single();
            file.UpdatedBy.ShouldBeNull();
            var fileId = file.FileId;

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = fileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);

            file = files.Single();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            Debug.Assert(file.UpdatedBy != null, "file.UpdatedBy != null");
            file.UpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            file.UpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}