using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_Angular
{
    [TestFixture]
    public class When_asked_to_DeleteFiles_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsController>(c => c.Save(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsController>(c => c.DeleteFiles(null));
        }

        protected override void After_Each_Test()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<CommonDefendant>());
            base.After_Each_Test();
        }

        [Test]
        [Retry(2)]
        public void Given_invalid_CommonDefendantId__should_return_an_error_message()
        {
            var request = new DeleteCommonDefendantFileAngular.Request
            {
                Id = 1.ToString(),
                Files = new List<SelectedValueWithId>
                {
                    new SelectedValueWithId
                    {
                        Id = 5
                    }
                }
            };
            SubcutaneousCommonDefendantsControllerWrapper.DeleteFiles(request, expectedMessage: "Unable to find Common Defendant with id '1'.", expectSuccess: false, expectedStatusCode:404);
        }

        [Test]
        [Retry(2)]
        public void Given_valid_CommonDefendantId_but_invalid_FileId__should_return_an_error_message()
        {
            var commonDefendantId = Common.CreateCommonDefendant();
            var request = new DeleteCommonDefendantFileAngular.Request
            {
                Id = commonDefendantId.ToString(),
                Files = new List<SelectedValueWithId>
                {
                    new SelectedValueWithId
                    {
                        Id = 5
                    }
                }
            };
            SubcutaneousCommonDefendantsControllerWrapper.DeleteFiles(request, expectedMessage: "Unable to find Common Defendant File with id '5'.", expectSuccess:false, expectedStatusCode:422);
        }
    }
}
