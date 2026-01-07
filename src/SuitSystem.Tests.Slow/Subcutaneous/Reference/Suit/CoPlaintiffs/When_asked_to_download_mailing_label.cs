using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_download_mailing_label : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_new_common_coplaintiff__should_be_able_to_Download_Selected_Labels()
        {
            const string name = "ACoPlaintiff";

            string id = null;
            Start
                .OnHomePage().Menu().Reference().CoPlaintiffs()
                .AddNew()
                .FillAllFields(name)
                .Save()
                .Do(
                    x=> id = x.Id,
                    x => x.Name.ShouldBeEqualTo(name)
                )
                .ReturnToCommonCoPlaintiffsList()
                .Check(id)
                .DownloadMailingAddressLabel()
                ;
        }
    }
}