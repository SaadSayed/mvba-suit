using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertCapitalAppraisalGroupToMapoutFileTests
	{
		[TestFixture]
		public class CapitalAppraisalGroupToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "CapitalAppraisalGroup");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0011_AddCapitalAppraisalGroupCodes>().Update();
			}

			private void Convert(string jurisdictionCode, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = fileSuffix is null ? jurisdictionCode +".7z" : jurisdictionCode+"."+ fileSuffix+".7z";
				const string ownerFileName = "DTHW.TXT";
                var mediator = IoCUtility.GetInstance<IMediator>();
                var dataloadDirectory = mediator.Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);
				const string taxRecordFileName = "DTDW.TXT";

				var _ = FileTestTools.LoadClientDataIntoMemory(dataDir, taxRecordFileName, zipFile, dataloadDirectory);

				FileType.CapitalAppraisalGroup.IsMatch(ownerFile).ShouldBeTrue();
				FileType.CapitalAppraisalGroupTaxRecords.IsMatch(_).ShouldBeTrue();

				var convertedClientFileInfo = mediator.Send(new ConvertCapitalAppraisalGroupToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L019C2()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				const string jurisdictionCode = "L019C2";
				var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
				jurisdiction.IgnoreClientSuitCauseNumber = false;
				jurisdiction.IgnoreClientBankruptcyCodes = false;
				mediator.SaveToSqlServer(jurisdiction);
				var codesToChange = new[] { "000", "101", "102", "103", "104", "105", "106", "107", "108", "110", "901", "201", "902", "903", "906", "905", "907", "908", "909", "911", "912", "913", "914", "EC5", "EPG", "RED", "RFD", "WCL" }.ToHashSet();
				foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
				{
					subjurisdiction.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subjurisdiction);
				}
				Convert(jurisdictionCode, "12/19/2018", maxTaxYearWanted:"2017");
			}

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L019C2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);
                var codesToChange = new[] { "000", "101", "102", "103", "104", "105", "106", "107", "108", "110", "901", "201", "902", "903", "906", "905", "907", "908", "909", "911", "912", "913", "914", "EC5", "EPG", "RED", "RFD", "WCL" }.ToHashSet();
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                Convert(jurisdictionCode, "12/19/2018", maxTaxYearWanted: "2017", fileSuffix:"ignore_bankruptcy_codes");
            }


            [Test][Retry(2)]
			public void Can_convert_L100()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L100";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L100", "8/31/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L223AD()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L223AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L223AD", "2/04/2019", "2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L223AD_having_negative_decimals_with_leading_zeroes()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L223AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L223AD", "4/22/2024", "2024", fileSuffix: "negative_decimals_with_leading_zeroes");
			}
		}
	}
}