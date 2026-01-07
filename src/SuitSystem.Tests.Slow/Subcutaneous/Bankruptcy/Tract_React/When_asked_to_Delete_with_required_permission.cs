using System.Collections.Generic;
using System.Diagnostics;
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
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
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
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var request = new DeleteSelectedBankruptcyTractsReact.Request
            {
                Ids = new List<string>{"1"}
            };
            SubcutaneousBankruptcyTractsReactControllerWrapper.Delete(request, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_no_Claims__Should_delete_the_Tract()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var saveResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);

            var deleteRequest = new DeleteSelectedBankruptcyTractsReact.Request
            {
                Ids = new List<string>{ saveResult.Id }
            };

            var bankruptcyCaseReact = mediator.TryGetBankruptcyCaseFromRavenDb(bankruptcy.Id);
            Debug.Assert(bankruptcyCaseReact != null, nameof(bankruptcyCaseReact) + " != null");
            bankruptcyCaseReact.GetActiveTracts().Count.ShouldBeEqualTo(1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Delete(deleteRequest);

            bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(0);

            bankruptcyCaseReact.GetActiveTracts().Count.ShouldBeEqualTo(0); // removed from ravendb too

            var history = bankruptcy.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var deletedHistory = history.Where(x => x.LastActionMessage.Contains("removed")).ToList();
            deletedHistory.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_not_admin__Should_NOT_delete_the_Tract()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var createTractModel = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(createTractModel);
            var saveResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(createTractModel);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);
            var bankruptcyTractModel = bankruptcy.BankruptcyTracts.First();

            var createPropertyAccountRequest = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createPropertyAccountRequest, bankruptcyTractModel);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createPropertyAccountRequest);
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId:createTractModel.BankruptcyCaseId);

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

            var deleteRequest = new DeleteSelectedBankruptcyTractsReact.Request
            {
                Ids = new List<string>{ saveResult.Id }
            };

            WithAdminPermission(false);
            SubcutaneousBankruptcyTractsReactControllerWrapper.Delete(deleteRequest, expectedMessage: "Cannot delete the tract as claims have been generated for this tract.", expectSuccess:false, expectedStatusCode: 422);

            bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_admin_but_AdminApprovedDeleteKnowingThereAreClaims_is_false__Should_NOT_delete_the_Tract()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var createTractModel = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(createTractModel);
            var saveResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(createTractModel);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);
            var bankruptcyTractModel = bankruptcy.BankruptcyTracts.First();

            var createPropertyAccountRequest = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createPropertyAccountRequest, bankruptcyTractModel);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createPropertyAccountRequest);
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId:createTractModel.BankruptcyCaseId);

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

            var deleteRequest = new DeleteSelectedBankruptcyTractsReact.Request
            {
                Ids = new List<string>{ saveResult.Id },
                AdminApprovedDeleteKnowingThereAreClaims = false
            };

            WithAdminPermission();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Delete(deleteRequest, expectedMessage: "Cannot delete the tract as claims have been generated for this tract.", expectSuccess:false, expectedStatusCode:422);

            bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_valid_Id_and_there_are_Claims_and_user_is_admin_and_AdminApprovedDeleteKnowingThereAreClaims_is_true__Should_delete_the_Tract_and_child_objects()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var createTractModel = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(createTractModel);
            var saveResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(createTractModel);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(1);
            var bankruptcyTractModel = bankruptcy.BankruptcyTracts.First();

            var createPropertyAccountRequest = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createPropertyAccountRequest, bankruptcyTractModel);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createPropertyAccountRequest);
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(createPropertyAccountResult.Id);

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId:createTractModel.BankruptcyCaseId);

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
            var bankruptcyClaimTaxRecord = new BankruptcyClaimTaxRecord
            {
                ClaimType = BankruptcyClaimType.AdminExpenseClaim,
                Subjurisdiction = TestObjects.AnySubjurisdiction,
                BankruptcyPropertyAccount = bankruptcyPropertyAccount
            };
            mediator.SaveToSqlServer(bankruptcyClaimTaxRecord);
            bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(bankruptcyClaimTaxRecord);

            var deleteRequest = new DeleteSelectedBankruptcyTractsReact.Request
            {
                Ids = new List<string>{ saveResult.Id },
                AdminApprovedDeleteKnowingThereAreClaims = true
            };

            WithAdminPermission();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Delete(deleteRequest);

            bankruptcy = mediator.GetBankruptcyCase(createTractModel.BankruptcyCaseId);
            bankruptcy.BankruptcyTracts.Count.ShouldBeEqualTo(0);
            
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