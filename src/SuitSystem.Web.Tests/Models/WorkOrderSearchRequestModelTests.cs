using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Models
{
	[UsedImplicitly]
	public class WorkOrderSearchRequestModelTests
	{
		[TestFixture]
		public class When_constructed
		{
			[Test][Retry(2)]
			public void Should_set_OrderByDescending_to_true()
			{
				new SearchWorkOrders.Request().OrderByDescending.ShouldBeTrue();
			}
			[Test][Retry(2)]
			public void Should_set_SortBy_to_the_request_date()
			{
				new SearchWorkOrders.Request().SortBy.ShouldBeEqualTo(nameof(WorkOrderListItemModel.LetterDate));
			}
		}
	}
}