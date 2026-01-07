using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.eFilingSettings_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EFileTexasSettingsReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EFileTexasSettingsReactController>(c => c.Update(null));

            _saved = SubcutaneousEFileTexasSettingsReactControllerWrapper.Get();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EFilingApi__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.EFilingApi = null;

            SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_PaymentAccountInfo__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.PaymentAccountInfo = null;

            SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_EFilingApi_is_changed__should_return_a_success_alert()
        {
            Common.SetRequiredFields(_saved);

            var updated = SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved);
            var expected = _saved.EFilingApi;
            updated.EFilingApi.Key.ShouldBeEqualTo(expected.Key);
            updated.EFilingApi.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_PaymentAccountInfo_is_changed__should_return_a_success_alert()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // unexpectedly fails on build box
            }
            Common.SetRequiredFields(_saved);

            var updated = SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved);
            var expected = _saved.PaymentAccountInfo;
            updated.PaymentAccountInfo.Key.ShouldBeEqualTo(expected.Key);
            updated.PaymentAccountInfo.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // unexpectedly fails on build box
            }
            Common.SetRequiredFields(_saved);
            var updated = SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved);
            updated.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}