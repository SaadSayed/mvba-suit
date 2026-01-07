using System;
using System.Collections.Generic;

using FluentAssert;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	// ReSharper disable once ClassNeverInstantiated.Global
	public class GenerateMassMailReportTests
	{
		[TestFixture]
		public class When_asked_to_SetWorkOrderEventStatus : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_notification_has_errors__Should_update_the_work_order_event_status__error_message__and_ravendb()
			{
				var workOrder = new RavenWorkOrder
				{
					Number = Guid.NewGuid().ToString(),
					Events = new List<WorkOrderEvent>(),
				};
				var workOrderEvent = new WorkOrderEvent();
				workOrder.Events.Add(workOrderEvent);
				var notification = Notification.ErrorFor("Bob");
				IoCUtility.GetInstance<GenerateMassMailReportAsync>().SetWorkOrderEventStatus(workOrder, workOrderEvent, notification);
				var storedWorkOrder = IoCUtility.GetInstance<IMediator>().GetWorkOrderByWorkOrderNumber(workOrder.Id);
				storedWorkOrder.ShouldNotBeNull();
				workOrderEvent.Status.ShouldBeEqualTo(WorkOrderStatus.Failed.Key);
				workOrderEvent.ErrorMessage.ShouldBeEqualTo(notification.ToString());
			}

			[Test][Retry(2)]
			public void Given_the_notification_has_no_errors__Should_set_the_work_order_event_status_to__Processed_and_update_ravendb()
			{
				var workOrder = new RavenWorkOrder
				{
					Number = Guid.NewGuid().ToString(),
					Events = new List<WorkOrderEvent>(),
				};
				var workOrderEvent = new WorkOrderEvent();
				workOrder.Events.Add(workOrderEvent);
				var notification = new Notification();
				IoCUtility.GetInstance<GenerateMassMailReportAsync>().SetWorkOrderEventStatus(workOrder, workOrderEvent, notification);
				var storedWorkOrder = IoCUtility.GetInstance<IMediator>().GetWorkOrderByWorkOrderNumber(workOrder.Id);
				storedWorkOrder.ShouldNotBeNull();
				workOrderEvent.Status.ShouldBeEqualTo(WorkOrderStatus.Processed.Key);
			}

			[Test][Retry(2)]
			public void Given_the_work_order_event_is_null__should_not_throw_an_exception()
			{
				IoCUtility.GetInstance<GenerateMassMailReportAsync>().SetWorkOrderEventStatus(new RavenWorkOrder(), null, new Notification());
			}

			[Test][Retry(2)]
			public void Given_the_work_order_is_null__should_not_throw_an_exception()
			{
				IoCUtility.GetInstance<GenerateMassMailReportAsync>().SetWorkOrderEventStatus(null, new WorkOrderEvent(), new Notification());
			}
		}
	}
}