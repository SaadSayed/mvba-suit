using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToBankruptcyCaseViewModelTests
	{
		[TestFixture]
		public class When_asked_to_ConvertAttorney
		{
			[Test][Retry(2)]
			public void Given_the_attorney_does_not_have_a_service_type__Should_set_service_type_to_null()
			{
				var input = new BankruptcyAttorney
				{
					ServiceType = null
				};
				var result = ConvertToBankruptcyCaseViewModel.ConvertAttorney(input);
				result.ServiceType.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_attorney_has_Fax_service_type__Should_set_service_type()
			{
				var input = new BankruptcyAttorney
				{
					ServiceType = BankruptcyServiceType.Fax
				};
				var result = ConvertToBankruptcyCaseViewModel.ConvertAttorney(input);
				result.ServiceType.ShouldBeEqualTo(BankruptcyServiceType.Fax.Description);
			}
		}
	}
}