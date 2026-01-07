using System;

using FluentAssert;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common.Extensions
{
	public class ObjectExtensionsTest
	{
		[TestFixture]
		public class When_asked_to_convert_DBNull_To_Null
		{
			[Test][Retry(2)]
			public void Should_return_Null_given_DBNull()
			{
				var input = DBNull.Value;
				var result = input.DbNullToNull();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_Null_given_Null()
			{
				const object input = null;
				var result = input.DbNullToNull();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_return_original_object_if_not_DBNull()
			{
				const int expected = 6;
				object input = expected;
				var result = input.DbNullToNull();
				result.ShouldBeEqualTo(expected);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_Null_to_DBNull
		{
			[Test][Retry(2)]
			public void Should_return_DBNull_given_null()
			{
				const string input = null;
				var result = input.NullToDBNull();
				result.ShouldBeEqualTo(DBNull.Value);
			}

			[Test][Retry(2)]
			public void Should_return_original_object_if_not_Null()
			{
				const string input = "foo";
				var result = input.NullToDBNull();
				result.ShouldBeEqualTo(input);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_Null_to_DBNull_given_nullable
		{
			[Test][Retry(2)]
			public void Should_return_DBNull_given_null()
			{
				int? input = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.NullToDBNull();
				result.ShouldBeEqualTo(DBNull.Value);
			}

			[Test][Retry(2)]
			public void Should_return_original_object_value_if_not_Null()
			{
				int? input = 6;
				var result = input.NullToDBNull();
				result.ShouldBeEqualTo(input.Value);
			}
		}
	}
}