using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Lists
{
    [TestFixture]
    public class When_asked_to_GetSystemSettings : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_populate_IsTestServer()
        {
            var settings = SubcutaneousListsControllerWrapper.GetSystemSettings();
            settings.IsTestServer.ShouldBeEqualTo(EnvironmentExtensions.IsTestServer());
        }

        [Test][Retry(2)]
        public void Should_populate_EFilingIsEnabled()
        {
            var settings = SubcutaneousListsControllerWrapper.GetSystemSettings();

            var systemSetting = IoCUtility.GetInstance<IRavenDbRepository>().Get<SystemSetting>(SystemSettings.Keys.CanEFile);
            var expected = systemSetting?.Value == true.ToString();
            settings.EFilingIsEnabled.ShouldBeEqualTo(expected);
        }
    }
}