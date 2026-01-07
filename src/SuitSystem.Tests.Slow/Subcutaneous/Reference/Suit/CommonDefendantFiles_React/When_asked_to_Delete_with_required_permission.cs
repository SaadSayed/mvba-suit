using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendantFiles_React
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantFilesReactController>(c => c.Delete(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantFilesReactController>(c => c.Upload());
        }

        protected override void After_Each_Test()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<CommonDefendant>());
            base.After_Each_Test();
        }
        
        [Test][Retry(2)]
        public void Given_an_invalid_file_Id__should_return_an_error_alert()
        {
            SubcutaneousCommonDefendantFilesReactControllerWrapper.Delete(new List<string>
            {
                "3333"
            }, expectedMessage: "Unable to find Common Defendant File with id '3333'.", expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id__Should_delete_the_file()
        {
            var commonDefendantCaseId = Common.CreateCommonDefendant();
            var fileReactModel = Common.UploadFile(commonDefendantCaseId);
            
            SubcutaneousCommonDefendantFilesReactControllerWrapper.Delete(new List<string>
            {
                fileReactModel.Id
            });

            var files = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantCaseId);
            files.Count.ShouldBeEqualTo(0);
        }
    }
}