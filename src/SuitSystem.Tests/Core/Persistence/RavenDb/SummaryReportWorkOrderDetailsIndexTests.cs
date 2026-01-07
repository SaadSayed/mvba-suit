using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Tests.Core.Persistence.RavenDb
{
	[UsedImplicitly]
	public class SummaryReportWorkOrderDetailsIndexTests
	{
		internal class MapAccessor : SummaryReportWorkOrderDetailsIndex
		{
			public IEnumerable<WorkOrderDetailsRow> ApplyTo(IEnumerable<RavenWorkOrder> workOrders)
			{
				var fund = Map;
				var cf = fund.Compile();
				return cf(workOrders).Cast<WorkOrderDetailsRow>();
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_work_order_events
		{
			[Test][Retry(2)]
			public void Given_events_are__Add_On__Add_On__Add_On__Add_On__Re_Run__and__First_Run__should_ignore_the_First_Run_and_combine_the_values_of_the_rest()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 10,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 4624,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 3128856.52,
      ""TotalCalculatedTax"": 5043078.16,
      ""TransactionDate"": ""2007-10-15T09:05:39.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 34,
      ""RunType"": ""Re Run"",
      ""TotalBaseTax"": 23320.79,
      ""TotalCalculatedTax"": 36275.52,
      ""TransactionDate"": ""2007-10-15T09:24:59.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 39,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 26327.34,
      ""TotalCalculatedTax"": 39397.76,
      ""TransactionDate"": ""2007-10-15T09:59:33.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 36,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 93595.68,
      ""TotalCalculatedTax"": 136641.03,
      ""TransactionDate"": ""2007-10-15T10:28:06.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 38,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 25811.16,
      ""TotalCalculatedTax"": 38234.37,
      ""TransactionDate"": ""2007-10-15T11:47:00.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 19,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 18172.75,
      ""TotalCalculatedTax"": 26942.92,
      ""TransactionDate"": ""2007-10-16T06:47:25.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 471,
  ""LetterDate"": ""2007-10-16T00:00:00.0000000"",
  ""LetterTemplate"": ""Default Payout"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Abilene"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""1534 S. Treadaway, Suite B"",
    ""ZipCode"": ""79602"",
    ""ZipPlus"": ""4927""
  },
  ""LetterPhone"": ""(325) 676-9381 ext. 23"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""DEFAULT PAYOUT LETTERS 10152007"",
  ""NumberOfMonths"": 1,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-10-15T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 70,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Abilene"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1800"",
    ""ZipCode"": ""79604"",
    ""ZipPlus"": ""1800""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Default Payout""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(23320.79m + 26327.34m + 93595.68m + 25811.16m + 18172.75m);
				item.TotalCalculatedTax.ShouldBeEqualTo(36275.52m + 39397.76m + 136641.03m + 38234.37m + 26942.92m);
				item.PropertyCount.ShouldBeEqualTo(34 + 39 + 36 + 38 + 19);
			}

			[Test][Retry(2)]
			public void Given_events_with_RunType__Test__should_ignore_them()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 7,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:13:36.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:19:34.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-16T08:49:55.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 537,
  ""LetterDate"": ""2007-07-17T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(940) 553-1857"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L244AD-002412W"",
  ""NumberOfMonths"": 2,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-07-12T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 391,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Vernon"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1519"",
    ""ZipCode"": ""76385"",
    ""ZipPlus"": ""1519""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Delinquent Notice""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(553651.51m);
				item.TotalCalculatedTax.ShouldBeEqualTo(971403.67m);
			}

			[Test][Retry(2)]
			public void Given_most_recent_events_are__Add_On__and__First_Run__should_combine_their_base_and_total_tax_and_property_counts()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 107,
  ""CalculationMonth"": 8,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": ""2007-08-17T00:00:00.0000000"",
  ""DeadlineDate"": ""2007-08-31T00:00:00.0000000"",
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 124,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 302398.69,
      ""TotalCalculatedTax"": 475779.59,
      ""TransactionDate"": ""2007-08-13T07:16:27.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 24,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 53659.34,
      ""TotalCalculatedTax"": 85285.39,
      ""TransactionDate"": ""2007-08-17T09:43:18.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 815,
  ""LetterDate"": ""2007-08-20T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(512) 581-7161"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": ""Letter Report.rtf"",
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""Default Payouts 08152007"",
  ""NumberOfMonths"": 1,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-08-13T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 48,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Bastrop"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Drawer 579"",
    ""ZipCode"": ""78602"",
    ""ZipPlus"": ""0579""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Default Payout""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(302398.69m + 53659.34m);
				item.TotalCalculatedTax.ShouldBeEqualTo(475779.59m + 85285.39m);
				item.PropertyCount.ShouldBeEqualTo(124 + 24);
			}

			[Test][Retry(2)]
			public void Given_most_recent_events_are__Add_On__and__Run__should_combine_their_base_and_total_tax_and_property_counts()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 107,
  ""CalculationMonth"": 8,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": ""2007-08-17T00:00:00.0000000"",
  ""DeadlineDate"": ""2007-08-31T00:00:00.0000000"",
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 124,
      ""RunType"": ""Run"",
      ""TotalBaseTax"": 302398.69,
      ""TotalCalculatedTax"": 475779.59,
      ""TransactionDate"": ""2007-08-13T07:16:27.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 24,
      ""RunType"": ""Add On"",
      ""TotalBaseTax"": 53659.34,
      ""TotalCalculatedTax"": 85285.39,
      ""TransactionDate"": ""2007-08-17T09:43:18.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 815,
  ""LetterDate"": ""2007-08-20T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(512) 581-7161"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": ""Letter Report.rtf"",
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""Default Payouts 08152007"",
  ""NumberOfMonths"": 1,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-08-13T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 48,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Bastrop"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Drawer 579"",
    ""ZipCode"": ""78602"",
    ""ZipPlus"": ""0579""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Default Payout""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(302398.69m + 53659.34m);
				item.TotalCalculatedTax.ShouldBeEqualTo(475779.59m + 85285.39m);
				item.PropertyCount.ShouldBeEqualTo(124 + 24);
			}

			[Test][Retry(2)]
			public void Given_null_Letter_Date__should_ignore_it()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 7,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:13:36.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:19:34.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-16T08:49:55.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 537,
  ""LetterTemplate"": ""Default Payout"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(940) 553-1857"",
  ""LetterTemplate"": null,
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L244AD-002412W"",
  ""NumberOfMonths"": 2,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-07-12T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 391,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Vernon"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1519"",
    ""ZipCode"": ""76385"",
    ""ZipPlus"": ""1519""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Delinquent Notice""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_null_Letter_Template__should_index_it()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 7,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:13:36.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 107,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""Test"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-13T10:19:34.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1296,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 553651.51,
      ""TotalCalculatedTax"": 971403.67,
      ""TransactionDate"": ""2007-07-16T08:49:55.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 537,
  ""LetterDate"": ""2007-07-17T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(940) 553-1857"",
  ""LetterTemplate"": null,
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L244AD-002412W"",
  ""NumberOfMonths"": 2,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-07-12T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 391,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Vernon"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1519"",
    ""ZipCode"": ""76385"",
    ""ZipPlus"": ""1519""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Delinquent Notice""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_the_most_recent_RunType_is__First_Run__should_use_it()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 204,
  ""CalculationMonth"": 10,
  ""CalculationYear"": 2009,
  ""Comments"": null,
  ""CutOffDate"": ""2009-10-28T00:00:00.0000000"",
  ""DeadlineDate"": ""2009-11-30T00:00:00.0000000"",
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 204,
      ""Comments"": null,
      ""PropertyCount"": 58,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 92130.31,
      ""TotalCalculatedTax"": 137330.01,
      ""TransactionDate"": ""2009-10-29T14:33:32.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": ""2009-10-29T00:00:00.0000000"",
  ""JurisdictionId"": 815,
  ""LetterDate"": ""2009-11-02T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Round Rock"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 1269"",
    ""ZipCode"": ""78680"",
    ""ZipPlus"": ""1269""
  },
  ""LetterPhone"": ""(512) 581-7192"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": ""Letter Report.rtf"",
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L011_20091029_1432"",
  ""NumberOfMonths"": 1,
  ""ReportComments"": null,
  ""RequestDate"": ""2009-10-29T14:32:59.0000000"",
  ""RequestingUserEnterpriseId"": 84,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Bastrop"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Drawer 579"",
    ""ZipCode"": ""78602"",
    ""ZipPlus"": ""0579""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": ""2009-10-29T00:00:00.0000000"",
  ""WorkOrderType"": ""Default Payout""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(92130.31m);
				item.TotalCalculatedTax.ShouldBeEqualTo(137330.01m);
			}

			[Test][Retry(2)]
			public void Given_the_most_recent_RunType_is__Re_Run__should_use_it()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 7,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1559,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 633374.36,
      ""TotalCalculatedTax"": 1154919.37,
      ""TransactionDate"": ""2007-07-19T10:21:03.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1583,
      ""RunType"": ""Re Run"",
      ""TotalBaseTax"": 633422.86,
      ""TotalCalculatedTax"": 1186283.05,
      ""TransactionDate"": ""2007-07-20T11:27:07.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 482,
  ""LetterDate"": ""2007-07-23T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Abilene"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""1534 S. Treadaway, Suite B"",
    ""ZipCode"": ""79602"",
    ""ZipPlus"": ""4927""
  },
  ""LetterPhone"": ""(806) 637-6966"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L223AD-002428W"",
  ""NumberOfMonths"": 2,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-07-18T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 391,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Brownfield"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 426"",
    ""ZipCode"": ""79316"",
    ""ZipPlus"": ""0426""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Delinquent Notice""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(633422.86m);
				item.TotalCalculatedTax.ShouldBeEqualTo(1186283.05m);
			}

			[Test][Retry(2)]
			public void Given_the_most_recent_RunType_is__Run__should_use_it()
			{
				var workOrders = new[]
				                 { new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<RavenWorkOrder>(@"{
  ""AlteringUserEnterpriseId"": 104,
  ""CalculationMonth"": 7,
  ""CalculationYear"": 2007,
  ""Comments"": null,
  ""CutOffDate"": null,
  ""DeadlineDate"": null,
  ""Events"": [
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1559,
      ""RunType"": ""First Run"",
      ""TotalBaseTax"": 633374.36,
      ""TotalCalculatedTax"": 1154919.37,
      ""TransactionDate"": ""2007-07-19T10:21:03.0000000""
    },
    {
      ""AlteringUserEnterpriseId"": 104,
      ""Comments"": null,
      ""PropertyCount"": 1583,
      ""RunType"": ""Run"",
      ""TotalBaseTax"": 633422.86,
      ""TotalCalculatedTax"": 1186283.05,
      ""TransactionDate"": ""2007-07-20T11:27:07.0000000""
    }
  ],
  ""IncludeCorrectionNotice"": false,
  ""JobCompleteDate"": null,
  ""JurisdictionId"": 482,
  ""LetterDate"": ""2007-07-23T00:00:00.0000000"",
  ""LetterHeadAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Abilene"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""1534 S. Treadaway, Suite B"",
    ""ZipCode"": ""79602"",
    ""ZipPlus"": ""4927""
  },
  ""LetterPhone"": ""(806) 637-6966"",
  ""LetterTemplate"": ""Default Payout"",
  ""MassMailTemplate"": null,
  ""MessageAction"": ""Unchanged"",
  ""Number"": ""L223AD-002428W"",
  ""NumberOfMonths"": 2,
  ""ReportComments"": null,
  ""RequestDate"": ""2007-07-18T00:00:00.0000000"",
  ""RequestingUserEnterpriseId"": 391,
  ""ReturnAddress"": {
    ""AddressType"": null,
    ""CareOf"": null,
    ""City"": ""Brownfield"",
    ""EffectiveDate"": null,
    ""ReturnDate"": null,
    ""State"": ""TX"",
    ""Street"": ""P.O. Box 426"",
    ""ZipCode"": ""79316"",
    ""ZipPlus"": ""0426""
  },
  ""SelectedSubjurisdictionIds"": [],
  ""Status"": ""Processed"",
  ""TaxCodeDate"": null,
  ""TaxCodeYear"": null,
  ""UpdateCompleteDate"": null,
  ""WorkOrderType"": ""Delinquent Notice""
}") };
				var result = new MapAccessor().ApplyTo(workOrders).ToList();
				result.Count.ShouldBeEqualTo(1);
				var item = result.Single();
				item.TotalBaseTax.ShouldBeEqualTo(633422.86m);
				item.TotalCalculatedTax.ShouldBeEqualTo(1186283.05m);
			}
		}
	}
}