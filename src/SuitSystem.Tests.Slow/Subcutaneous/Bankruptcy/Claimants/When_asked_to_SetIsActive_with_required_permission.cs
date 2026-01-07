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

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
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
        public void Given_IsActive_is_false__Should_Deactivate_the_Claimant()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));

            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.Claimants.Count.ShouldBeEqualTo(1);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.SetIsActive(new ChangeBankruptcyClaimantIsActive.Request{Id = first.Id, IsActive = false});

            bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.Claimants.Count.ShouldBeEqualTo(1);
            var claimant = bankruptcy.Claimants.Single();
            claimant.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_IsActive_is_true__Should_Reactivate_the_Claimant()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));

            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.Claimants.Count.ShouldBeEqualTo(1);
            var claimant = bankruptcy.Claimants.Single();
            claimant.Inactive = true;
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.SetIsActive(new ChangeBankruptcyClaimantIsActive.Request { Id = first.Id, IsActive = true });

            bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.Claimants.Count.ShouldBeEqualTo(1);
            claimant = bankruptcy.Claimants.Single();
            claimant.Inactive.ShouldBeFalse();
        }

    }
}