using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    public class When_asked_to_SetIsActive_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Give_IsActive_is_false__Should_Deactivate_the_PropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var saveResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.SetIsActive(new ChangeBankruptcyPropertyAccountIsActive.Request{Id = saveResult.Id, IsActive = false});

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
            var bpa = mediator.GetBankruptcyPropertyAccount(saveResult.Id);
            bpa.Inactive.ShouldBeTrue();

            var history = tract.BankruptcyCase.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var deactivatedHistory = history.Where(x => x.LastActionMessage.Contains("deactivated")).ToList();
            deactivatedHistory.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_IsActive_is_true__Should_Reactivate_the_PropertyAccount()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var saveResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);

            var bpa = mediator.GetBankruptcyPropertyAccount(saveResult.Id);
            bpa.Inactive = true;

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.SetIsActive(new ChangeBankruptcyPropertyAccountIsActive.Request{Id=saveResult.Id, IsActive = true});

            tract = mediator.GetBankruptcyTract(model.TractId);
            tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
            bpa = mediator.GetBankruptcyPropertyAccount(saveResult.Id);
            bpa.Inactive.ShouldBeFalse();

            var history = tract.BankruptcyCase.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var reactivatedHistory = history.Where(x => x.LastActionMessage.Contains("reactivated")).ToList();
            reactivatedHistory.Count.ShouldBeEqualTo(1);
        }

    }
}