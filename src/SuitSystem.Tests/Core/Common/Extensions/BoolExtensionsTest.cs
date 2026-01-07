using System;

using FluentAssert;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common.Extensions
{
	public class BoolExtensionsTest
	{
		[TestFixture]
		public class When_asked_to_convert_a_bool_to_Y_or_N
		{
			[Test][Retry(2)]
			public void Should_return__N__if_the_input_is_false()
			{
				const bool input = false;
                input.ToYN().ShouldBeEqualTo("N");
			}

			[Test][Retry(2)]
			public void Should_return__Y__if_the_input_is_true()
			{
				const bool input = true;
				input.ToYN().ShouldBeEqualTo("Y");
			}
		}
	}
}