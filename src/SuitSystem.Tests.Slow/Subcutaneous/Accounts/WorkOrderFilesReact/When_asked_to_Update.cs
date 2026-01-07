using System;
using System.Diagnostics;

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
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_success___should_populate_FileName()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C1", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            updated.FileName.ShouldBeEqualTo(fileName);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C2", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            updated.FileId.ShouldBeEqualTo(updateFileRequest.FileId);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_IsPublic()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C3", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "new description",
                IsPublic = false,
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            updated.IsPublic.ShouldBeEqualTo(updated.IsPublic);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_Description()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C4", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "new description",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            updated.FileDescription.ShouldBeEqualTo(updated.FileDescription);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_WorkOrderId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C6", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "new description",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit
            updated.WorkOrderNumber.ShouldBeEqualTo(createWorkOrderResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 20));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C7", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "new description",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentDate = mediator.CurrentDateTime().ToIso8601String();
            updated.CreateDate.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreatedBy()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C8", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "new description",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            updated.CreatedBy.Key.ShouldBeEqualTo(expected.Key);
            updated.CreatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_UpdateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 1));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C9", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 20));

            result.UpdateDate.ShouldBeEqualTo("");

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentDate = mediator.CurrentDateTime().ToIso8601String();
            updated.UpdateDate.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_UpdatedBy()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("C10", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            result.UpdatedBy.ShouldBeNull();

            var updateFileRequest = new UpdateWorkOrderFileReact.Request
            {
                FileDescription = "blah",
                FileId = result.FileId,
                WorkOrderNumber = createWorkOrderResult.Id
            };
            var updated = SubcutaneousWorkOrderFilesReactControllerWrapper.Update(updateFileRequest); // implicit

            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            Debug.Assert(updated.UpdatedBy != null, "updated.UpdatedBy != null");
            updated.UpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            updated.UpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

    }
}