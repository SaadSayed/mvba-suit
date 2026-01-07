using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__Should_return_an_error_alert()
        {
            var deletePropertyAccountRequest = new DeleteSelectedBankruptcyPropertyAccountsReact.Request
            {
                Ids = new List<string> { "1" }
            };
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Delete(deletePropertyAccountRequest, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_no_Claims__Should_delete_the_PropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);

            var deletePropertyAccountRequest = new DeleteSelectedBankruptcyPropertyAccountsReact.Request
            {
                Ids = new List<string> { createPropertyAccountResult.Id }
            };

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Delete(deletePropertyAccountRequest);

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(0);

            var history = tract.BankruptcyCase.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var deletedHistory = history.Where(x => x.LastActionMessage.Contains("removed")).ToList();
            deletedHistory.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_not_admin__Should_NOT_delete_thePropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
            var bankruptcy = tract.BankruptcyCase;
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId: bankruptcy.Id.ToString());

            var createClaimantResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(claimantModel); // implicit
            var claimant = mediator.GetClaimant(createClaimantResult[0].Id);

            var bankruptcyClaim = new BankruptcyClaim
            {
                BaseTax = 3,
                EstimatedYears = "2019",
                YearsDue = "2019",
                Claimant = claimant,
                BankruptcyCaseEvent = bankruptcy.BankruptcyCaseHistory.First()
            };
            bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);
            var deletePropertyAccountRequest = new DeleteSelectedBankruptcyPropertyAccountsReact.Request
            {
                Ids = new List<string> { createPropertyAccountResult.Id }
            };
            WithAdminPermission(false);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Delete(deletePropertyAccountRequest, expectedMessage: "Cannot delete the Property Account as Claims have been generated for this Property Account.", expectSuccess: false, expectedStatusCode: 422);

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_admin_but_AdminApprovedDeleteKnowingThereAreClaims_is_false__Should_NOT_delete_thePropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
            var bankruptcy = tract.BankruptcyCase;
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId: bankruptcy.Id.ToString());

            var createClaimantResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(claimantModel); // implicit
            var claimant = mediator.GetClaimant(createClaimantResult[0].Id);

            var bankruptcyClaim = new BankruptcyClaim
            {
                BaseTax = 3,
                EstimatedYears = "2019",
                YearsDue = "2019",
                Claimant = claimant,
                BankruptcyCaseEvent = bankruptcy.BankruptcyCaseHistory.First()
            };
            bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);

            var deletePropertyAccountRequest = new DeleteSelectedBankruptcyPropertyAccountsReact.Request
            {
                Ids = new List<string>{createPropertyAccountResult.Id},
                AdminApprovedDeleteKnowingThereAreClaims = false
            };
            WithAdminPermission();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Delete(deletePropertyAccountRequest,expectedMessage: "Cannot delete the Property Account as Claims have been generated for this Property Account.", expectSuccess: false, expectedStatusCode: 422);

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_admin_and_AdminApprovedDeleteKnowingThereAreClaims_is_true__Should_delete_thePropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
            var bankruptcy = tract.BankruptcyCase;
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId: bankruptcy.Id.ToString());

            var createClaimantResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(claimantModel); // implicit
            var claimant = mediator.GetClaimant(createClaimantResult[0].Id);

            var bankruptcyClaim = new BankruptcyClaim
            {
                BaseTax = 3,
                EstimatedYears = "2019",
                YearsDue = "2019",
                Claimant = claimant,
                BankruptcyCaseEvent = bankruptcy.BankruptcyCaseHistory.First()
            };
            bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);
            var bankruptcyClaimTaxRecord = new BankruptcyClaimTaxRecord
            {
                ClaimType = BankruptcyClaimType.AdminExpenseClaim,
                Subjurisdiction = TestObjects.AnySubjurisdiction,
                BankruptcyPropertyAccount = bankruptcyPropertyAccount
            };
            mediator.SaveToSqlServer(bankruptcyClaimTaxRecord);
            bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(bankruptcyClaimTaxRecord);

            var deletePropertyAccountRequest = new DeleteSelectedBankruptcyPropertyAccountsReact.Request
            {
                Ids = new List<string>{createPropertyAccountResult.Id},
                AdminApprovedDeleteKnowingThereAreClaims = true
            };
            WithAdminPermission();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Delete(deletePropertyAccountRequest);

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(0);

            // should also delete the child objects
            var propertyAccountForCheck = mediator.TryGetBankruptcyPropertyAccount(bankruptcyPropertyAccount.Id);
            propertyAccountForCheck.ShouldBeNull();

            var repository = IoCUtility.GetInstance<IRepository>();
            var bankruptcyClaimForCheck = repository.TryGet<BankruptcyClaim>(bankruptcyClaim.Id);
            bankruptcyClaimForCheck.ShouldBeNull();

            var bankruptcyClamTaxRecordForCheck = repository.TryGet<BankruptcyClaimTaxRecord>(bankruptcyClaimTaxRecord.Id);
            bankruptcyClamTaxRecordForCheck.ShouldBeNull();
        }
    }
}