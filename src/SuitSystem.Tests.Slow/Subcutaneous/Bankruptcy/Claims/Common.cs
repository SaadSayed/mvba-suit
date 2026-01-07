using System;
using System.Linq;

using FluentAssert;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claims
{
    public static class Common
    {
        public static BankruptcyClaim CreateClaim()
        {
            // create case with property account and taxes from enterprise property account
            var mediator = IoCUtility.GetInstance<IMediator>();
            var account = PropertyAccounts_React.Common.GetRandomEnterprisePropertyAccount();
            var propertyAccountModel = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(propertyAccountModel);
            account.EnterprisePropertyAccountId.ShouldNotBeNullOrEmpty();
            propertyAccountModel.EnterprisePropertyAccountId = account.EnterprisePropertyAccountId;
            var propertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(propertyAccountModel);

            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(propertyAccountResult.Id);

            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(model, bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.Id.ToString());
            var claimantCreateResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);

            claimantCreateResult.Count.ShouldBeEqualTo(1);
            var first = claimantCreateResult.First();
            var claimant = mediator.GetClaimant(first.Id);
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = DateTime.Now,
                BankruptcyCase = claimant.BankruptcyCase,
                CreatedBy = mediator.CurrentUser(),
                Document = DocumentType.None,
                Event = BankruptcyCaseEventType.Comment,
                Details = "foo"
            };
            var bankruptcyClaimTaxRecords = DocumentType.AdminExpenseClaim.TaxRecordSource
                .GetBankruptcyTaxRecords(null, bankruptcyPropertyAccount).ToList();

            var claim = new BankruptcyClaim
            {
                BankruptcyPropertyAccount = bankruptcyPropertyAccount,
                BankruptcyCaseEvent = bankruptcyCaseEvent,
                BaseTax = bankruptcyClaimTaxRecords.Sum(x => x.BaseTax),
                TotalDue = bankruptcyClaimTaxRecords.Sum(x => x.CurrentTotalDue),
                Claimant = claimant,
                YearsDue = bankruptcyClaimTaxRecords.Select(x => x.TaxYear).ToList().GroupNumbersAsText(),
                EstimatedYears = "2025"
            };
            claimant.AddBankruptcyClaim(claim);
            bankruptcyCaseEvent.AddBankruptcyClaim(claim);
            mediator.SaveToSqlServer(claim);

            return claim;
        }

    }
}
