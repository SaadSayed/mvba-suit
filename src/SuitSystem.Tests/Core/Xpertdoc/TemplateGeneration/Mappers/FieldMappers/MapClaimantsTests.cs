using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapClaimantsTests
	{
		[TestFixture]
		public class When_asked_to_get_property_type_description_with_null : IntegrationTestBase
		{
			private PropertyAccountType _accountType;
			private MapClaimants _mapClaimants;
			private string _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mapClaimants = IoCUtility.GetInstance<MapClaimants>();
			}

			[Test][Retry(2)]
			public void Should_return_real()
			{
				Test.Given(_mapClaimants)
					.When(Asked_to_get_property_type_description)
					.With(null_property_account)
					.Should(Return_real)
					.Verify();
			}

			private void Asked_to_get_property_type_description()
			{
				_result = MapClaimants.GetDescription(_accountType);
			}

			private void Return_real()
			{
				_result.ShouldBeEqualTo("real property");
			}

			private void null_property_account()
			{
				_accountType = null;
			}
		}

		[TestFixture]
		public class When_asked_to_get_property_type_description_with_oil : IntegrationTestBase
		{
			private PropertyAccountType _accountType;
			private MapClaimants _mapClaimants;
			private string _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mapClaimants = IoCUtility.GetInstance<MapClaimants>();
			}

			[Test][Retry(2)]
			public void Should_return_oil()
			{
				Test.Given(_mapClaimants)
					.When(Asked_to_get_property_type_description)
					.With(Oil_property_account)
					.Should(Return_minerals)
					.Verify();
			}

			private void Asked_to_get_property_type_description()
			{
				_result = MapClaimants.GetDescription(_accountType);
			}

			private void Oil_property_account()
			{
				_accountType = PropertyAccountType.Oil;
			}

			private void Return_minerals()
			{
				_result.ShouldBeEqualTo("minerals");
			}
		}

		[TestFixture]
		public class When_asked_to_get_property_type_description_with_other : IntegrationTestBase
		{
			private PropertyAccountType _accountType;
			private MapClaimants _mapClaimants;
			private string _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mapClaimants = IoCUtility.GetInstance<MapClaimants>();
			}

			[Test][Retry(2)]
			public void Should_return_underline()
			{
				Test.Given(_mapClaimants)
					.When(Asked_to_get_property_type_description)
					.With(Other_property_account)
					.Should(Return_underline)
					.Verify();
			}

			private void Asked_to_get_property_type_description()
			{
				_result = MapClaimants.GetDescription(_accountType);
			}

			private void Other_property_account()
			{
				_accountType = PropertyAccountType.Other;
			}

			private void Return_underline()
			{
				_result.ShouldBeEqualTo("___________ property");
			}
		}

		[TestFixture]
		public class When_asked_to_get_property_type_description_with_real : IntegrationTestBase
		{
			private PropertyAccountType _accountType;
			private MapClaimants _mapClaimants;
			private string _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mapClaimants = IoCUtility.GetInstance<MapClaimants>();
			}

			[Test][Retry(2)]
			public void Should_return_real()
			{
				Test.Given(_mapClaimants)
					.When(Asked_to_get_property_type_description)
					.With(Real_property_account)
					.Should(Return_real)
					.Verify();
			}

			private void Asked_to_get_property_type_description()
			{
				_result = MapClaimants.GetDescription(_accountType);
			}

			private void Real_property_account()
			{
				_accountType = PropertyAccountType.Real;
			}

			private void Return_real()
			{
				_result.ShouldBeEqualTo("real property");
			}
		}
	}
}