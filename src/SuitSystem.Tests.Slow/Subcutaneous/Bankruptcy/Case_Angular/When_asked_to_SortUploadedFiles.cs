using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_SortUploadedFiles : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        private static string CreateBankruptcyCase()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);
            return saveResult.Id;
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Name_and_OrderByDescending_is_False__should_return_file_list_ordered_as_requested()
        {
            var bankruptcyCaseId = CreateBankruptcyCase();

            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "M");
            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "Z");
            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "A");

            var request = new ShowBankruptcyUploadFilesAngular.Request
            {
                Id = bankruptcyCaseId,
                SortBy = FilesSortByOptions.Name.Key
            };

            var result = SubcutaneousBankruptcyCaseControllerWrapper.SortUploadedFiles(request);
            var resultFiles = result.Files;
            resultFiles.Count.ShouldBeEqualTo(3);
            resultFiles[0].FileDescription.ShouldBeEqualTo("A");
            resultFiles[1].FileDescription.ShouldBeEqualTo("M");
            resultFiles[2].FileDescription.ShouldBeEqualTo("Z");
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Name_and_OrderByDescending_is_True__should_return_file_list_ordered_as_requested()
        {
            var bankruptcyCaseId = CreateBankruptcyCase();

            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "M");
            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "Z");
            Files_Angular.Common.UploadFile(bankruptcyCaseId, null, x=>x.FileDescription = "A");

            var request = new ShowBankruptcyUploadFilesAngular.Request
            {
                Id = bankruptcyCaseId,
                SortBy = FilesSortByOptions.Name.Key,
                OrderByDescending = true
            };

            var result = SubcutaneousBankruptcyCaseControllerWrapper.SortUploadedFiles(request);
            var resultFiles = result.Files;
            resultFiles.Count.ShouldBeEqualTo(3);
            resultFiles[0].FileDescription.ShouldBeEqualTo("Z");
            resultFiles[1].FileDescription.ShouldBeEqualTo("M");
            resultFiles[2].FileDescription.ShouldBeEqualTo("A");
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__Should_return_error_alert()
        {
            var request = new ShowBankruptcyUploadFilesAngular.Request
            {
                Id = "1000000"
            };
            SubcutaneousBankruptcyCaseControllerWrapper.SortUploadedFiles(request, "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }

    }
}