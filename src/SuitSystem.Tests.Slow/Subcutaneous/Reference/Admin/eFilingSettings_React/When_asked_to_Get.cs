using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.eFilingSettings_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var repository = IoCUtility.GetInstance<IRepository>();
            var settings = repository.GetAll<EFileTexasSettings>();
            repository.DeleteAll(settings);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_return_a_success_alert()
        {
            SubcutaneousEFileTexasSettingsReactControllerWrapper.Get(); // implicit
        }


        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var getResult = SubcutaneousEFileTexasSettingsReactControllerWrapper.Get();
            getResult.Id.ShouldNotBeEmpty();
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EFilingApi()
        {
            var getResult = SubcutaneousEFileTexasSettingsReactControllerWrapper.Get();
            var expected = new KeyAndDescriptionReactModel(EFilingApi.GetDefault());
            getResult.EFilingApi.Key.ShouldBeEqualTo(expected.Key);
            getResult.EFilingApi.Description.ShouldBeEqualTo(expected.Description);

            Common.SetRequiredFields(getResult);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EFileTexasSettingsReactController>(c => c.Update(null));
            var getResult2 = SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(getResult);
            getResult2.EFilingApi.Key.ShouldBeEqualTo(getResult.EFilingApi.Key);
            getResult2.EFilingApi.Description.ShouldBeEqualTo(getResult.EFilingApi.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PaymentAccountInfo()
        {
            var getResult = SubcutaneousEFileTexasSettingsReactControllerWrapper.Get();
            var expected = new KeyAndDescriptionReactModel("", "");
            getResult.PaymentAccountInfo.Key.ShouldBeEqualTo(expected.Key);
            getResult.PaymentAccountInfo.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}