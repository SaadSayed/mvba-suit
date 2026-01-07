using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendantFiles_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<CommonDefendant>());
        }

        [Test][Retry(2)]
        public void Given_CommonDefendant_has_no_uploaded_files__should_return_empty_result()
        {
            var commonDefendantId = Common.CreateCommonDefendant();

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantId);
            result.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_CommonDefendant_has_uploaded_files__should_return_file_list()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonDefendantFilesReactController>(x => x.Upload());
            Common.UploadFile(commonDefendantCaseId);

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            result.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__Should_return_error_alert()
        {
            SubcutaneousCommonDefendantFilesReactControllerWrapper.List("1000000", "Unable to find Common Defendant with id '1000000'.", false, 404);
        }
    }
}