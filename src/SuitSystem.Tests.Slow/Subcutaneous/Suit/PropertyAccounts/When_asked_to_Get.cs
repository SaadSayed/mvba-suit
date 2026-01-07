using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.PropertyAccounts
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_property_account_that_has_unlinked_EnterprisePropertyAccountId__should_return_empty_EnterprisePropertyAccountId()
        {
            var (tract, _) = Common.CreateCaseAndTract();
            var model = SubcutaneousTractPropertyAccountControllerWrapper.New(tract.Id.ToString());
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousTractPropertyAccountControllerWrapper.Save(model);

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetTractPropertyAccount(saveResult.Id);
            propertyAccount.EnterprisePropertyAccountId = "L014_12312";

            var getResult = SubcutaneousTractPropertyAccountControllerWrapper.Edit(saveResult.Id);
            getResult.EnterprisePropertyAccountId.ShouldBeNull();
        }
    }
}