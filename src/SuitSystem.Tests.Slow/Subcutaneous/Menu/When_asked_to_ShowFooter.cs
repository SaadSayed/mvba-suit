using System.Reflection;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Menu
{
    [TestFixture]
    public class When_asked_to_ShowFooter : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_success__should_populate_CopyrightYear()
        {
            var footer = SubcutaneousMenuReactControllerWrapper.ShowFooter();
            footer.CopyrightYear.ShouldBeEqualTo($"2008-{IoCUtility.GetInstance<IMediator>().CurrentDateTime().Year}");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CompanyName()
        {
            var footer = SubcutaneousMenuReactControllerWrapper.ShowFooter();
            footer.CompanyName.ShouldBeEqualTo($"{SystemDefaults.CompanyName} Attorneys at Law.");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BuildInfo()
        {
            var footer = SubcutaneousMenuReactControllerWrapper.ShowFooter();
            footer.BuildInfo.ShouldBeEqualTo($"Build: {((AssemblyInformationalVersionAttribute)Assembly.GetAssembly(typeof(SaleController)).GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)[0]).InformationalVersion}");
        }
   }
}