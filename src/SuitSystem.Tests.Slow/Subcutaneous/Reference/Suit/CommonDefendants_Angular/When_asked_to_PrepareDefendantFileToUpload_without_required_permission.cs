using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_Angular
{
    [TestFixture]
    public class When_asked_to_PrepareDefendantFileToUpload_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_success__should_populate_the_result_Key()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsController>(c => c.PrepareDefendantFileToUpload(null));


            var input = new PrepareToUploadFile.Request
            {
                Id = "6",
                EntityType = "x",
                FileDescription = "Bob",
                FileName = "Bob.docx",
                IsPublic = true,
                Key = "B"
            };

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCommonDefendantsControllerWrapper.PrepareDefendantFileToUpload(input));
        }
    }
}