using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_has_no_uploaded_files__should_return_empty_result()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            result.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_has_uploaded_files__should_return_file_list()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();

            Common.UploadFile(bankruptcyCaseId);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            result.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__Should_return_error_alert()
        {
            SubcutaneousBankruptcyFilesReactControllerWrapper.List("1000000", "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }
    }
}