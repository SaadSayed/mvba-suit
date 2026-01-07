using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.JurisdictionDefaults
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            var jurisdiction = TestObjects.GetOrCreateJurisdiction("L011");
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var ravenJurisdictionMassMailDefault = ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key);
            Assert.That(ravenJurisdictionMassMailDefault, Is.Not.Null);
            ravenJurisdictionMassMailDefault.MassMailContactName = "Mary";
            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);

            var result = SubcutaneousJurisdictionDefaultsControllerWrapper.Get(jurisdiction.Id);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.JurisdictionDefaultsController>(c => c.Update(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousJurisdictionDefaultsControllerWrapper.Update(result));
        }
    }
}