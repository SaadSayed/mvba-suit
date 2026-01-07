using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyFilesReactController>(c => c.Delete(null));
        }

        protected override void After_Each_Test()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
            base.After_Each_Test();
        }

        [Test][Retry(2)]
        public void Given_an_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();
            var fileReactModel = Common.UploadFile(bankruptcyCaseId);
            var request = new DeleteSelectedBankruptcyFilesReact.Request
            {
                BankruptcyCaseId = "644",
                Keys = new List<string>
                {
                    fileReactModel.Key
                }
            };
            SubcutaneousBankruptcyFilesReactControllerWrapper.Delete(request, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_file_Key__should_return_an_error_alert()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();
            var request = new DeleteSelectedBankruptcyFilesReact.Request
            {
                BankruptcyCaseId = bankruptcyCaseId,
                Keys = new List<string>
                {
                    "nothing.to.see.here"
                }
            };
            SubcutaneousBankruptcyFilesReactControllerWrapper.Delete(request, expectedMessage: "Some files could not be deleted.", expectSuccess: true, expectedStatusCode:400);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_Key__Should_delete_the_file()
        {
            var bankruptcyCaseId = Common.CreateBankruptcyCase();
            var fileReactModel = Common.UploadFile(bankruptcyCaseId);
            var request = new DeleteSelectedBankruptcyFilesReact.Request
            {
                BankruptcyCaseId = bankruptcyCaseId,
                Keys = new List<string>
                {
                    fileReactModel.Key
                }
            };
            
            SubcutaneousBankruptcyFilesReactControllerWrapper.Delete(request);

            var files = SubcutaneousBankruptcyFilesReactControllerWrapper.List(bankruptcyCaseId);
            files.Count.ShouldBeEqualTo(0);
        }
    }
}