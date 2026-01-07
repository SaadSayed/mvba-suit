using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class WriteMassMailReportAccountFileTests
	{
		[UsedImplicitly]
		public class MassMailAccountFileColumnTests
		{
			[TestFixture]
			public class When_asked_to_build_the_LegalDescription
			{
				[Test][Retry(2)]
				public void Given_a_null_LegalInfo_property__should_return_empty_string()
				{
					var enterprisePropertyAccount = new EnterprisePropertyAccount
					{
						LegalInfo = null
					};

					var value = WriteMassMailReportCsgAccountsFile.MassMailAccountFileColumn.LegalDescription.GetValue(null, enterprisePropertyAccount);
					value.ShouldBeEqualTo("");
				}
			}
		}
	}
}