using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class SoldPropertyAccountConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_tract_with_1_inactive_and_1_active_tract_property_account__should_only_return_the_active_property_account()
			{
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount{AccountNumber = "a", Inactive = true, Jurisdiction = new Jurisdiction()});
				tract.TractPropertyAccounts.Add(new TractPropertyAccount{AccountNumber = "b", Jurisdiction = new Jurisdiction()});
				var saleTract = new SaleTract
				                {
					                Tract = tract
				                };
				var result = ConvertToSoldPropertyAccountModelForTemplatesList.Convert(saleTract);
				result.Count.ShouldBeEqualTo(1);
				result[0].AccountNumber.ShouldBeEqualTo("b"); // account number of the active tract
			}
		}
	}
}