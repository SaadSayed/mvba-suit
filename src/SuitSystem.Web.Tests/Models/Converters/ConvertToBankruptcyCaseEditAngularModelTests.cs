using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToBankruptcyCaseEditAngularModelTests
	{
		[TestFixture]
		public class When_asked_to_convert_BankruptcyCase_to_model : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_default_BankruptcyCase__should_not_throw_an_exception()
			{
				var bankruptcyCase = new BankruptcyCase
                {
                    Court = new BankruptcyCourt()
                };
				var converter = IoCUtility.GetInstance<ConvertToBankruptcyCaseEditAngularModel>();
				var result = converter.Convert(bankruptcyCase);
				result.ShouldNotBeNull();
			}
		}
	}
}
