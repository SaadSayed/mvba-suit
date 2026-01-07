using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class GetWorkOrderByWorkOrderNumberTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_the_work_order_is_in_ravendb__Should_return_the_work_order()
		{
			var workOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			IoCUtility.GetInstance<IRavenDbSaveService>().Save(workOrder);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.GetWorkOrderByWorkOrderNumber(workOrder.Id);
			result.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Given_the_work_order_is_not_in_ravendb__Should_return_null()
		{
			var key = Guid.NewGuid().ToString();
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.GetWorkOrderByWorkOrderNumber(key);
			result.ShouldBeNull();
		}
	}
}