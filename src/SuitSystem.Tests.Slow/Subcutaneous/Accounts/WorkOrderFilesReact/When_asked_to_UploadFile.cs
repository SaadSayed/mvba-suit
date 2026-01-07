using System;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderFilesReact
{
    [TestFixture]
    public class When_asked_to_UploadFile : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_success___should_populate_FileName()
        {
            var createWorkOrderResult = Common.CreateWorkOrder("A4");

            var fileName = Common.SetupTestFile();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            result.FileName.ShouldBeEqualTo(fileName);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_FileId()
        {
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

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            result.FileId.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_IsPublic()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A101", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            const bool isPublic = true;
            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", isPublic, createWorkOrderResult.Id);

            result.IsPublic.ShouldBeEqualTo(isPublic);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_Description()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A31", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            const string fileDescription = "Bob";
            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, fileDescription, true, createWorkOrderResult.Id);

            result.FileDescription.ShouldBeEqualTo(fileDescription);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_WorkOrderId()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A112", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            result.WorkOrderNumber.ShouldBeEqualTo(createWorkOrderResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 20));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A91", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentDate = mediator.CurrentDateTime().ToIso8601String();
            result.CreateDate.ShouldBeEqualTo(currentDate);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_CreatedBy()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A20", jurisdiction));

            var input = new CreateJurisdictionLetterDefault.Request { JurisdictionDefaultId = jurisdiction.Key };
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateRequiredFields(input);

            var jurisdictionLetterDefault = SubcutaneousJurisdictionLetterDefaultsControllerWrapper.Create(input);

            var createWorkOrderResult = SubcutaneousWorkOrdersControllerWrapper.Create(jurisdictionLetterDefault.Id);

            const string fileName = "Bob.docx";
            var fss = IoCUtility.GetInstance<IFileSystemService>();
            fss.Writefile(fileName, "test data");

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            result.CreatedBy.Key.ShouldBeEqualTo(expected.Key);
            result.CreatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_UpdateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2024, 6, 1));

            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L" + Common.GetRandomYear() + "U");
            Reference.Mailouts.JurisdictionLetterDefaults.Common.PopulateJurisdictionDefaultFields(jurisdiction);
            jurisdiction.Subjurisdictions.Add(TestObjects.GetNewSubjurisdiction("A122", jurisdiction));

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
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_UpdatedBy()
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

            var result = SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            result.UpdatedBy.ShouldBeNull();
#pragma warning disable IDE0031
            if (!(result.UpdatedBy is null))
#pragma warning restore IDE0031
            {
                // make validation test happy
                result.UpdatedBy.Key.ShouldBeNull();
                result.UpdatedBy.Description.ShouldBeNull();
            }
        }

    }
}