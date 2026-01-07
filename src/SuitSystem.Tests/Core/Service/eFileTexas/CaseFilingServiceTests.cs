using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Tests.Core.Service.eFileTexas
{
	[UsedImplicitly]
	public class CaseFilingServiceTests
	{
		[TestFixture]
		public class When_asked_to_GetRunAfter
		{
			[Test][Retry(2)]
			public void Given_current_time_is_between_1130pm_and_midnight__should_wait_until_the_next_day_at_6am()
			{
				var current = new DateTime(2018, 7, 19, 23, 30, 0);
				var result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 60);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 20, 6, 0, 0).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());

				current = new DateTime(2018, 7, 19, 23, 59, 59);
				result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 60);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 20, 6, 0, 0).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
			}

			[Test][Retry(2)]
			public void Given_current_time_is_between_6am_and_1130pm__should_wait_the_given_number_of_seconds()
			{
				var current = new DateTime(2018, 7, 19, 6, 0, 0);
				var result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 60);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 19, 6, 1, 0).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());

				current = new DateTime(2018, 7, 19, 23, 29, 59);
				result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 11);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 19, 23, 30, 10).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
			}

			[Test][Retry(2)]
			public void Given_current_time_is_between_midnight_and_6am__should_wait_until_6am()
			{
				var current = new DateTime(2018, 7, 19, 00, 00, 0);
				var result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 60);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 19, 6, 0, 0).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());

				current = new DateTime(2018, 7, 19, 5, 59, 59);
				result = QueueRequestToSubmitEFileTexasFiling.GetRunAfter(current, 60);
				result.ShouldBeEqualTo(new DateTime(2018, 7, 19, 6, 0, 0).ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
			}
		}
	}
}