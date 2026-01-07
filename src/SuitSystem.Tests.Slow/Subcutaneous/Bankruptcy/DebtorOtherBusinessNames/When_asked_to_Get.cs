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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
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

            SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
            var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FB()
        {
            // one_FDBA
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.FDBAs = new List<string>
                {
                    "abc"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.FDBAs.Count.ShouldBeEqualTo(model.FDBAs.Count);
                getResult.FDBAs.ShouldContainAll(model.FDBAs);
            }
 
            // multiple_unique_FDBAs
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.FDBAs = new List<string>
                {
                    "abc",
                    "bcd",
                    "cde"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.FDBAs.Count.ShouldBeEqualTo(model.FDBAs.Count);
                getResult.FDBAs.ShouldContainAll(model.FDBAs);
            }
 
            // duplicate_FDBAs
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.FDBAs = new List<string>
                {
                    "abc",
                    "abc"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.FDBAs.Count.ShouldBeEqualTo(1);
                getResult.FDBAs.ShouldContainAll(model.FDBAs.Distinct());
            }
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_DBAs()
        {
            // one_DBA
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.DBAs = new List<string>
                {
                    "abc"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.DBAs.Count.ShouldBeEqualTo(model.DBAs.Count);
                getResult.DBAs.ShouldContainAll(model.DBAs);
            }

            // multiple_unique_DBAs
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.DBAs = new List<string>
                {
                    "abc",
                    "bcd",
                    "cde"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.DBAs.Count.ShouldBeEqualTo(model.DBAs.Count);
                getResult.DBAs.ShouldContainAll(model.DBAs);
            }

            // duplicate_DBAs
            {
                var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
                Common.SetRequiredFields(model);

                model.DBAs = new List<string>
                {
                    "abc",
                    "abc"
                };

                SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
                var getResult = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Get(model.BankruptcyCaseId);
                getResult.DBAs.Count.ShouldBeEqualTo(1);
                getResult.DBAs.ShouldContainAll(model.DBAs.Distinct());
            }
        }

    }
}