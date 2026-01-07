using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_Angular
{
    [TestFixture]
    public class When_asked_to_Save_a_file : SubcutaneousIntegrationTestBase
    {
        public static string CreateBankruptcyCase()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Case_Angular.Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);
            return saveResult.Id;
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_stamped_file()
        {
            var bankruptcyCaseId = CreateBankruptcyCase();

            Common.UploadFile(bankruptcyCaseId, actions:x => x.Stamped = true);

            var uploadedFiles = SubcutaneousBankruptcyCaseControllerWrapper.ShowUploadFiles(bankruptcyCaseId);
            uploadedFiles.Files.Count.ShouldBeEqualTo(1);
            var uploadedFileInfo = uploadedFiles.Files.First();
            uploadedFileInfo.Stamped.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_non_stamped_file()
        {
            var bankruptcyCaseId = CreateBankruptcyCase();

            Common.UploadFile(bankruptcyCaseId, actions: x => x.Stamped = false);

            var uploadedFiles = SubcutaneousBankruptcyCaseControllerWrapper.ShowUploadFiles(bankruptcyCaseId);
            uploadedFiles.Files.Count.ShouldBeEqualTo(1);
            var uploadedFileInfo = uploadedFiles.Files.First();
            uploadedFileInfo.Stamped.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Should_be_able_to_upload_a_non_stamped_file_when_a_stamped_file_with_same_FileName_exists()
        {
            var bankruptcyCaseId = CreateBankruptcyCase();

            Common.UploadFile(bankruptcyCaseId, null, x => x.Stamped = true, x=>x.FileDescription = "Older");
            Common.UploadFile(bankruptcyCaseId, null, x => x.Stamped = false, x => x.FileDescription = "Newer");

            var uploadedFiles = SubcutaneousBankruptcyCaseControllerWrapper.ShowUploadFiles(bankruptcyCaseId);
            uploadedFiles.Files.Count.ShouldBeEqualTo(2);
        }
    }
}
