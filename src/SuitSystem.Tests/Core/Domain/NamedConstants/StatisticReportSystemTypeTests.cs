using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using NUnit.Framework;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class StatisticReportSystemTypeTests
	{
		[TestFixture]
		public class When_asked_for_a_StatisticReportSystemType
		{
			private string _key;
			private StatisticReportSystemType _result;

			[Test][Retry(2)]
			public void Given_null()
			{
				Test.Static()
				    .When(Asked_for_a_StatisticReportSystemType)
				    .With(An_invalid_key)
				    .Should(Return_the_designated_default)
				    .Verify();
			}

			private void An_invalid_key()
			{
				_key = null;
			}

			private void Asked_for_a_StatisticReportSystemType()
			{
				_result = StatisticReportSystemType.GetFor(_key).OrDefault();
			}

			private void Return_the_designated_default()
			{
				_result.ShouldNotBeNull();
				ReferenceEquals(_result, NamedConstantExtensions.DefaultValue<StatisticReportSystemType>()).ShouldBeTrue();
			}
		}
	}
}