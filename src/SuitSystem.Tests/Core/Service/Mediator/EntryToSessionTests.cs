using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class EntryToSessionTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_key__Name__and_guid_value__Should_be_able_to_save_the_data()
		{
			const string key = "Name";
			RavenDocumentStoreInitializer.RebuildIndexes();

			var value = Guid.NewGuid().ToString();

			var mediator = IoCUtility.GetInstance<IMediator>();
			mediator.Send(new AddEntryToSession.Request(key, value));

			var result = mediator.TryGetEntryFromSession<string>(key);
			result.ShouldBeEqualTo(value);
		}

		[Test][Retry(2)]
		public void Given_known_data_in_the_session__Should_be_able_to_fetch_the_data_by_key()
		{
			const string key = "Name";
			var value = Guid.NewGuid().ToString();

			var mediator = IoCUtility.GetInstance<IMediator>();
			mediator.Send(new AddEntryToSession.Request(key, value));

			var result = mediator.TryGetEntryFromSession<string>(key);
			result.ShouldBeEqualTo(value);
		}

		[Test][Retry(2)]
		public void Given_known_data_in_the_session__Should_be_able_to_remove_the_data()
		{
			const string key = "Name";
			var value = Guid.NewGuid().ToString();

			var mediator = IoCUtility.GetInstance<IMediator>();
			mediator.Send(new AddEntryToSession.Request(key, value));

			var checkBefore = mediator.TryGetEntryFromSession<string>(key);
			checkBefore.ShouldBeEqualTo(value);

			mediator.Send(new RemoveEntryFromSession.Request(key));

			var checkAfter = mediator.TryGetEntryFromSession<string>(key);
			checkAfter.ShouldBeNull();
		}

		protected override void Before_First_Test()
		{
			RavenDocumentStoreInitializer.RebuildIndexes();
		}
	}
}