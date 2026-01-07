using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public class EnterpriseToImpactWorkOrdersMessageHandlerTests
	{
		[TestFixture]
		public class When_asked_to_convert_an_enterprise_work_order_to_a_raven_work_order
		{
			[Test][Retry(2)]
			public void Given_selected_subjurisdictions__should_convert_codes_to_keys()
			{
				var input = new WorkOrder
				{
					JurisdictionCode = "L001",
					SelectedSubjurisdictionCodes = new List<string>
					{
						"102"
					},
					// required fields
					Status = WorkOrderStatus.New.Key
				};
				var result = ConvertToRavenWorkOrder(input, "Anderson County");
				var resultSelectedSubjurisdictionKeys = result.SelectedSubjurisdictionKeys;
				resultSelectedSubjurisdictionKeys.ShouldNotBeNull();
				// ReSharper disable once PossibleNullReferenceException
				resultSelectedSubjurisdictionKeys.Count.ShouldBeEqualTo(1);
				resultSelectedSubjurisdictionKeys[0].ShouldBeEqualTo("L001_102");
			}
		}
		public static RavenWorkOrder ConvertToRavenWorkOrder(WorkOrder workOrder, string jurisdictionName)
		{
			var ravenWorkOrder = workOrder.MapTo<RavenWorkOrder>(x => x.Id);
			ravenWorkOrder.SelectedSubjurisdictionKeys = workOrder.SelectedSubjurisdictionCodes.Select(x=>Subjurisdiction.CreateKey(workOrder.JurisdictionCode, x)).ToList();
			ravenWorkOrder.JurisdictionName = jurisdictionName;
			if (!(workOrder.LetterHeadAddress?.State is null))
			{
				if (ravenWorkOrder.LetterHeadAddress is null)
				{
					ravenWorkOrder.LetterHeadAddress = new RavenUsAddress();
				}
				ravenWorkOrder.LetterHeadAddress.State = State.GetFor(workOrder.LetterHeadAddress.State);
			}
			if (!(workOrder.ReturnAddress?.State is null))
			{
				if (ravenWorkOrder.ReturnAddress is null)
				{
					ravenWorkOrder.ReturnAddress = new RavenUsAddress();
				}
				ravenWorkOrder.ReturnAddress.State = State.GetFor(workOrder.ReturnAddress.State);
			}
			var workOrderEvents = workOrder.Events
                .Select(x => new WorkOrderEvent
			    {
				    PropertyCount = x.PropertyCount,
				    Comments = x.Comments,
				    RunType = MassMailRunType.GetFor(x.RunType).Key,
				    TotalBaseTax = x.TotalBaseTax,
				    TotalCalculatedTax = x.TotalCalculatedTax,
				    AlteringUserLoginName = x.AlteringUserLoginName,
				    TransactionDate = x.TransactionDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
				    EventTotals = x.EventTotals,
				    ReportType = x.ReportType ?? WorkOrderReportType.MassMail.Key,
				    MassMailReportOptions = new MassMailReportOptions
				    {
					    DataLoadEvent = workOrder.DataLoadEvent
				    }
			    })
                .ToList();
			ravenWorkOrder.Events = workOrderEvents;
			ravenWorkOrder.HasFirstRun = workOrderEvents.Any(x => MassMailRunType.GetFor(x.RunType) == MassMailRunType.Run);
			return ravenWorkOrder;
		}

	}

	[Serializable]
	public class WorkOrder
	{
        public string AlteringUserLoginName { get; set; }
		public int CalculationMonth { get; set; }
		public int CalculationYear { get; set; }
		public string Comments { get; set; }
		public DateTime? CutOffDate { get; set; }
		public DataLoadEvent DataLoadEvent { get; set; }
		public DateTime? DeadlineDate { get; set; }
		public IList<WorkOrderEvent> Events { get; set; } = new List<WorkOrderEvent>();
        public bool IncludeCorrectionNotice { get; set; }
		public DateTime? JobCompleteDate { get; set; }
		public string JurisdictionCode { get; set; }
		public DateTime? LetterDate { get; set; }
        [CanBeNull]
		public Address LetterHeadAddress { get; set; }
		public string LetterPhone { get; set; }
		public string LetterTemplate { get; set; }
		public string MassMailTemplate { get; set; }
		public string MessageAction { get; set; }
		public string Number { get; set; }
		public int NumberOfMonths { get; set; }
		public string ReportComments { get; set; }
		public DateTime RequestDate { get; set; }
		public string RequestingUserLoginName { get; set; }
        [CanBeNull]
		public Address ReturnAddress { get; set; }
		public IList<string> SelectedSubjurisdictionCodes { get; set; } = Array.Empty<string>();
        public string Status { get; set; }
		public DateTime? TaxCodeDate { get; set; }
		public int? TaxCodeYear { get; set; }
		public DateTime? UpdateCompleteDate { get; set; }
		public string WorkOrderType { get; set; }
		public string CheckDigit { get; set; }
		public string DeliveryPoint { get; set; }
	}

}