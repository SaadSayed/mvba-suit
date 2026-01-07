using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.ControllerService
{
	[UsedImplicitly]
	public class ConvertToAccountHoldInfoTests
	{
		[TestFixture]
		public class When_asked_to_convert : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_user_is_null__should_set_name_to__unknown()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var userCache = new UserCache(Array.Empty<User>(), null);
				var searchResult = new HoldReportIndex.HoldReportSearchFields
				{
					HoldKey = "Other"
				};
				var result = mediator.Send(new ConvertToAccountHoldInfo.Request(searchResult, userCache)).Result;
				result.HoldUser.ShouldBeEqualTo(ConvertToAccountHoldInfo.UnknownUserName);
			}
			[Test][Retry(2)]
			public void Given_user_is_not_in_lookup__should_set_name_to__unknown()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var userCache = new UserCache(Array.Empty<User>(), null);
				var searchResult = new HoldReportIndex.HoldReportSearchFields
				{
					HoldUser = "bob",
					HoldKey = "Other"
				};
				var result = mediator.Send(new ConvertToAccountHoldInfo.Request(searchResult, userCache)).Result;
				result.HoldUser.ShouldBeEqualTo(ConvertToAccountHoldInfo.UnknownUserName);
			}
		}
	}
}