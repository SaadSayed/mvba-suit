using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Dataload;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class SendDataloadNotificationTests
	{
		[TestFixture]
		public class When_asked_to_SynchronizeJurisdictionDataloadNotificationRecipients
		{
			[Test][Retry(2)]
			public void Given_no_users_added_or_removed__should_not_change_the_Jurisdiction_users()
			{
				var bob = new User { LoginName = "bob" };
				var changedUsers = new List<User>
				{
					bob
				};
				var jurisdiction = new Jurisdiction();
				jurisdiction.DataloadNotificationRecipients.Add(bob);
				var anyChanged = SendDataloadNotificationAngular.SynchronizeJurisdictionDataloadNotificationRecipients2(changedUsers, jurisdiction);
				anyChanged.ShouldBeFalse();
				jurisdiction.DataloadNotificationRecipients.Count.ShouldBeEqualTo(1);
				jurisdiction.DataloadNotificationRecipients.Single().ShouldBeSameInstanceAs(bob);
			}

			[Test][Retry(2)]
			public void Given_users_are_added__should_update_the_Jurisdiction_users()
			{
				var bob = new User { LoginName = "bob" };
				var mary = new User { LoginName = "mary" };
				var changedUsers = new List<User>
				{
					bob,
					mary
				};
				var jurisdiction = new Jurisdiction();
				jurisdiction.DataloadNotificationRecipients.Add(bob);
				var anyChanged = SendDataloadNotificationAngular.SynchronizeJurisdictionDataloadNotificationRecipients2(changedUsers, jurisdiction);
				anyChanged.ShouldBeTrue();
				jurisdiction.DataloadNotificationRecipients.Count.ShouldBeEqualTo(2);
				jurisdiction.DataloadNotificationRecipients.ShouldContainAll(new[] { bob, mary });
			}

			[Test][Retry(2)]
			public void Given_users_are_removed__should_update_the_Jurisdiction_users()
			{
				var bob = new User { LoginName = "bob" };
				var mary = new User { LoginName = "mary" };
				var changedUsers = new List<User>
				{
					bob
				};
				var jurisdiction = new Jurisdiction();
				jurisdiction.DataloadNotificationRecipients.Add(bob);
				jurisdiction.DataloadNotificationRecipients.Add(mary);
				var anyChanged = SendDataloadNotificationAngular.SynchronizeJurisdictionDataloadNotificationRecipients2(changedUsers, jurisdiction);
				anyChanged.ShouldBeTrue();
				jurisdiction.DataloadNotificationRecipients.Count.ShouldBeEqualTo(1);
				jurisdiction.DataloadNotificationRecipients.ShouldContainAll(new[] { bob });
			}
		}
	}
}