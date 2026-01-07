using System.Linq;

using FluentAssert;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderFilesReact
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {

        [Test][Retry(2)]
        public void Given_a_valid_fileId__should_delete_the_file()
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

            SubcutaneousWorkOrderFilesReactControllerWrapper.UploadFile(fileName, "Bob", true, createWorkOrderResult.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.ShouldNotBeNull();
            files.Count.ShouldBeEqualTo(1);
            var file = files.Single();

            var deleteFileRequest = new DeleteSelectedWorkOrderFilesReact.Request
            {
                WorkOrderNumber = createWorkOrderResult.Id,
                Keys = new[] { file.FileId }
            };

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.Delete(null));

            SubcutaneousWorkOrderFilesReactControllerWrapper.Delete(deleteFileRequest); // implicit

            files = SubcutaneousWorkOrderFilesReactControllerWrapper.List(createWorkOrderResult.Id);
            files.Count.ShouldBeEqualTo(0);
        }
    }
}