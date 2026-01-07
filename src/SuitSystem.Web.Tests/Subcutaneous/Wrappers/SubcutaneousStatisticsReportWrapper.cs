using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

using MediatR;

using MvbaCore.FileSystem;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousStatisticsReportWrapper : SubcutaneousWrapperBase
    {
		private readonly StatisticRequestModel _statisticRequestModel;

		public SubcutaneousStatisticsReportWrapper(StatisticRequestModel statisticRequestModel)
		{
			_statisticRequestModel = statisticRequestModel;
// ReSharper disable PossibleNullReferenceException
			_statisticRequestModel.StatisticReportSystemTypes = new List<KeyValue>
			{
				new KeyValue(StatisticReportSystemType.Suit.Key, StatisticReportSystemType.Suit.Description, true),
				new KeyValue(StatisticReportSystemType.Bankruptcy.Key, StatisticReportSystemType.Bankruptcy.Description)
			};
// ReSharper restore PossibleNullReferenceException
		}

		public IList<ExpandoObject> DownloadDetails()
		{
			_statisticRequestModel.IncludeDetails = true;
            SubcutaneousStatisticsControllerWrapper.GenerateSuitDetailsStatistics(_statisticRequestModel);
		    Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground, MessagePriority.SaveStatistic);
            var mediator = IoCUtility.GetInstance<IMediator>();
            var result = mediator.Send(new DownloadStatisticsAngular.Request()).Result;
			var fileName = ((QueuedDeleteFileResultData)result.File).FileDownloadInfo.TempFileName;
			var lines = Subcutaneous.FileSystem.ReadAllLines(fileName).Where(x => x.Any(y => y != ',')).ToList();
			var fileData = new CommaDelimitedDataConverter().Convert(lines).Where(x => x["Case Control Number"] != "Case Control Number").Select(x => x.ToDictionary(y => y.Key.Replace(" ",""), y => (object)y.Value).ToExpando());
			return fileData.ToList();
		}

		public SubcutaneousStatisticsReportWrapper Set(Action<StatisticRequestModel> action)
		{
			action(_statisticRequestModel);
			return this;
		}

		public SubcutaneousStatisticsReportWrapper SetStatisticReportGranularityType(StatisticReportGranularityType granularityType)
		{
			_statisticRequestModel.ShowSubjurisdictions = granularityType == StatisticReportGranularityType.SubjurisdictionStatistics;
			return this;
		}
		
		public SubcutaneousStatisticsReportWrapper AddJurisdiction(Jurisdiction jurisdiction)
		{
			_statisticRequestModel.Jurisdiction.SelectedValues.Add(GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false));
			return this;
		}

		public SubcutaneousStatisticsReportWrapper SetStatisticReportTypeGranularity(StatisticReportTypeGranularity reportTypeGranularity)
		{
			_statisticRequestModel.StatisticReportTypeGranularity = reportTypeGranularity.Key;
			return this;
		}
	}
}