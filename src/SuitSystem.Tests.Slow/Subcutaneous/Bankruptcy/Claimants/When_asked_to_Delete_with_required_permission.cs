using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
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
        public void Should_delete_the_Claimant()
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
            SubcutaneousBankruptcyClaimantsReactControllerWrapper.Delete(first.Id);

            bankruptcy = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcy.Claimants.Count.ShouldBeEqualTo(0);
        }
    }
}