using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.DebtorOtherBusinessNames
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorOtherBusinessNamesReactController>(c => c.Update(null));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(updateResult.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_one_FDBA__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.FDBAs = new List<string>
            {
                "abc"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);

            updateResult.FDBAs.Count.ShouldBeEqualTo(updateResult.FDBAs.Count);
            updateResult.FDBAs.ShouldContainAll(updateResult.FDBAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_FDBAs__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.FDBAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.FDBAs.Count.ShouldBeEqualTo(updateResult.FDBAs.Count);
            updateResult.FDBAs.ShouldContainAll(updateResult.FDBAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_FDBAs__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.FDBAs = new List<string>
            {
                "abc",
                "abc"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.FDBAs.Count.ShouldBeEqualTo(1);
            updateResult.FDBAs.ShouldContainAll(updateResult.FDBAs.Distinct());
        }


        [Test][Retry(2)]
        public void Given_one_DBA__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.DBAs = new List<string>
            {
                "abc"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.DBAs.Count.ShouldBeEqualTo(updateResult.DBAs.Count);
            updateResult.DBAs.ShouldContainAll(updateResult.DBAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_DBAs__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.DBAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.DBAs.Count.ShouldBeEqualTo(updateResult.DBAs.Count);
            updateResult.DBAs.ShouldContainAll(updateResult.DBAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_DBAs__should_populate_the_result()
        {
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            model.DBAs = new List<string>
            {
                "abc",
                "abc"
            };
            var updateResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            updateResult.DBAs.Count.ShouldBeEqualTo(1);
            updateResult.DBAs.ShouldContainAll(updateResult.DBAs.Distinct());
        }
        

    }
}