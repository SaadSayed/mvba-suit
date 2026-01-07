using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Tests.Core.Common.Extensions
{
	public class TExtensionsTest
	{
		[TestFixture]
		public class When_asked_to_convert_a_nullable_value_to_default_type
		{
			[Test][Retry(2)]
			public void Should_return_null_if_the_value_is_0()
			{
				const int actualValue = 0;
				actualValue.ToNullableValue().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_the_value_type()
			{
				const int actualValue = 6;
				actualValue.ToNullableValue().ShouldBeEqualTo(6);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_struct_ToSingleItemArray
		{
			[Test][Retry(2)]
			public void Should_succeed()
			{
				const int input = 6;
				var result = input.ToSingleItemArray();
				result.ShouldNotBeNull();
				result.Length.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo(input);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_IList_ToSingleItemArray
		{
			[Test][Retry(2)]
			public void Should_succeed()
			{
				var item = new Foo
					{
						Value = 6
					};
				IList<Foo> input = new List<Foo>
					{
						item
					};
				var result = input.ToSingleItemArray();
				result.ShouldNotBeNull();
				result.Length.ShouldBeEqualTo(1);
				result[0].ShouldNotBeNull();
				result[0].Count.ShouldBeEqualTo(1);
				result[0][0].ShouldBeEqualTo(item);
			}

			public class Foo
			{
				public int Value;
			}
		}

		[TestFixture]
		public class When_asked_to_convert_an_object_ToSingleItemArray
		{
			[Test][Retry(2)]
			public void Should_succeed()
			{
				var input = new Foo
					{
						Value = 6
					};
				var result = input.ToSingleItemArray();
				result.ShouldNotBeNull();
				result.Length.ShouldBeEqualTo(1);
				result[0].ShouldBeEqualTo(input);
			}

			public class Foo
			{
				public int Value;
			}
		}

		[TestFixture]
		public class When_asked_to_convert_the_value
		{
			[Test][Retry(2)]
			public void Should_get_the_specified_default_value_if_the_item_is_null()
			{
				const string input = null;
				const int defaultValue = 0;
				var result = input.ConvertIfNotNull(x => x.Length, defaultValue);
				result.ShouldBeEqualTo(defaultValue);
			}

			[Test][Retry(2)]
			public void Should_get_the_specified_property_value_if_the_item_is_null()
			{
				const string input = "Test";
				const int defaultValue = 0;
				var result = input.ConvertIfNotNull(x => x.Length, defaultValue);
				result.ShouldBeEqualTo(input.Length);
			}
		}
	}
}