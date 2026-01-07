using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class GetStatesForCountryOrderedByDisplayOrderNumberTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_UnitedStates__Should_return_the_US_states_ordered_by_display_order_number()
		{
			var unitedStates = Country.UnitedStates;
			var result = IoCUtility.GetInstance<IMediator>().GetStatesForCountryOrderedByDisplayOrderNumber(unitedStates).ToList();
			var expected = State.GetAll().Where(x => x.Country == unitedStates).OrderBy(x => x.DisplayOrder).ToList();
			result.Count.ShouldBeEqualTo(expected.Count);
			foreach (var pair in result.Zip(expected, (a, e) => new[] { a, e }))
			{
				pair[0].ShouldBeEqualTo(pair[1]);
			}
		}
	}
}