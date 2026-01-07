using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Extensions
{
	[UsedImplicitly]
	public class DateTimeExtensionsTests
	{
		[TestFixture]
		public class When_asked_to_ConvertToUTCDateTimeIfTimeZoneIsNotUTC
		{
			[Test][Retry(2)]
			public void Given_NULL__should_return_null()
			{
				DateTime? input = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Local__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeGreaterThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Unspecified__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeGreaterThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Utc__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Local__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeGreaterThan(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Unspecified__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeGreaterThan(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Utc__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}
		}

		[TestFixture]
		public class When_asked_to_ConvertToLocalDateTimeIfTimeZoneIsUTC
		{
			[Test][Retry(2)]
			public void Given_NULL__should_return_null()
			{
				DateTime? input = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Local__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Unspecified__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Unspecified);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Utc__should_return_the_DateTime_with_Kind_set_to_Local()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.TryConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Value.Hour.ShouldBeLessThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Local__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.ConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Unspecified__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.ConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Unspecified);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Utc__should_return_the_DateTime_with_Kind_set_to_Local()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.ConvertToLocalDateTimeIfTimeZoneIsUTC();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Hour.ShouldBeLessThan(input.Hour);
			}
		}

		[TestFixture]
		public class When_asked_to_ConvertUTCToLocalDateTime
		{
			[Test][Retry(2)]
			public void Given_NULL__should_return_null()
			{
				DateTime? input = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.TryConvertUTCToLocalDateTime();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Local__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.TryConvertUTCToLocalDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Unspecified__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.TryConvertUTCToLocalDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Unspecified);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Utc__should_return_the_DateTime_with_Kind_set_to_Local()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.TryConvertUTCToLocalDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Value.Hour.ShouldBeLessThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Local__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.ConvertUTCToLocalDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Unspecified__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.ConvertUTCToLocalDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Unspecified);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Utc__should_return_the_DateTime_with_Kind_set_to_Local()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.ConvertUTCToLocalDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Local);
				result.Hour.ShouldBeLessThan(input.Hour);
			}
		}

		[TestFixture]
		public class When_asked_to_ConvertLocalToUTCDateTime
		{
			[Test][Retry(2)]
			public void Given_NULL__should_return_null()
			{
				DateTime? input = null;
				// ReSharper disable once ExpressionIsAlwaysNull
				var result = input.TryConvertLocalToUTCDateTime();
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Local__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.TryConvertLocalToUTCDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeGreaterThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Unspecified__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.TryConvertLocalToUTCDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeGreaterThan(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_Nullable_DateTime_with_Kind_set_to__Utc__should_return_the_input()
			{
				DateTime? input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.TryConvertLocalToUTCDateTime();
				result.ShouldNotBeNull();
				// ReSharper disable once PossibleInvalidOperationException
				result.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Value.Hour.ShouldBeEqualTo(input.Value.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Local__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Local);
				var result = input.ConvertLocalToUTCDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeGreaterThan(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Unspecified__should_return_the_DateTime_with_Kind_set_to_UTC()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Unspecified);
				var result = input.ConvertLocalToUTCDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeGreaterThan(input.Hour);
			}

			[Test][Retry(2)]
			public void Given_a_DateTime_with_Kind_set_to__Utc__should_return_the_input()
			{
				var input = new DateTime(2016, 2, 26, 12, 27, 1, DateTimeKind.Utc);
				var result = input.ConvertLocalToUTCDateTime();
				result.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
				result.Hour.ShouldBeEqualTo(input.Hour);
			}
		}
	}
}