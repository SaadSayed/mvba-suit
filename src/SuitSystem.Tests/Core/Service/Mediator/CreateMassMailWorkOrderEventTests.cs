using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class CreateMassMailWorkOrderEventTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_the_work_order_has_existing_Events__Should_append_the_work_order_event_to_the_list()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString(),
				Events = new List<WorkOrderEvent>
				{
					new WorkOrderEvent
					{
						AccountsFilePath = "aza"
					}
				}
			};
			var batch = new RavenBatch();
			var accounts = new List<EnterprisePropertyAccount>();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			ravenWorkOrder.Events.Last().ShouldBeSameInstanceAs(result.Item1);
		}

		[Test][Retry(2)]
		public void Given_the_work_order_has_null_Events__Should_add_the_work_order_event_to_the_list()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString(),
				Events = null
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			// ReSharper disable once AssignNullToNotNullAttribute
			ravenWorkOrder.Events.Single().ShouldBeSameInstanceAs(result.Item1);
		}

		[Test][Retry(2)]
		public void Should_return_a_work_order_event()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.Item1.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_AlteringUserLoginName()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions
			{
				AlteringUserLoginName = "foo"
			};
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.AlteringUserLoginName.ShouldBeEqualTo(massMailReportOptions.AlteringUserLoginName);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_Comments()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions
			{
				ReportComments = "foo"
			};
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.Comments.ShouldBeEqualTo(massMailReportOptions.ReportComments);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_MassMailReportOptions_CurrentDateTime_to_the_given_current_date_time_in_UTC()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.MassMailReportOptions.ShouldNotBeNull();
			workOrderEvent.MassMailReportOptions.CurrentDateTime.ShouldNotBeNull();
			// ReSharper disable once PossibleInvalidOperationException
			workOrderEvent.MassMailReportOptions.CurrentDateTime.Value.ShouldBeEqualTo(currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_MassMailReportOptions_to_the_given_options_object()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions
			{
				AlteringUserLoginName = "bar"
			};
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.MassMailReportOptions.ShouldNotBeNull();
			workOrderEvent.MassMailReportOptions.AlteringUserLoginName.ShouldBeEqualTo(massMailReportOptions.AlteringUserLoginName);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_ReportType_to__massmail()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.ReportType.ShouldBeEqualTo(WorkOrderReportType.MassMail.Key);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_RunType()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions
			{
				RunType = "foo"
			};
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.RunType.ShouldBeEqualTo(massMailReportOptions.RunType);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_Status_to_ready_for_processing()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.Status.ShouldBeEqualTo(WorkOrderStatus.ReadyForProcessing.Key);
		}

		[Test][Retry(2)]
		public void Should_set_the_work_order_event_TransactionDate_to_the_given_file_name_date_time_in_UTC()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();
			var workOrderEvent = result.Item1;
			workOrderEvent.TransactionDate.ShouldBeEqualTo(fileNameDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC());
		}

		[Test][Retry(2)]
		public void Should_update_ravendb()
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var fileNameDateTime = new DateTime(2017, 11, 20);
			var currentDateTime = new DateTime(2017, 11, 21);
			var massMailReportOptions = new MassMailReportOptions();
			var ravenWorkOrder = new RavenWorkOrder
			{
				Number = Guid.NewGuid().ToString()
			};
			var accounts = new List<EnterprisePropertyAccount>();
			var batch = new RavenBatch();
			var result = mediator.Send(new CreateMassMailWorkOrderEvent.Request(
				fileNameDateTime,
				currentDateTime,
				massMailReportOptions,
				ravenWorkOrder, batch, accounts)).Result;
			result.ShouldNotBeNull();

			var storedWorkOrder = mediator.GetWorkOrderByWorkOrderNumber(ravenWorkOrder.Id);
			storedWorkOrder.ShouldNotBeNull();
			storedWorkOrder.Events.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            storedWorkOrder.Events.Count.ShouldBeEqualTo(1);
		}
	}
}