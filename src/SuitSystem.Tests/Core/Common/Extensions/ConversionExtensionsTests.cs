using System;

using FluentAssert;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common.Extensions
{
	public class ConversionExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_convert_an_object_to_a_DateTime
		{
			[Test][Retry(2)]
			public void Should_convert_the_object_to_DateTime()
			{
				object input = "10/08/2004";
				input.ToDateTime().ShouldBeEqualTo(Convert.ToDateTime(input));
			}

			[Test][Retry(2)]
			public void Should_throw_an_ArgumentNullException_if_the_object_is_null()
			{
				const object input = null;
				Assert.Throws<ArgumentNullException>(() => input.ToDateTime());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_object_to_a_decimal
		{
			[Test][Retry(2)]
			public void Should_convert_the_object_to_decimal()
			{
				object input = "2.0";
				input.ToDecimal().ShouldBeEqualTo(Convert.ToDecimal(input));
			}

			[Test][Retry(2)]
			public void Should_throw_an_ArgumentNullException_if_the_object_is_null()
			{
				const object input = null;
				Assert.Throws<ArgumentNullException>(() => input.ToDecimal());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_object_to_an_Int32
		{
			[Test][Retry(2)]
			public void Should_convert_the_object_to_Int()
			{
				object input = "2";
				input.ToInt32().ShouldBeEqualTo(Convert.ToInt32(input));
			}

			[Test][Retry(2)]
			public void Should_throw_an_ArgumentNullException_if_the_object_is_null()
			{
				const object input = null;
				Assert.Throws<ArgumentNullException>(() => input.ToInt32());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_object_to_nullable_DateTime
		{
			[Test][Retry(2)]
			public void Should_convert_the_object_to_DateTime()
			{
				object input = "10/08/2004";
				input.ToNullableDateTime().ShouldBeEqualTo(Convert.ToDateTime(input));
			}

			[Test][Retry(2)]
			public void Should_return_null_if_the_object_is_null()
			{
				const object input = null;
				input.ToNullableDateTime().ShouldBeEqualTo(null);
			}
		}
	}
}