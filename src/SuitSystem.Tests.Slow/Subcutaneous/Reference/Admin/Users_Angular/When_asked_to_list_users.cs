using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_list_users : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_list_the_active_users()
        {
            var result = SubcutaneousUsersControllerWrapper.List();
            result.Alert.IsSuccess().ShouldBeTrue(() => result.Alert.Text);
            result.Items.Count.ShouldBeGreaterThan(0);
        }
    }
}