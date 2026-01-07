using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Tests.Core.Common.Messaging.SuitSystem.Messages
{
	[UsedImplicitly]
	public class PropertyAccountHoldTests
	{
		[TestFixture]
		public class When_asked_for_ToString
		{
			[Test][Retry(2)]
			public void Given_two_Holds_of_the_different_type_created_by_the_same_user__should_get_different_results()
			{
				var hold1 = new PropertyAccountHold
				{
					AlteringUser = "Bob",
					HoldKey = "Over65"
				};
				var hold2 = new PropertyAccountHold
				{
					AlteringUser = "Bob",
					HoldKey = "Other"
				};
				hold1.ToString().ShouldNotBeEqualTo(hold2.ToString());
			}

			[Test][Retry(2)]
			public void Given_two_Holds_of_the_same_type_created_by_different_users__should_get_same_results()
			{
				var hold1 = new PropertyAccountHold
				{
					AlteringUser = "Bob",
					HoldKey = "Other"
				};
				var hold2 = new PropertyAccountHold
				{
					AlteringUser = "Mary",
					HoldKey = "Other"
				};
				hold1.ToString().ShouldBeEqualTo(hold2.ToString());
			}

			[Test][Retry(2)]
			public void
				Given_two_Holds_of_the_same_type_created_by_the_a_non_dataload_user_and_the_dataload__should_get_different_results()
			{
				var hold1 = new PropertyAccountHold
				{
					AlteringUser = global::SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName,
					HoldKey = "Other"
				};
				var hold2 = new PropertyAccountHold
				{
					AlteringUser = "Bob",
					HoldKey = "Other"
				};
				hold1.ToString().ShouldNotBeEqualTo(hold2.ToString());
			}
		}
	}
}