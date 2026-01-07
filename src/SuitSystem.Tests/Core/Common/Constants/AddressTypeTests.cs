using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Tests.Core.Common.Constants
{
	[UsedImplicitly]
	public class InformationSourceTests
	{
		[TestFixture]
		public class Attribute_tests
		{
			[Test][Retry(2)]
			public void The_description_for__Tax_Office__type_should_be__Tax_Office_Address()
			{
				var informationSource = InformationSource.GetFor("Tax Office");
				informationSource.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
				informationSource.Description.ShouldBeEqualTo("Tax Office Address");
			}

			[Test][Retry(2)]
			public void The_key_for__Tax_Office__type_should_be__Tax_Office()
			{
				var informationSource = InformationSource.GetFor("Tax Office");
				informationSource.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
				informationSource.Key.ShouldBeEqualTo("taxoffice");
				informationSource.DatabaseKey.ShouldBeEqualTo("Tax Office");
			}
		}

		[TestFixture]
		public class When_asked_if_a_key_IsMvba
		{
			[Test][Retry(2)]
			public void Given_null__should_return_false()
			{
				InformationSource.IsMvba(null).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_something_that_is_not_the_TaxOffice_key__should_return_false()
			{
				InformationSource.IsMvba("x").ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_InformationSource_TaxOffice_DatabaseKey__should_return_true()
			{
				InformationSource.IsMvba(InformationSource.MVBA.DatabaseKey).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_InformationSource_TaxOfficeKey__should_return_true()
			{
				InformationSource.IsMvba(InformationSource.MvbaKey).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_TaxOffice_key__should_return_true()
			{
				InformationSource.IsMvba(InformationSource.MVBA.Key).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_if_a_key_IsTaxOffice
		{
			[Test][Retry(2)]
			public void Given_null__should_return_false()
			{
				InformationSource.IsTaxOffice(null).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_something_that_is_not_the_TaxOffice_key__should_return_false()
			{
				InformationSource.IsTaxOffice("x").ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_InformationSource_TaxOffice_DatabaseKey__should_return_true()
			{
				InformationSource.IsTaxOffice(InformationSource.TaxOffice.DatabaseKey).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_InformationSource_TaxOfficeKey__should_return_true()
			{
				InformationSource.IsTaxOffice(InformationSource.TaxOfficeKey).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_TaxOffice_key__should_return_true()
			{
				InformationSource.IsTaxOffice(InformationSource.TaxOffice.Key).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_get_an_InformationSource
		{
			[Test][Retry(2)]
			public void Should_be_able_to_get__Tax_Office__type_by_its_description()
			{
				var informationSource = InformationSource.GetFor("Tax Office Address");
				informationSource.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_get__Tax_Office__type_by_its_key()
			{
				var informationSource = InformationSource.GetFor("Tax Office");
				informationSource.ShouldNotBeNull();
			}
		}
	}
	[UsedImplicitly]
	public class AddressTypeTests
	{
		[TestFixture]
		public class Attribute_tests
		{
			[Test][Retry(2)]
			public void The_description_for__Tax_Office__type_should_be__Tax_Office_Address()
			{
				var addressType = AddressType.GetFor("Tax Office");
				addressType.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
				addressType.Description.ShouldBeEqualTo("Tax Office Address");
			}

			[Test][Retry(2)]
			public void The_key_for__Tax_Office__type_should_be__Tax_Office()
			{
				var addressType = AddressType.GetFor("Tax Office");
				addressType.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
				addressType.Key.ShouldBeEqualTo("taxoffice");
				addressType.DatabaseKey.ShouldBeEqualTo("Tax Office");
			}
		}


		[TestFixture]
		public class When_asked_to_get_an_AddressType
		{
			[Test][Retry(2)]
			public void Should_be_able_to_get__Tax_Office__type_by_its_description()
			{
				var addressType = AddressType.GetFor("Tax Office Address");
				addressType.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_get__Tax_Office__type_by_its_key()
			{
				var addressType = AddressType.GetFor("Tax Office");
				addressType.ShouldNotBeNull();
			}
		}
	}
}