using System.IO;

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
	public class ConvertNetDataToMapoutFileTests
	{
		[TestFixture]
		public class NetDataToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "NetData");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0015_AddNetDataCodes>().Update();
			}

			private void Convert(string jurisdictionCode, string ownerFileName, string taxRecordFileName, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string fileSuffix = null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = jurisdictionCode+(fileSuffix is null ? "" : "."+fileSuffix)+".7z";
				var dataloadDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);
				var _ = FileTestTools.LoadClientDataIntoMemory(dataDir, taxRecordFileName, zipFile, dataloadDirectory);

				FileType.NetData.IsMatch(ownerFile).ShouldBeTrue();
				FileType.NetDataTaxRecords.IsMatch(_).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertNetDataToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+(fileSuffix is null ? "" : "."+fileSuffix)+".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}

			[Test][Retry(2)]
			public void Can_convert_L037_before_20200801()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L037";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert(jurisdictionCode, "ATYDLQDES.txt", "ATYDLQDET.txt", "2/11/2019", fileSuffix:"before20200801");
			}

			[Test][Retry(2)]
			public void Can_convert_L037_current()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L037";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;

                Convert(jurisdictionCode, "ATYDLQDES.txt", "ATYDLQDET.txt", "8/4/2020");
			}

			[Test][Retry(2)]
			public void Can_convert_L107_before_20200801()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L107";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L107", "ATYDLQDES.txt", "ATYDLQDET.txt", "2/11/2019", fileSuffix:"before20200801");
			}
		}
	}
}