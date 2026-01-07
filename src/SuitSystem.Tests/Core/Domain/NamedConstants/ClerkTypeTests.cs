using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class ClerkTypeTests
	{
		[TestFixture]
		public class When_asked_to_get_a_ClerkType_for_an_existing_key
		{
			[Test][Retry(2)]
			public void Should_get_the_clerk_type()
			{
				// ReSharper disable once AccessToStaticMemberViaDerivedType
				var clerk = ClerkType.GetFor("County Clerk");
				clerk.ShouldNotBeNull();
			}
		}
	}
}