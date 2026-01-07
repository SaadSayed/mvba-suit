using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_SetIsActive_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTractsReactControllerWrapper.SetIsActive(new ChangeBankruptcyTractIsActive.Request{Id = "x", IsActive = false}, expectSuccess: false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Give_IsActive_is_false__Should_Deactivate_the_Tract()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(createResult.Id);
            tract.Inactive.ShouldBeFalse();

            SubcutaneousBankruptcyTractsReactControllerWrapper.SetIsActive(new ChangeBankruptcyTractIsActive.Request{Id = createResult.Id, IsActive = false});

            tract = mediator.GetBankruptcyTract(createResult.Id);
            tract.Inactive.ShouldBeTrue();
            var history = tract.BankruptcyCase.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var deactivatedHistory = history.Where(x => x.LastActionMessage.Contains("deactivated")).ToList();
            deactivatedHistory.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_IsActive_is_true__Should_Reactivate_the_Tract()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));

            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var tract = mediator.GetBankruptcyTract(createResult.Id);
            tract.Inactive.ShouldBeFalse();

            tract.Inactive = true;

            SubcutaneousBankruptcyTractsReactControllerWrapper.SetIsActive(new ChangeBankruptcyTractIsActive.Request{Id=createResult.Id, IsActive=true});

            tract = mediator.GetBankruptcyTract(createResult.Id);
            tract.Inactive.ShouldBeFalse();
            var history = tract.BankruptcyCase.BankruptcyCaseHistory;
            // ReSharper disable once PossibleNullReferenceException
            var reactivatedHistory = history.Where(x => x.LastActionMessage.Contains("reactivated")).ToList();
            reactivatedHistory.Count.ShouldBeEqualTo(1);
        }

    }
}