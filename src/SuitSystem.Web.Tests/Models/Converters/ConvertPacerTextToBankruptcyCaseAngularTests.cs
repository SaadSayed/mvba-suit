using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertPacerTextToBankruptcyCaseAngularTests
	{
		[TestFixture]
		public class When_asked_to_FormatBankruptcyCaseNumber
		{
			[Test][Retry(2)]
			public void Given_0004300__should_return__00_DASH_04300()
			{
				const string input = "0004300";
				var result = PopulateBankruptcyCaseAngular.FormatBankruptcyCaseNumber(input);
				result.ShouldBeEqualTo("00-04300");
			}
		}
	}
}