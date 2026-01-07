using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_Angular
{
    [TestFixture]
    public class When_asked_to_PrepareJurisdictionFileToUpload_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_success__should_populate_the_result_Key()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.JurisdictionsController>(c => c.PrepareJurisdictionFileToUpload(null));

            var input = new PrepareToUploadFile.Request
            {
                Id = "6",
                EntityType = "x",
                FileDescription = "Bob",
                FileName = "Bob.docx",
                IsPublic = true,
                Key = "B"
            };
            var result = SubcutaneousJurisdictionsControllerWrapper.PrepareJurisdictionFileToUpload(input);
            result.Key.ShouldNotBeNullOrEmpty();
            result.Key.ShouldNotContain("/"); // not raven id

        }
    }
}
