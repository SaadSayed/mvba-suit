using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Tests.Core.Common.Constants
{
	[TestFixture]
	public class SystemDefaultsTests
	{
		[Test][Retry(2)]
		public void CompanyMailingAddress_should_have_data()
		{
			SystemDefaults.CompanyMailingAddress.ShouldBeEqualTo(SystemDefaults.CompanyMailingAddressStreet + ", " + SystemDefaults.CompanyMailingAddressCity + ", " + SystemDefaults.DefaultStateCode + " " + SystemDefaults.CompanyMailingAddressZipCode);
		}
	}
}