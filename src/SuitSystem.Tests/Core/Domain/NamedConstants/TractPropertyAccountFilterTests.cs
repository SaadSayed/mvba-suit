using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class TractPropertyAccountFilterTests
	{
		[TestFixture]
		public class When_asked_for_Active_matches
		{
			[Test][Retry(2)]
			public void Given_a_tract_with_1_inactive_and_1_active_tract_property_account__should_only_return_the_active_ones()
			{
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "a",
					                                Inactive = true
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "b",
					                                Inactive = false
				                                });
				var result = TractPropertyAccountFilter.Active.GetFrom(tract).ToList();
				result.Count.ShouldBeEqualTo(1);
				result.First().AccountNumber.ShouldBeEqualTo("b");
			}
		}

		[TestFixture]
		public class When_asked_for_All_matches
		{
			[Test][Retry(2)]
			public void Given_a_tract_with_1_inactive_and_1_active_tract_property_account__should_return_both()
			{
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "a",
					                                Inactive = true
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "b",
					                                Inactive = false
				                                });
				var result = TractPropertyAccountFilter.All.GetFrom(tract).ToList();
				result.Count.ShouldBeEqualTo(2);
			}
		}
	}
}