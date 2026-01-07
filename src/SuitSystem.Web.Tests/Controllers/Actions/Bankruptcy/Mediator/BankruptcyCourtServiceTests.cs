using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Controllers.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public class BankruptcyCourtServiceTests
    {
        [TestFixture]
        public class When_asked_for_the_Signing_Attorney : SubcutaneousIntegrationTestBase
        {
            private Attorney _attorney;

            [Test][Retry(2)]
            public void Should_return_the_attorney_marked_as_default_for_Bankruptcies()
            {
                var result = IoCUtility.GetInstance<IMediator>().Send(new TryGetBankruptcySigningAttorney.Request()).Result;
                result.ShouldBeSameInstanceAs(_attorney);
            }

            protected override void Before_Each_Test()
            {
                var result = IoCUtility.GetInstance<IMediator>().Send(new TryGetBankruptcySigningAttorney.Request()).Result;
                if (!(result is null))
                {
                    _attorney = result;
                }
                else
                {
                    _attorney = new Attorney
                    {
                        Name = "Gordon, Lee",
                        Signature = "Lee Gordon",
                        IsDefaultBankruptcyAttorney = true,
                        Key = "lee"
                    };
                    Repository.Save(_attorney);
                }
            }
        }
    }
}