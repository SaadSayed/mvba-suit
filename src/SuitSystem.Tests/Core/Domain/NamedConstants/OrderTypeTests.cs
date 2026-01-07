using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class OrderTypeTests
	{
		[TestFixture]
		public class When_asked_for_a_OrderType
		{
			private string _key;
			private OrderType _result;

			[Test][Retry(2)]
			public void Given_null()
			{
				Test.Static()
					.When(Asked_for_a_OrderType)
					.With(An_invalid_key)
					.Should(Return_the_designated_default)
					.Verify();
			}

			private void An_invalid_key()
			{
				_key = null;
			}

			private void Asked_for_a_OrderType()
			{
				_result = OrderType.GetFor(_key).OrDefault();
			}

			private void Return_the_designated_default()
			{
				_result.ShouldNotBeNull();
				ReferenceEquals(_result, NamedConstantExtensions.DefaultValue<OrderType>()).ShouldBeTrue();
			}
		}
	}
}