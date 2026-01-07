using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private BankruptcyCase _bankruptcyCase;
        private string _bankruptcyCaseId;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            _bankruptcyCaseId = _bankruptcyCase.Id.ToString();
        }

        private string CreateTract(Action<CreateBankruptcyTractReact.Request> action = null)
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model, _bankruptcyCaseId);
            action?.Invoke(model);

            var saveResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var bankruptcyTract = _bankruptcyCase.BankruptcyTracts.First();
            var createPropertyAccountModel = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createPropertyAccountModel, bankruptcyTract);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createPropertyAccountModel); // implicit

            return saveResult.Id;
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyTractId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTractsReactControllerWrapper.Get("x", expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            const string accountNumber = "aa4";
            var id = CreateTract(x => x.AccountNumber = accountNumber);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            const string accountNumber = "aa4";
            var id = CreateTract(x => x.AccountNumber = accountNumber);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(_bankruptcyCase.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            const string accountNumber = "aa4";
            var id = CreateTract(x=>x.AccountNumber = accountNumber);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.AccountNumber.ShouldBeEqualTo(accountNumber);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_AssessedName()
        {
            const string assessedName = "aa4";
            var id = CreateTract(x => x.AssessedName = assessedName);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.AssessedName.ShouldBeEqualTo(assessedName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LPropertyDescription()
        {
            const string legalDescription = "aa4";
            var id = CreateTract(x => x.PropertyDescription = legalDescription);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.PropertyDescription.ShouldBeEqualTo(legalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.DisplayOrderNumber.ShouldBeEqualTo(1.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyType()
        {
            var propertyTypeKey = PropertyAccountType.Real.Key;
            var id = CreateTract(x => x.PropertyTypeKey = propertyTypeKey);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.PropertyType.Key.ShouldBeEqualTo(propertyTypeKey);
            getResult.PropertyType.Description.ShouldBeEqualTo(PropertyAccountType.GetFor(propertyTypeKey).Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var situsAddress = new RequestUsAddressModel
            {
                CareOf = "Bob",
                Street = "123 Main St.",
                City = "Round Rock",
                ZipCode = "74541",
                ZipPlus = "8311",
                StateKey = State.Texas.Key
            };
            var id = CreateTract(x => x.SitusAddress = situsAddress);
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.SitusAddress.ShouldBeEqualToAddress(situsAddress);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyAccounts()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.PropertyAccounts.ShouldNotBeNull();
            getResult.PropertyAccounts.Count.ShouldBeEqualTo(1); // created in CreateTract
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.BankruptcyClaims.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Tract_is_inactive__should_set_IsActive_to_false()
        {
            var id = CreateTract();
            var tract = _bankruptcyCase.BankruptcyTracts.First();
            tract.Inactive = true;
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Tract_is_active__should_set_IsActive_to_true()
        {
            var id = CreateTract();
            var tract = _bankruptcyCase.BankruptcyTracts.First();
            tract.Inactive = false;
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BaseTax()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.BaseTax.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalTax()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.TotalTax.ShouldBeEqualTo("0");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateOfLastClaim()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.DateOfLastClaim.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_YearsDue()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.YearsDue.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Jurisdictions()
        {
            var id = CreateTract();
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            getResult.Jurisdictions.ShouldNotBeNull();
            getResult.Jurisdictions.Count.ShouldBeEqualTo(1);
            var propertyAccountId = getResult.PropertyAccounts.First();
            var propertyAccountReactModel = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(propertyAccountId);
            var jurisdiction = getResult.Jurisdictions.First();
            jurisdiction.Key.ShouldBeEqualTo(propertyAccountReactModel.Jurisdiction.Key);
            jurisdiction.Description.ShouldBeEqualTo(propertyAccountReactModel.Jurisdiction.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_HasClaims()
        {
            var id = CreateTract();
            var bankruptcyTractReactModel = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            bankruptcyTractReactModel.HasClaims.ShouldBeFalse();  // ----------- false case

            // now add a claim and check it again
            var propertyAccountId = bankruptcyTractReactModel.PropertyAccounts.First();
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(propertyAccountId);
            var bankruptcy = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase;

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId: bankruptcyTractReactModel.BankruptcyCaseId);

            var createClaimantResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(claimantModel); // implicit
            var claimant = mediator.GetClaimant(createClaimantResult[0].Id);

            var bankruptcyClaim = new BankruptcyClaim
            {
                BankruptcyPropertyAccount = bankruptcyPropertyAccount,
                BaseTax = 3,
                EstimatedYears = "2019",
                YearsDue = "2019",
                Claimant = claimant,
                BankruptcyCaseEvent = bankruptcy.BankruptcyCaseHistory.First()
            };
            mediator.SaveToSqlServer(bankruptcyClaim);
            bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);
            bankruptcyTractReactModel = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(id);
            bankruptcyTractReactModel.HasClaims.ShouldBeTrue();  // ----------- true case
        }
    }
}